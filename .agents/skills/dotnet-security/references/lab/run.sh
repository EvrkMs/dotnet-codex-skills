#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
image=mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff
docker run --rm --network none --read-only --cap-drop=ALL \
  --security-opt=no-new-privileges --user 1654:1654 --pids-limit 256 \
  --memory 1g --cpus 2 --tmpfs /tmp:rw,nosuid,nodev,size=512m \
  -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 \
  -v "$PWD/probe:/input:ro" "$image" sh -ec '
    test "$(id -u)" != 0
    grep -Eq "^CapEff:[[:space:]]+0+$" /proc/self/status
    grep -Eq "^NoNewPrivs:[[:space:]]+1$" /proc/self/status
    grep -Eq "^[^ ]+ / [^ ]+ ro," /proc/mounts
    echo "nonroot, zero effective capabilities, no-new-privileges, read-only root"
    mkdir /tmp/work
    cd /tmp/work
    cp /input/*.cs* .
    dotnet --list-runtimes
    dotnet restore --use-lock-file -p:NuGetAudit=false
    dotnet restore --locked-mode -p:NuGetAudit=false
    dotnet build --no-restore -c Release -p:UseAppHost=false
    dotnet bin/Release/net10.0/SecurityProbe.dll
  '
