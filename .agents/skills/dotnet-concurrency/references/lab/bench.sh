#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
sdk=mcr.microsoft.com/dotnet/sdk@sha256:cf3f65c82e25016f002204a1940137934f5a368b4fa7084b6b744b08a4832eff
tar -cf - Bench/*.cs* | docker run --rm -i --cap-drop=ALL -u 1654:1654 -e HOME=/tmp -e DOTNET_CLI_TELEMETRY_OPTOUT=1 -e DOTNET_NOLOGO=1 "$sdk" bash -ec '
cd /tmp; tar xf -; cd Bench
dotnet build -c Release
app=bin/Release/net10.0/Bench.dll
dotnet "$app" check
run(){
  dotnet "$app" "$@" > log 2>&1 || { tail -80 log; exit 1; }
  sed -n "/^\/\/ \* Summary \*/,$ p" log
  grep -q "executed benchmarks: [1-9]" log
  ! grep -q "Benchmarks with issues" log || exit 1
}
run --job Dry --filter "*"
run --filter "*Counters.Atomic"
run --filter "*"
'
