#!/usr/bin/env sh
  set -e


PORTAINER_API_URL="https://portainer.doe25.swarm.chas-lab.dev/api"



export stack_name="${CI_PROJECT_NAMESPACE_SLUG}-${CI_PROJECT_NAME}-${STACK_SUFFIX}-${CI_COMMIT_REF_SLUG}"
  echo "Deploying to stack: $stack_name"

# Endpoint ID
export ENDPOINT_ID=$(curl  "${PORTAINER_API_URL}/endpoints" \
    -H "X-API-Key: ${PORTAINER_TOKEN}" \
    | jq -r '.[] | select(.Name == "local-swarm") | .Id')

      echo "Endpoint ID: $ENDPOINT_ID"


# Swarm ID
export SWARM_ID=$(curl  "${PORTAINER_API_URL}/endpoints/${ENDPOINT_ID}/docker/swarm" \
    -H "X-API-Key: ${PORTAINER_TOKEN}" \
    | jq -r '.ID')

    echo "Swarm ID: $SWARM_ID"


# IMAGE_TAG
if [[ "$CI_COMMIT_REF_NAME" == "$CI_DEFAULT_BRANCH" ]]; then
  export image_tag="latest"
else
  export image_tag="$CI_COMMIT_REF_SLUG"
fi

envsubst < docker-stack.yml > deployable-stack.yml
  cat deployable-stack.yml

STACK_ID=$(curl  "${PORTAINER_API_URL}/stacks" \
  -H "X-API-Key: ${PORTAINER_TOKEN}" \
  | jq -r --arg name "$stack_name" --argjson endpoint "$ENDPOINT_ID" \
    '.[] | select(.Name == $name and .EndpointId == $endpoint) | .Id')

if [[ -z "$STACK_ID" ]]; then
  echo "Creating new Stack"
  CREATE_RESPONSE=$(curl  -X POST "${PORTAINER_API_URL}/stacks/create/swarm/file?endpointId=${ENDPOINT_ID}" \
    -H "X-API-Key: ${PORTAINER_TOKEN}" \
    -F "Name=$stack_name" \
    -F "SwarmID=$SWARM_ID" \
    -F "file=@deployable-stack.yml")
    echo "$CREATE_RESPONSE" | jq
    if echo "$CREATE_RESPONSE" | grep -q "already exists"; then
      exit 1
    fi

else
  echo "Updating Stack ID $STACK_ID..."
  JSON_PAYLOAD=$(jq -n --rawfile compose deployable-stack.yml \
    '{prune: true, RepullImageAndRedeploy: true, stackFileContent: $compose}')

  curl -X PUT "${PORTAINER_API_URL}/stacks/${STACK_ID}?endpointId=${ENDPOINT_ID}" \
    -H "X-API-Key: ${PORTAINER_TOKEN}" \
    -H "Content-Type: application/json" \
    -d "$JSON_PAYLOAD" | jq
fi
