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
isolated=(--rm --network none --read-only --cap-drop=ALL --security-opt=no-new-privileges --tmpfs /tmp:rw,nosuid,nodev,size=512m -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1)
# The builder never receives the release volume or the synthetic promotion marker.
tar -cf - ReleaseDemo.csproj Program.cs | docker run "${isolated[@]}" -i -u 1654:1654 "$sdk" bash -ec '
test ! -e /release && test -z "${PROMOTION_MARKER-}" || exit 10
cd /tmp; tar xf -
dotnet publish -c Release -p:UseAppHost=false -o /tmp/out >&2
tar cf - -C /tmp/out .' | docker run "${isolated[@]}" -i -v "$vol:/release" "$sdk" bash -ec 'cat > /release/candidate.tar'
readback(){
  docker run "${isolated[@]}" -u 1654:1654 -v "$vol:/release:ro" "$sdk" bash -ec "$1"
}
digest=$(readback 'sha256sum /release/candidate.tar' | cut -d' ' -f1)
[[ $digest =~ ^[0-9a-f]{64}$ ]]
echo "candidate $digest"
promote(){
  local wanted=$1 expected=$2 rc=0
  # The test runs code only with read access to the candidate.
  docker run "${isolated[@]}" -u 1654:1654 -v "$vol:/release:ro" "$sdk" bash -ec '
    mkdir /tmp/test; cd /tmp/test; tar xf /release/candidate.tar
    dotnet ReleaseDemo.dll test "$1"' test "$expected" || rc=$?
  if [[ $rc != 0 ]]; then return "$rc"; fi
  # Only this trusted, fixed script writes promotion outputs. No candidate code runs here.
  docker run "${isolated[@]}" -e PROMOTION_MARKER=synthetic -v "$vol:/release" "$sdk" bash -ec '
    test "$PROMOTION_MARKER" = synthetic
    cd /release
    actual=$(sha256sum candidate.tar); test "${actual%% *}" = "$1" || exit 43
    cp candidate.tar staging.tar
    sha256sum staging.tar | grep -q "^$1 " || exit 44
    cp staging.tar approved.tar' gate "$wanted"
}
reject(){
  local code=$1 rc=0
  promote "$2" "$3" || rc=$?
  test "$rc" = "$code"
  readback 'test ! -e /release/staging.tar && test ! -e /release/approved.tar'
  echo "PASS gate rejected $code, no promotion"
}
reject 42 "$digest" 15
reject 43 "$(printf %064d 0)" 14
db=$(docker run --rm -d --network none --tmpfs /var/lib/postgresql/data -e POSTGRES_HOST_AUTH_METHOD=trust "$pg")
for i in {1..60}; do
  if docker exec "$db" pg_isready -h 127.0.0.1 -U postgres >/dev/null; then break; fi
  sleep 1
done
docker exec -i "$db" psql -X -v ON_ERROR_STOP=1 -U postgres < migration.sql
promote "$digest" 14
for f in staging approved; do
  actual=$(readback "sha256sum /release/$f.tar" | cut -d' ' -f1)
  test "$actual" = "$digest"
  echo "PASS $f $actual"
done
readback 'mkdir /tmp/smoke; cd /tmp/smoke; tar xf /release/approved.tar; test "$(dotnet ReleaseDemo.dll)" = 14'
echo "PASS promoted artifact smoke test"
