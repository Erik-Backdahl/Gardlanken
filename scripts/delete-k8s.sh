#!/usr/bin/env bash
set -euo pipefail

NAMESPACE="${NAMESPACE:-doe25-group-11}"
SLUG="$CI_COMMIT_REF_SLUG"

echo "Raderar per-branch-resurser för '$SLUG' i namespace '$NAMESPACE'"

# Kubeconfig från CI-variabel
echo "$KUBECONFIG_B64" | base64 -d > /tmp/kubeconfig
export KUBECONFIG=/tmp/kubeconfig

kubectl delete ingress maaker-ingress-frontend-"$SLUG" maaker-ingress-backend-"$SLUG" -n "$NAMESPACE" --ignore-not-found
kubectl delete deployment maaker-backend-"$SLUG" maaker-frontend-"$SLUG" -n "$NAMESPACE" --ignore-not-found
kubectl delete service maaker-backend-"$SLUG" maaker-frontend-"$SLUG" maaker-db-"$SLUG" -n "$NAMESPACE" --ignore-not-found
kubectl delete statefulset maaker-db-"$SLUG" -n "$NAMESPACE" --ignore-not-found
kubectl delete secret maaker-secret-"$SLUG" -n "$NAMESPACE" --ignore-not-found
kubectl delete pvc mssql-data-maaker-db-"$SLUG"-0 -n "$NAMESPACE" --ignore-not-found

echo "Cleanup klar för '$SLUG'."
