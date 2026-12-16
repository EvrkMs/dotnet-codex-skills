#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
sdk=mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff
pg=postgres@sha256:af0fdbc877fc571fd90e131fc083cd84b6ab35e2123a34192592c016cffb8428
vol=$(docker volume create)
db=
cleanup(){
  if [[ -n "$db" ]]; then docker stop -t 2 "$db" >/dev/null || true; fi
  docker volume rm "$vol" >/dev/null
}
trap cleanup EXIT
tar -cf - *.cs *.csproj | docker run --rm -i -v "$vol:/out" -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 "$sdk" bash -ec '
mkdir /work; cd /work; tar xf -
dotnet --version
dotnet publish -c Release -o /out -p:UseAppHost=false'
db=$(docker run --rm -d --network none --tmpfs /var/lib/postgresql/data -e POSTGRES_HOST_AUTH_METHOD=trust "$pg" -c shared_preload_libraries=pg_stat_statements)
for i in {1..60}; do
  if docker exec "$db" pg_isready -h 127.0.0.1 -U postgres >/dev/null; then break; fi
  sleep 1
done
docker exec -i "$db" psql -X -v ON_ERROR_STOP=1 -U postgres < setup.sql
docker run --rm -i --network "container:$db" --read-only --tmpfs /tmp:rw,nosuid,nodev,size=256m --cap-drop=ALL -u 1654:1654 -v "$vol:/out:ro" -w /out "$sdk" bash -es < cases.sh
