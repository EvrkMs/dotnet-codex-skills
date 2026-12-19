#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p raw
tar cf - render | docker run --rm -i -v avlab1222:/root/.nuget avalonia-lab:12.2.2 bash -ec '
cd /tmp; tar xf -; cd render
dotnet build -c Release -p:NuGetAudit=false
ls /dev/dri || true
Xvfb :77 -screen 0 1024x768x24 -nolisten tcp &
sleep 1
export DISPLAY=:77
for i in 1 2 3; do timeout -k 3 25 dotnet bin/Release/net10.0/Render.dll; done' 2>&1 | tee raw/render.txt
