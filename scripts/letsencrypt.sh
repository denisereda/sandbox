#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

certbot certonly --manual --preferred-challenges dns \
  --config-dir ./.letsencrypt \
  --work-dir ./.letsencrypt/work \
  --logs-dir ./.letsencrypt/logs \
  --cert-name sandbox.denisereda.ru \
  -d sandbox.your.domain \
  --email your@mail \
  --agree-tos --no-eff-email
