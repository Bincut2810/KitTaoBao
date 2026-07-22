#!/bin/sh
set -e

# Render (and many PaaS) inject PORT. Default to 8080 for local Docker.
PORT="${PORT:-8080}"
export ASPNETCORE_URLS="http://0.0.0.0:${PORT}"
export ASPNETCORE_ENVIRONMENT="${ASPNETCORE_ENVIRONMENT:-Production}"

exec dotnet KitTaoBao.Web.dll
