$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
$harness = Join-Path $repo 'CafeStockAI.Application/bin/performance-harness'
New-Item -ItemType Directory -Force $harness | Out-Null
$legacy = git -C $repo show '474a92a:CafeStockAI.Application/DemandModel.cs'
if ($LASTEXITCODE -ne 0) { throw 'Karşılaştırma için 474a92a commit kaynağı gerekli.' }
$legacySource = ($legacy -join [Environment]::NewLine) -creplace '\bForecast\b', 'LegacyForecast' -creplace '\bDemandPoint\b', 'LegacyDemandPoint' -creplace '\bDemandModel\b', 'LegacyDemandModel'
[IO.File]::WriteAllText((Join-Path $harness 'LegacyDemandModel.cs'), $legacySource)
Copy-Item (Join-Path $PSScriptRoot 'forecast_performance_checks.cs') (Join-Path $harness 'Program.cs')
$project = '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable></PropertyGroup><ItemGroup><ProjectReference Include="../../CafeStockAI.Application.csproj" /></ItemGroup></Project>'
[IO.File]::WriteAllText((Join-Path $harness 'PerformanceHarness.csproj'), $project)
dotnet build (Join-Path $harness 'PerformanceHarness.csproj') -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:q
if ($LASTEXITCODE -ne 0) { throw 'Performans kontrolü derlenemedi.' }
dotnet (Join-Path $harness 'bin/Release/net8.0/PerformanceHarness.dll')
if ($LASTEXITCODE -ne 0) { throw 'Performans/eşitlik kontrolü başarısız.' }
