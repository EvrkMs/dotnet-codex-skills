#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
tar cf - render lab | docker run --rm -i -v avlab1222:/root/.nuget avalonia-lab:12.2.2 bash -ec '
cd /tmp; tar xf -
cd lab
cp View.axaml View.original
sed -i "s/CompiledBinding Caption/CompiledBinding MissingCaption/" View.axaml
if dotnet build -c Release -p:NuGetAudit=false > /tmp/negative; then exit 1; fi
grep MissingCaption /tmp/negative |head -1
mv View.original View.axaml
dotnet build -c Release --no-restore
cd ../render
Xvfb :77 -screen 0 1024x768x24 -nolisten tcp &
sleep 1; export DISPLAY=:77
cp Program.cs Program.original
sed -i "s/if(ticket==generation)//" Program.cs
dotnet build -c Release -p:NuGetAudit=false
if timeout -k 2 20 dotnet bin/Release/net10.0/Render.dll >/tmp/race 2>&1; then exit 2; fi
grep "late response" /tmp/race |head -1
cp Program.original Program.cs
dotnet build -c Release --no-restore
timeout -k 2 20 dotnet bin/Release/net10.0/Render.dll |grep PASS
' 2>&1 |tee raw/controls.txt
