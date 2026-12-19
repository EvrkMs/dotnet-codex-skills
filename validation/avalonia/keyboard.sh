#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
tar cf - lab | docker run --rm -i -v avlab1222:/root/.nuget avalonia-lab:12.2.2 bash -ec '
cd /tmp; tar xf -; cd lab
sed -i "/<\/StackPanel>/i <Button Name=\"Next\" Content=\"Next\"/>" View.axaml
sed -i "/Measure(name/i\   w.KeyPress(Avalonia.Input.Key.Tab,Avalonia.Input.RawInputModifiers.None,Avalonia.Input.PhysicalKey.Tab,null);w.KeyRelease(Avalonia.Input.Key.Tab,Avalonia.Input.RawInputModifiers.None,Avalonia.Input.PhysicalKey.Tab,null);Dispatcher.UIThread.RunJobs();if(!view.FindControl<Button>(\"Next\")!.IsFocused)throw new Exception(\"Tab\");Console.WriteLine(\"PASS Tab\");" Program.cs
dotnet run -c Release -p:NuGetAudit=false > /tmp/result || { cat /tmp/result;exit 1; }
grep Tab /tmp/result
' 2>&1 |tee raw/keyboard.txt
