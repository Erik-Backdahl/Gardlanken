#!/usr/bin/env bash
set -e

PORTAINER_API_URL="https://portainer.doe25.swarm.chas-lab.dev/api"

#Skapa stack-namnet (måste vara exakt samma som i deploy.sh)
export stack_name="${CI_PROJECT_NAMESPACE_SLUG}-${CI_PROJECT_NAME}-${STACK_SUFFIX}-${CI_COMMIT_REF_SLUG}"

#Hämta Endpoint ID (behövs för att veta vilken miljö vi pratar med)
ENDPOINT_ID=$(curl -s "${PORTAINER_API_URL}/endpoints" \
  -H "X-API-Key: ${PORTAINER_TOKEN}" \
  | jq -r '.[] | select(.Name == "local-swarm") | .Id')

#Hitta ID för just den här stacken
STACK_ID=$(curl -s "${PORTAINER_API_URL}/stacks" \
  -H "X-API-Key: ${PORTAINER_TOKEN}" \
  | jq -r --arg name "$stack_name" --argjson endpoint "$ENDPOINT_ID" \
    '.[] | select(.Name == $name and .EndpointId == $endpoint) | .Id')

#Radera stacken om den hittas
if [[ -n "$STACK_ID" && "$STACK_ID" != "null" ]]; then
  echo "Dealeting stack: $stack_name (ID: $STACK_ID)..."
  curl -s -X DELETE "${PORTAINER_API_URL}/stacks/${STACK_ID}?endpointId=${ENDPOINT_ID}" \
    -H "X-API-Key: ${PORTAINER_TOKEN}" | jq
else
  echo "No Stack found with name $stack_name Found. Nothing to clean."
fi
