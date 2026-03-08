# COMMON PATHS
param($baseUrl='/')
$date = Get-Date -Format "yyyyMMdd"
$buildFolder = (Get-Item -Path "./" -Verbose).FullName
$slnFolder = Join-Path $buildFolder "../"
$outputFolder = Join-Path $buildFolder "outputs/production/" $date
$webHostFolder = Join-Path $slnFolder "src/Template.Web.Host"
$ngFolder = Join-Path $buildFolder "../../angular"

Write-Host "If this script were really going to do something `nit would do it on $baseUrl in the production environment !" -ForegroundColor Red
## CLEAR ######################################################################

Remove-Item $outputFolder -Force -Recurse -ErrorAction Ignore
New-Item -Path $outputFolder -ItemType Directory

## RESTORE NUGET PACKAGES #####################################################

Set-Location $slnFolder
dotnet restore

## PUBLISH WEB HOST PROJECT ###################################################

Set-Location $webHostFolder
dotnet publish -r win-x64 --output (Join-Path $outputFolder "host") /p:EnvironmentName=production

## PUBLISH ANGULAR UI PROJECT #################################################

Set-Location $ngFolder
& yarn
& ng build --output-path (Join-Path $outputFolder "web") --configuration production --base-href $baseUrl --aot --progress
Copy-Item (Join-Path $ngFolder "Dockerfile") (Join-Path $outputFolder "web")
Copy-Item (Join-Path $ngFolder "web.config") (Join-Path $outputFolder "web")

# Change UI configuration
$ngConfigPath = Join-Path $outputFolder "web/assets/appconfig.json"
(Get-Content $ngConfigPath) -replace "44311", "9901" | Set-Content $ngConfigPath
(Get-Content $ngConfigPath) -replace "4200", "9902" | Set-Content $ngConfigPath

$webConfigPath = Join-Path $outputFolder "web/web.config"
(Get-Content $webConfigPath) -replace "{BASE_URL}", ($baseUrl + "index.html") | Set-Content $webConfigPath

Write-Host "╔═════════════IT'S ALL DONE!═════════════╗" -ForegroundColor Green
Write-Host "║    ▒▒▒▒▒   ▒▒▒▒▒   ▒▒▒▒▒    ▄████▄     ║" -ForegroundColor Green
Write-Host "║   ▒ ▄▒ ▄▒ ▒ ▄▒ ▄▒ ▒ ▄▒ ▄▒  ███▄█▀      ║" -ForegroundColor Green
Write-Host "║   ▒▒▒▒▒▒▒ ▒▒▒▒▒▒▒ ▒▒▒▒▒▒▒ ▐████  █ █   ║" -ForegroundColor Green
Write-Host "║   ▒▒▒▒▒▒▒ ▒▒▒▒▒▒▒ ▒▒▒▒▒▒▒  █████▄      ║" -ForegroundColor Green
Write-Host "║   ▒ ▒ ▒ ▒ ▒ ▒ ▒ ▒ ▒ ▒ ▒ ▒   ▀████▀     ║" -ForegroundColor Green
Write-Host "║                                        ║" -ForegroundColor Green
Write-Host "║ █▀▄▀█ █▀▄▀█ █░░█ █▀▀█ █▀▀ █▀▀ ░▀░ █▀▀▄ ║" -ForegroundColor Green
Write-Host "║ █░▀░█ █░▀░█ █▄▄█ █▄▄█ ▀▀█ ▀▀█ ▀█▀ █░░█ ║" -ForegroundColor Green
Write-Host "║ ▀░░░▀ ▀░░░▀ ▄▄▄█ ▀░░▀ ▀▀▀ ▀▀▀ ▀▀▀ ▀░░▀ ║" -ForegroundColor Green
Write-Host "╚══════════════YASSIN.TECH═══════════════╝" -ForegroundColor Green

Set-Location $outputFolder
