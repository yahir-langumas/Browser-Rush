# Deploys an image already pushed to the "browserrush" Lightsail container service.
# Usage:  powershell -ExecutionPolicy Bypass -File .\deploy-lightsail.ps1 -Image ":browserrush.web.12"
# It asks for the database password and makes a new Django secret key; neither is saved on this PC.
param(
    [Parameter(Mandatory = $true)][string]$Image
)

$ErrorActionPreference = "Stop"
$aws     = "C:\Program Files\Amazon\AWSCLIV2\aws.exe"
$region  = "us-east-2"
$service = "browserrush"
$domain  = "browserrush.0fq2cg9mvkzy8.us-east-2.cs.amazonlightsail.com"
$dbHost  = "ls-fb83e11c484637da49aaf677ed96ba83c99e5166.cr4k8mq8ubty.us-east-2.rds.amazonaws.com"

$secure = Read-Host "Password for database user 'dbmasteruser'" -AsSecureString
$dbPassword = [Runtime.InteropServices.Marshal]::PtrToStringBSTR(
    [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))

$bytes = New-Object byte[] 48
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$secretKey = [Convert]::ToBase64String($bytes)

$containers = @{
    web = @{
        image = $Image
        ports = @{ "8000" = "HTTP" }
        environment = @{
            DJANGO_DEBUG                = "False"
            DJANGO_SECRET_KEY           = $secretKey
            DJANGO_ALLOWED_HOSTS        = $domain
            DJANGO_CSRF_TRUSTED_ORIGINS = "https://$domain"
            DB_HOST                     = $dbHost
            DB_PORT                     = "5432"
            DB_NAME                     = "dbmaster"
            DB_USER                     = "dbmasteruser"
            DB_PASSWORD                 = $dbPassword
        }
    }
}
# Health checks can arrive with a Host Django rejects (400), so any non-5xx answer counts as healthy.
$endpoint = @{
    containerName = "web"
    containerPort = 8000
    healthCheck   = @{ path = "/"; successCodes = "200-499"; intervalSeconds = 10; timeoutSeconds = 5; healthyThreshold = 2; unhealthyThreshold = 3 }
}

$containersFile = Join-Path $env:TEMP "br-containers.json"
$endpointFile   = Join-Path $env:TEMP "br-endpoint.json"
try {
    # Written without a byte-order mark so the AWS CLI can read them.
    [IO.File]::WriteAllText($containersFile, ($containers | ConvertTo-Json -Depth 5))
    [IO.File]::WriteAllText($endpointFile, ($endpoint | ConvertTo-Json -Depth 5))
    & $aws lightsail create-container-service-deployment --region $region --service-name $service `
        --containers "file://$containersFile" --public-endpoint "file://$endpointFile" `
        --query "containerService.state" --output text
    if ($LASTEXITCODE -ne 0) { throw "Deployment request failed." }
} finally {
    # These files hold the password and secret key, so remove them right away.
    Remove-Item $containersFile, $endpointFile -ErrorAction SilentlyContinue
}

Write-Host "Deployment started. Waiting for it to finish (a few minutes)..."
do {
    Start-Sleep -Seconds 20
    $state = & $aws lightsail get-container-services --region $region --service-name $service --query "containerServices[0].state" --output text
    Write-Host "  status: $state"
} while ($state -eq "DEPLOYING")

if ($state -eq "RUNNING") {
    Write-Host "Live at https://$domain"
} else {
    Write-Host "Deployment did not reach RUNNING. Check the Logs tab of the browserrush service in Lightsail."
}
