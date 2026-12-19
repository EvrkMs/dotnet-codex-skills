#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p raw
tar cf - lab | docker run --rm -i -v avlab1222:/root/.nuget mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff bash -ec '
cd /tmp; tar xf -; cd lab
dotnet build -c Release -p:NuGetAudit=false
for mode in 0 1 2; do
 echo "mode $mode"
 DOTNET_TieredCompilation=$((mode>0)) DOTNET_TieredPGO=$((mode==2)) DOTNET_TC_CallCountingDelayMs=0 DOTNET_JitStdOutFile=/tmp/code-$mode.txt DOTNET_JitDisasm="Lab.Program:Box Lab.Program:Capture" dotnet bin/Release/net10.0/Lab.dll
 cat /tmp/code-$mode.txt
done' | sed -E 's/0x[0-9A-Fa-f]{8,}/ADDR/g' | tee raw/runtime.txt
