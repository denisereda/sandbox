#!/usr/bin/env bash
# Удаление ingress-nginx. Статический IP и Ingress-ресурсы не удаляются.
set -euo pipefail

helm uninstall ingress-nginx --namespace ingress-nginx 2>/dev/null || true
kubectl delete namespace ingress-nginx --ignore-not-found
