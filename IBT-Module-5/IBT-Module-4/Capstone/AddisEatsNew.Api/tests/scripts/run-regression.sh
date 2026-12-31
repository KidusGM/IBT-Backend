#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$ROOT"
COLLECTION="tests/collections/addiseats-api.postman_collection.json"
ENVIRONMENT="tests/environments/local.template.postman_environment.json"
if ! command -v newman >/dev/null 2>&1; then
  echo "Newman is required. Run: cd tests && npm install" >&2
  exit 127
fi
mkdir -p docs
# Run twice from the untouched template. Each run creates fresh customer accounts.
newman run "$COLLECTION" --environment "$ENVIRONMENT" --reporters cli,htmlextra --reporter-htmlextra-export /tmp/addiseats-api-regression-first.html --timeout-request 15000
newman run "$COLLECTION" --environment "$ENVIRONMENT" --reporters cli,htmlextra --reporter-htmlextra-export docs/api-tests.html --timeout-request 15000
