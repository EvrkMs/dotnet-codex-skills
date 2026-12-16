#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
sdk=mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff
tar -cf - Probe/*.cs* | docker run --rm -i --network none --cap-drop=ALL --security-opt=no-new-privileges --read-only --tmpfs /tmp:rw,nosuid,nodev,size=512m --pids-limit 256 --memory 1g --cpus 2 -u 1654:1654 -e HOME=/tmp -e DOTNET_NOLOGO=1 -e DOTNET_CLI_TELEMETRY_OPTOUT=1 "$sdk" bash -ec '
cd /tmp; tar xf -; cd Probe
dotnet --version
grep -m1 "model name" /proc/cpuinfo || true
dotnet build -c Release -p:UseAppHost=false
app=bin/Release/net10.0/Probe.dll
export DOTNET_TieredCompilation=0 DOTNET_ReadyToRun=0
DOTNET_JitDisasm="Ops:*" DOTNET_JitStdOutFile=/tmp/asm.txt dotnet "$app" il
cat /tmp/asm.txt
DOTNET_TieredCompilation=1 DOTNET_TieredPGO=1 DOTNET_JitDisasm="Ops:*" DOTNET_JitStdOutFile=/tmp/warm.txt dotnet "$app" warm
cat /tmp/warm.txt
for i in 1 2 3; do timeout 60 dotnet "$app" check; done
'
