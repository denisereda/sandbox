#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."

# Сначала применяем инфраструктуру для PostgreSQL (Secret, PVC, Deployment, Service)
kubectl apply -f kubernetes/postgres-secret.yaml
kubectl apply -f kubernetes/postgres-pvc.yaml
kubectl apply -f kubernetes/postgres-deployment.yaml
kubectl apply -f kubernetes/postgres-service.yaml

# Ждём готовности PostgreSQL, чтобы backend не уходил в CrashLoopBackOff
kubectl rollout status deployment/sandbox-postgres

# Применяем приложение
kubectl apply -f kubernetes/backend-deployment.yaml
kubectl apply -f kubernetes/backend-service.yaml
kubectl apply -f kubernetes/frontend-deployment.yaml
kubectl apply -f kubernetes/frontend-service.yaml
kubectl apply -f kubernetes/ingress.yaml

kubectl rollout status deployment/sandbox-backend
kubectl rollout status deployment/sandbox-frontend

kubectl get service sandbox-frontend
kubectl get pvc sandbox-postgres-data
