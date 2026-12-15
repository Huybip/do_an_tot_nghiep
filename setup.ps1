# Run once from the repository root: powershell -ExecutionPolicy Bypass -File setup.ps1
param([string]$Connection = 'Server=.\SQLEXPRESS;Database=SAMS_AI;Trusted_Connection=True;TrustServerCertificate=True')
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run { dotnet @args; if ($LASTEXITCODE) { throw "dotnet $args failed" } }

$src = 'Server/src/SAMS.AI'
$api = "$src.API/SAMS.AI.API.csproj"; $infra = "$src.Infrastructure/SAMS.AI.Infrastructure.csproj"
$tests = 'Tests/SAMS.AI.Application.Tests/SAMS.AI.Application.Tests.csproj'

if (-not (Get-ChildItem *.sln, *.slnx)) { Run new sln -n SAMS_AI }
$existingProjects = @(dotnet sln list | ForEach-Object { $_.Trim() -replace '\\', '/' })
foreach ($p in "$src.Domain/SAMS.AI.Domain.csproj", "$src.Application/SAMS.AI.Application.csproj", $infra, $api, $tests) {
    if ($existingProjects -notcontains $p) {
        Run sln add $p --include-references false
    }
}

Run add $infra package Microsoft.EntityFrameworkCore.SqlServer
Run add $infra package Microsoft.AspNetCore.Authentication.JwtBearer
Run add $api package Microsoft.EntityFrameworkCore.Design
foreach ($pkg in 'Microsoft.NET.Test.Sdk', 'xunit', 'xunit.runner.visualstudio') { Run add $tests package $pkg }

$secure = Read-Host 'Password for the "admin" account (min 8 characters)' -AsSecureString
$password = [System.Net.NetworkCredential]::new('', $secure).Password
if ($password.Length -lt 8) { throw 'Password is too short.' }
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
# Piped as JSON so secrets never appear on a command line.
@{ 'ConnectionStrings:Default' = $Connection
   'Jwt:SigningKey' = [Convert]::ToBase64String($bytes)
   'Seed:AdminPassword' = $password } | ConvertTo-Json | dotnet user-secrets set --project $api
if ($LASTEXITCODE) { throw 'user-secrets failed' }

if (-not (Test-Path 'dotnet-tools.json') -and -not (Test-Path '.config/dotnet-tools.json')) { Run new tool-manifest }
Run tool install dotnet-ef
Run build
if (-not (Test-Path "$src.Infrastructure/Persistence/Migrations")) {
    Run ef migrations add InitialAuthOrg -p $infra -s $api -o Persistence/Migrations
}
Run ef database update -p $infra -s $api
Run test
Write-Host 'Done. Start the API with: dotnet run --project Server/src/SAMS.AI.API'
