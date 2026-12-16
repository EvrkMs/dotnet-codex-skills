#!/usr/bin/env bash
set -euo pipefail
dotnet --version
dotnet restore Probe --locked-mode
for name in Orders Stock Contracts; do
  mkdir "$name"
  echo '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup><Import Project="../edges.props"/></Project>' > "$name/$name.csproj"
done
cat > edges.props <<'EOF'
<Project>
  <ItemGroup Condition="'$(MSBuildProjectName)'=='Orders'">
    <ProjectReference Include="../Contracts/Contracts.csproj"/>
    <ProjectReference Include="../Stock/Stock.csproj" Condition="'$(Case)'=='unused' Or '$(Case)'=='cycle'"/>
  </ItemGroup>
  <ItemGroup Condition="'$(MSBuildProjectName)'=='Stock' And '$(Case)'=='cycle'">
    <ProjectReference Include="../Orders/Orders.csproj"/>
  </ItemGroup>
</Project>
EOF
for mode in clean unused cycle fixed; do
  for name in Orders Stock Contracts; do
    dotnet msbuild "$name/$name.csproj" -getItem:ProjectReference -p:Case="$mode" -p:Configuration=Release > "$mode-$name.json"
  done
done
echo 'namespace Contracts; public interface IPort {}' > Contracts/IPort.cs
echo 'public class Handler { public Contracts.IPort Pass(Contracts.IPort port)=>port; }' > Orders/Handler.cs
dotnet build Orders -c Release -p:Case=unused
(cd Probe; dotnet run --no-restore -c Release)
echo 'namespace Stock.Internal; internal class Hidden {}' > Stock/Hidden.cs
echo 'public class Handler { private static object Read()=>new Stock.Internal.Hidden(); }' > Orders/Handler.cs
expect_error(){
  if dotnet build Orders -c Release -p:Case=unused > log 2>&1; then echo "Missing $1"; exit 1; fi
  grep -m1 "$1" log || { cat log; exit 1; }
}
expect_error CS0122
echo 'public class Handler {}' > Orders/Handler.cs
dotnet build Orders -c Release -p:Case=unused
echo 'namespace Stock.Internal; public class Store {}' > Stock/Store.cs
echo 'public class Handler { public string Read()=>nameof(Stock.Internal.Store); }' > Orders/Handler.cs
dotnet build Orders -c Release -p:Case=unused
dotnet build Analyzer -c Release
echo '<Project><ItemGroup><Analyzer Include="../Analyzer/bin/Release/net10.0/Analyzer.dll"/></ItemGroup></Project>' > Orders/Directory.Build.targets
expect_error MOD001
echo 'public class Handler { public string Read()=>"Stock.Internal.Store"; }' > Orders/Handler.cs
dotnet build Orders -c Release -p:Case=fixed
