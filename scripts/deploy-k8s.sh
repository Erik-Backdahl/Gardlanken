#!/usr/bin/env bash
set -euo pipefail

# Namespace med fallback om variabeln inte är satt
NAMESPACE="${NAMESPACE:-doe25-group-11}"

# Image-tag: latest på main, annars branch-slug (samma konvention som gamla deploy.sh)
if [[ "$CI_COMMIT_REF_NAME" == "$CI_DEFAULT_BRANCH" ]]; then
  export image_tag="latest"
else
  export image_tag="$CI_COMMIT_REF_SLUG"
fi
echo "Deploying ref '$CI_COMMIT_REF_SLUG' med image-tag '$image_tag' till namespace '$NAMESPACE'"

# Kubeconfig från CI-variabel
echo "$KUBECONFIG_B64" | base64 -d > /tmp/kubeconfig
export KUBECONFIG=/tmp/kubeconfig

# Registry pull-secret från GitLab Deploy Token (read_registry)
kubectl create secret docker-registry maaker-registry \
  --docker-server="$CI_REGISTRY" \
  --docker-username="$CI_DEPLOY_USER" \
  --docker-password="$CI_DEPLOY_PASSWORD" \
  -n "$NAMESPACE" \
  --dry-run=client -o yaml | kubectl apply -f -

# Delade resurser (branch-oberoende)
kubectl apply -n "$NAMESPACE" -f k8s/Backend/10-configmap-backend.yml
kubectl apply -n "$NAMESPACE" -f k8s/Frontend/11-nginx-configmap.yml
kubectl apply -n "$NAMESPACE" -f k8s/70-middleware.yml

# Basic-auth-secret som middlewaren refererar (BASIC_AUTH_USERS = base64 av htpasswd-entry)
envsubst '${BASIC_AUTH_USERS}' < k8s/75-basic-auth-secret.yml | kubectl apply -n "$NAMESPACE" -f -

# App-secret (per-branch) — måste finnas innan databasen startar (SA_PASSWORD)
export Cors_Path="https://${FRONTEND_HOST}"
envsubst '${CI_COMMIT_REF_SLUG} ${SA_PASSWORD} ${Jwt__Secret} ${Jwt__Issuer} ${Jwt__Audience} ${Authentication__Google__ClientId} ${Authentication__Google__ClientSecret} ${Cors_Path}' \
  < k8s/Backend/21-cc-secrets.yml | kubectl apply -n "$NAMESPACE" -f -

# Databas (per-branch) + vänta tills den rullat ut
envsubst '${CI_COMMIT_REF_SLUG}' < k8s/Database/30-deploy-database.yml | kubectl apply -n "$NAMESPACE" -f -
kubectl rollout status statefulset/maaker-db-"$CI_COMMIT_REF_SLUG" -n "$NAMESPACE" --timeout=8m

# Backend (per-branch) + vänta
envsubst '${CI_COMMIT_REF_SLUG} ${CI_REGISTRY_IMAGE} ${image_tag}' \
  < k8s/Backend/40-deploy-backend.yml | kubectl apply -n "$NAMESPACE" -f -
kubectl rollout restart deployment/maaker-backend-"$CI_COMMIT_REF_SLUG" -n "$NAMESPACE"
kubectl rollout status deployment/maaker-backend-"$CI_COMMIT_REF_SLUG" -n "$NAMESPACE" --timeout=8m

# Frontend (per-branch) + vänta
envsubst '${CI_COMMIT_REF_SLUG} ${CI_REGISTRY_IMAGE} ${image_tag}' \
  < k8s/Frontend/60-deploy-frontend.yml | kubectl apply -n "$NAMESPACE" -f -
sleep 2  
kubectl rollout restart deployment/maaker-frontend-"$CI_COMMIT_REF_SLUG" -n "$NAMESPACE"
kubectl rollout status deployment/maaker-frontend-"$CI_COMMIT_REF_SLUG" -n "$NAMESPACE" --timeout=8m

# Ingress (per-branch) — basic-auth bara på review, inte prod
if [[ "$CI_COMMIT_REF_NAME" == "$CI_DEFAULT_BRANCH" ]]; then
  envsubst '${CI_COMMIT_REF_SLUG} ${FRONTEND_HOST} ${BACKEND_HOST}' \
    < k8s/80-ingress.yml | sed '/maaker-auth/d' | kubectl apply -n "$NAMESPACE" -f -
else
  envsubst '${CI_COMMIT_REF_SLUG} ${FRONTEND_HOST} ${BACKEND_HOST}' \
    < k8s/80-ingress.yml | kubectl apply -n "$NAMESPACE" -f -
fi

# Monitoring deployas bara för production (main)
if [[ "$CI_COMMIT_REF_NAME" == "$CI_DEFAULT_BRANCH" ]]; then
  envsubst '${CI_COMMIT_REF_SLUG}' < k8s/90-monitoring.yml | kubectl apply -n "$NAMESPACE" -f -
fi

echo "Deploy klar."
