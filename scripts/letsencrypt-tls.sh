#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

kubectl create secret tls sandbox-tls \
  --cert=.letsencrypt/live/sandbox.your.domain/fullchain.pem \
  --key=.letsencrypt/live/sandbox.your.domain/privkey.pem \
  --dry-run=client -o yaml | kubectl apply -f -
