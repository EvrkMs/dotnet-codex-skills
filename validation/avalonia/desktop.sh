#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p raw
tar cf - desktop | docker run --rm -i -v avlab1222:/root/.nuget avalonia-lab:12.2.2 bash -ec '
cd /tmp; tar xf -; cd desktop
for mode in false true;do
 echo AOT=$mode
 dotnet publish -c Release -r linux-x64 --self-contained -p:PublishAot=$mode -p:NuGetAudit=false -p:DebugType=None -o /tmp/out-$mode
 du -sb --exclude="*.dbg" /tmp/out-$mode
 xvfb-run -a bash -ec "for i in 1 2 3; do time timeout 20 /tmp/out-$mode/Desktop; done"
done' 2>&1 |tee raw/desktop.txt
