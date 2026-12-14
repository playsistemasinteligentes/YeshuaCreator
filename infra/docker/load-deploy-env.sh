#!/usr/bin/env bash

if [[ "$-" == *x* ]]; then
  echo "Desative xtrace antes de carregar credenciais." >&2
  return 1
fi

APP_DIR="${APP_DIR:-/root/YeshuaCreator}"
DEPLOY_ENV="${DEPLOY_ENV:-$APP_DIR/infra/docker/deploy.env}"

if [[ -f "$DEPLOY_ENV" ]]; then
  set -a
  source "$DEPLOY_ENV"
  set +a
fi

_yeshua_config_target="${1:-all}"
_yeshua_config_options=()
if [[ "${YESHUA_SKIP_SHARED:-0}" != "1" ]]; then
  _yeshua_config_options+=(--include-shared)
fi
_yeshua_config_file="${YESHUA_DEPLOY_SECRETS_FILE:-/root/YeshuaPrivate/production/credentials.json}"
if ! _yeshua_config_values="$("${YESHUA_PYTHON:-python3}" "$APP_DIR/infra/private/credentials.py" export \
  --file "$_yeshua_config_file" --target "$_yeshua_config_target" --format shell "${_yeshua_config_options[@]}")"; then
  unset _yeshua_config_values
  return 1
fi

while IFS=$'\t' read -r _yeshua_key _yeshua_encoded; do
  [[ -n "$_yeshua_key" ]] || continue
  if [[ ! "$_yeshua_key" =~ ^[A-Z][A-Z0-9_]*$ ]]; then
    echo "Nome de configuracao invalido." >&2
    return 1
  fi
  if ! _yeshua_value="$(printf '%s' "$_yeshua_encoded" | base64 --decode)"; then
    echo "Falha ao carregar configuracao privada." >&2
    return 1
  fi
  printf -v "$_yeshua_key" '%s' "$_yeshua_value"
  export "$_yeshua_key"
done <<< "$_yeshua_config_values"
unset _yeshua_config_values _yeshua_value _yeshua_encoded _yeshua_key

# Topology is derived at deployment, never from an old container IP in the
# private profile. Only the gateway's reserved address is trusted, not its subnet.
yeshua_prepare_gateway_environment() {
  local address profile
  address="$(python3 -B "$APP_DIR/infra/docker/prepare-gateway-network.py")" || return 1
  export YESHUA_GATEWAY_IPV4="$address"
  profile="$(python3 - <<'PY'
import ipaddress, json, os, sys
try:
    address = ipaddress.IPv4Address(os.environ['YESHUA_GATEWAY_IPV4'])
    profile = json.loads(os.environ.get('YESHUA_CENTRAL_AGENT_OAUTH_JSON') or '{"Enabled":false}')
    if not isinstance(profile, dict) or type(profile.get('Enabled', False)) is not bool:
        raise ValueError()
    if profile.get('Enabled', False):
        profile['KnownProxies'] = [str(address)]
    print(json.dumps(profile, ensure_ascii=True, separators=(',', ':')))
except (ValueError, TypeError, KeyError):
    print('Perfil de gateway OAuth invalido; conteudo omitido.', file=sys.stderr)
    sys.exit(1)
PY
  )" || return 1
  export YESHUA_CENTRAL_AGENT_OAUTH_JSON="$profile"
}
if [[ "${YESHUA_SKIP_SHARED:-0}" != "1" || "$_yeshua_config_target" == central || "$_yeshua_config_target" == shared || "$_yeshua_config_target" == all ]]; then
  yeshua_prepare_gateway_environment || return 1
fi
unset _yeshua_config_target _yeshua_config_options _yeshua_config_file

# Shared by the public entry and standalone module scripts. Build once for this
# checkout; child scripts reuse the artifact without maintaining another list.
yeshua_prepare_business_catalog() {
  export YESHUA_BUILD_SHARED=1
  local catalog_sha catalog_image catalog_shared_dir
  catalog_sha="$(git -C "$APP_DIR" rev-parse HEAD)" || return $?
  catalog_image="yeshua-business-catalog:$catalog_sha"
  catalog_shared_dir="${SHARED_DIR:-$APP_DIR/infra/Shared/DockerCompose}"
  if [[ "${YESHUA_BUSINESS_CATALOG_IMAGE:-}" == "$catalog_image" ]]; then
    return
  fi
  deploy_step host business-catalog docker build \
    --file "$catalog_shared_dir/business-catalog/Dockerfile" \
    --tag "$catalog_image" --tag yeshua-business-catalog:latest \
    --build-arg "YESHUA_PUBLIC_ORIGIN=${YESHUA_PUBLIC_ORIGIN:-https://playsis.com.br}" \
    --build-arg "YESHUA_COMMIT_SHA=$catalog_sha" "$APP_DIR"
  export YESHUA_BUSINESS_CATALOG_IMAGE="$catalog_image"
}

# Setup only: reuse the same provisioning after migrations and before consumers.
yeshua_setup_sql_access() {
  if [[ "${YESHUA_SETUP_SQL_ACCESS:-0}" == "1" ]]; then
    "${YESHUA_PYTHON:-python3}" -B "$APP_DIR/infra/private/sql_access.py" --allow-missing-databases
  fi
}
