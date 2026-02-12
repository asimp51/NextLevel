# CI/CD Automated Deployment Guide

## ASP.NET Zero 8.9.0 | .NET Core 3.1 | Azure DevOps | IIS

**Project**: NextLevel GRC
**Stack**: ASP.NET Zero 8.9.0, .NET Core 3.1, SQL Server, IIS
**CI/CD Platform**: Azure DevOps Pipelines
**Target**: IIS on Windows Server
**Last Updated**: February 2026

---

## Table of Contents

1. [Architecture Overview](#1-architecture-overview)
2. [Prerequisites](#2-prerequisites)
3. [Windows Server Setup](#3-windows-server-setup)
4. [Azure DevOps Project Setup](#4-azure-devops-project-setup)
5. [Build Pipeline (CI)](#5-build-pipeline-ci)
6. [Release Pipeline (CD)](#6-release-pipeline-cd)
7. [App Settings & Environment Configuration](#7-app-settings--environment-configuration)
8. [IIS Configuration](#8-iis-configuration)
9. [Deployment Group Setup](#9-deployment-group-setup)
10. [Database Migration Strategy](#10-database-migration-strategy)
11. [Rollback Strategy](#11-rollback-strategy)
12. [Troubleshooting](#12-troubleshooting)
13. [Checklist](#13-checklist)

---

## 1. Architecture Overview

### Deployment Flow

```
Developer Push (master)
       |
       v
Azure DevOps Build Pipeline (CI)
  - Restore NuGet packages
  - Install Node.js & Yarn
  - Build frontend bundles
  - Build .NET solution
  - Publish Web.Mvc artifact
  - Publish Migrator artifact
       |
       v
Azure DevOps Release Pipeline (CD)
  - Stage 1: Run Database Migrator
  - Stage 2: Deploy to IIS via Deployment Group
       |
       v
Windows Server (IIS)
  - App taken offline (app_offline.htm)
  - Files deployed
  - App brought back online
  - IIS App Pool recycled
```

### Projects Involved

| Project | Purpose | Artifact |
|---------|---------|----------|
| `GRC.Web.Mvc` | Main web application | `web-drop.zip` |
| `GRC.Migrator` | Database migration tool | `migrator-drop/` |
| `GRC.Web.Mvc` (frontend) | Yarn bundles (JS/CSS) | Included in web-drop |

---

## 2. Prerequisites

### On Development Machine
- Azure DevOps account with a project created
- Git repository connected to Azure DevOps (or GitHub with Azure DevOps integration)
- Personal Access Token (PAT) for agent registration

### On Windows Server
| Requirement | Version | Download |
|-------------|---------|----------|
| .NET Core Hosting Bundle | 3.1.x | [Microsoft Download](https://dotnet.microsoft.com/download/dotnet/3.1) |
| Web Deploy | 3.6+ | [Microsoft Download](https://www.iis.net/downloads/microsoft/web-deploy) |
| IIS | 10.0+ | Windows Server Feature |
| SQL Server | 2016+ | Already installed |
| Azure DevOps Agent | Latest | Downloaded from Azure DevOps |

### Azure DevOps Requirements
- **Project** with Pipelines enabled
- **Service Connection** (if using separate build/deploy servers)
- **Deployment Group** for self-hosted IIS deployment
- **Variable Groups** for environment-specific settings

---

## 3. Windows Server Setup

### 3.1 Install .NET Core 3.1 Hosting Bundle

```powershell
# Download and install .NET Core 3.1 Hosting Bundle
# After installation, restart IIS:
iisreset /restart
```

> **Important**: The Hosting Bundle must be installed AFTER IIS. If IIS was installed after the bundle, re-run the bundle installer or run `dotnet-hosting-3.1.x-win.exe /repair`.

### 3.2 Verify .NET Core Module

```powershell
# Check if AspNetCoreModuleV2 is registered in IIS
Get-WebGlobalModule | Where-Object { $_.Name -like "*AspNetCore*" }
```

Expected output:
```
Name                  : AspNetCoreModuleV2
Image                 : C:\Program Files\IIS\Asp.Net Core Module\V2\aspnetcorev2.dll
```

### 3.3 Install Web Deploy

```powershell
# Option 1: Web Platform Installer
# Option 2: Direct MSI download from Microsoft
# Ensure "Web Deployment Tool" service is running:
Get-Service -Name MsDepSvc
```

### 3.4 Create Deployment Folder

```powershell
# Create the application directory
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\GRC" -Force

# Set permissions for App Pool identity
$acl = Get-Acl "C:\inetpub\wwwroot\GRC"
$rule = New-Object System.Security.AccessControl.FileSystemAccessRule(
    "IIS AppPool\GRC-AppPool", "FullControl", "ContainerInherit,ObjectInherit", "None", "Allow"
)
$acl.SetAccessRule($rule)
Set-Acl "C:\inetpub\wwwroot\GRC" $acl
```

### 3.5 Create Logs Folder

```powershell
New-Item -ItemType Directory -Path "C:\inetpub\wwwroot\GRC\logs" -Force
```

---

## 4. Azure DevOps Project Setup

### 4.1 Create Project

1. Go to `https://dev.azure.com/YOUR_ORG`
2. Click **New Project** > Name: `NextLevel-GRC`
3. Select **Git** for version control

### 4.2 Connect Repository

**Option A: Azure Repos (built-in)**
```bash
git remote add azure https://dev.azure.com/YOUR_ORG/NextLevel-GRC/_git/NextLevel-GRC
git push azure master
```

**Option B: GitHub Integration**
1. Project Settings > Service Connections > New > GitHub
2. Authorize with GitHub account
3. In Pipeline, select GitHub repository

### 4.3 Create Variable Groups

Go to **Pipelines > Library > + Variable Group**:

**Variable Group: `GRC-Production`**

| Variable | Value | Secret? |
|----------|-------|---------|
| `ConnectionStrings.Default` | `Server=PROD-SQL;Database=GRCDb;Trusted_Connection=True;` | Yes |
| `App.ServerRootAddress` | `https://grc.yourdomain.com/` | No |
| `App.ClientRootAddress` | `https://grc.yourdomain.com/` | No |
| `App.CorsOrigins` | `https://grc.yourdomain.com` | No |
| `IIS.SiteName` | `GRC-Web` | No |
| `IIS.PhysicalPath` | `C:\inetpub\wwwroot\GRC` | No |
| `Abp.RedisCache.ConnectionString` | `localhost:6379` | Yes |

**Variable Group: `GRC-Staging`** (optional, for staging environment)

| Variable | Value | Secret? |
|----------|-------|---------|
| `ConnectionStrings.Default` | `Server=STAGING-SQL;Database=GRCDb_Staging;...` | Yes |
| `App.ServerRootAddress` | `https://grc-staging.yourdomain.com/` | No |

---

## 5. Build Pipeline (CI)

### 5.1 Pipeline File

Create `azure-pipelines.yml` in the repository root:

```yaml
# =============================================================================
# NextLevel GRC - Build Pipeline (CI)
# ASP.NET Zero 8.9.0 | .NET Core 3.1
# =============================================================================

trigger:
  branches:
    include:
      - master
  paths:
    exclude:
      - docs/*
      - '*.md'
      - CLAUDE.md

pr:
  branches:
    include:
      - master

pool:
  vmImage: 'windows-latest'

variables:
  solution: 'GRC.All.sln'
  buildConfiguration: 'Release'
  webProject: 'src/GRC.Web.Mvc/GRC.Web.Mvc.csproj'
  migratorProject: 'src/GRC.Migrator/GRC.Migrator.csproj'
  hostProject: 'src/GRC.Web.Host/GRC.Web.Host.csproj'

stages:

# =============================================================================
# Stage 1: Build
# =============================================================================
- stage: Build
  displayName: 'Build & Publish'
  jobs:
  - job: BuildJob
    displayName: 'Build GRC Solution'
    steps:

    # -------------------------------------------------------------------------
    # Step 1: Install .NET Core 3.1 SDK
    # -------------------------------------------------------------------------
    - task: UseDotNet@2
      displayName: 'Install .NET Core 3.1 SDK'
      inputs:
        packageType: 'sdk'
        version: '3.1.x'
        installationPath: $(Agent.ToolsDirectory)/dotnet

    # -------------------------------------------------------------------------
    # Step 2: Restore NuGet Packages
    # -------------------------------------------------------------------------
    - task: NuGetToolInstaller@1
      displayName: 'Install NuGet Tool'

    - task: NuGetCommand@2
      displayName: 'Restore NuGet Packages'
      inputs:
        restoreSolution: '$(solution)'
        feedsToUse: 'config'
        nugetConfigPath: 'NuGet.Config'

    # -------------------------------------------------------------------------
    # Step 3: Install Node.js and Build Frontend
    # -------------------------------------------------------------------------
    - task: NodeTool@0
      displayName: 'Install Node.js 14.x'
      inputs:
        versionSpec: '14.x'

    - script: |
        cd src/GRC.Web.Mvc
        npm install -g yarn
        yarn install --frozen-lockfile
        yarn create-bundles
      displayName: 'Install Yarn & Build Frontend Bundles'

    # -------------------------------------------------------------------------
    # Step 4: Build Solution
    # -------------------------------------------------------------------------
    - task: DotNetCoreCLI@2
      displayName: 'Build Solution (Release)'
      inputs:
        command: 'build'
        projects: '$(solution)'
        arguments: '--configuration $(buildConfiguration) --no-restore'

    # -------------------------------------------------------------------------
    # Step 5: Publish Web.Mvc
    # -------------------------------------------------------------------------
    - task: DotNetCoreCLI@2
      displayName: 'Publish GRC.Web.Mvc'
      inputs:
        command: 'publish'
        publishWebProjects: false
        projects: '$(webProject)'
        arguments: '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)/web --no-build'
        zipAfterPublish: true

    # -------------------------------------------------------------------------
    # Step 6: Publish Migrator
    # -------------------------------------------------------------------------
    - task: DotNetCoreCLI@2
      displayName: 'Publish GRC.Migrator'
      inputs:
        command: 'publish'
        publishWebProjects: false
        projects: '$(migratorProject)'
        arguments: '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)/migrator --no-build'
        zipAfterPublish: false

    # -------------------------------------------------------------------------
    # Step 7: Publish Build Artifacts
    # -------------------------------------------------------------------------
    - task: PublishBuildArtifacts@1
      displayName: 'Upload Web Artifact'
      inputs:
        PathtoPublish: '$(Build.ArtifactStagingDirectory)/web'
        ArtifactName: 'web-drop'
        publishLocation: 'Container'

    - task: PublishBuildArtifacts@1
      displayName: 'Upload Migrator Artifact'
      inputs:
        PathtoPublish: '$(Build.ArtifactStagingDirectory)/migrator'
        ArtifactName: 'migrator-drop'
        publishLocation: 'Container'

    # -------------------------------------------------------------------------
    # Step 8: Build Summary
    # -------------------------------------------------------------------------
    - script: |
        echo "========================================="
        echo "Build completed successfully!"
        echo "Configuration: $(buildConfiguration)"
        echo "Build Number: $(Build.BuildNumber)"
        echo "========================================="
      displayName: 'Build Summary'
```

### 5.2 Pipeline Configuration Notes

| Setting | Value | Why |
|---------|-------|-----|
| `trigger: master` | Auto-build on push to master | Continuous Integration |
| `paths.exclude: docs/*` | Skip build for docs-only changes | Saves build minutes |
| `--frozen-lockfile` | Yarn uses exact lockfile versions | Reproducible builds |
| `--no-build` in publish | Avoids rebuilding after build step | Faster pipeline |
| `zipAfterPublish: true` (web) | Creates deployment zip | Required for IIS deploy task |
| `zipAfterPublish: false` (migrator) | Keeps files loose | Migrator runs as console app |

---

## 6. Release Pipeline (CD)

### 6.1 Create Release Pipeline

1. Go to **Pipelines > Releases > New Pipeline**
2. Select **Empty Job** template
3. Add artifact: Select your build pipeline (`GRC-CI`)
4. Enable **Continuous Deployment trigger** (lightning bolt icon on artifact)

### 6.2 Stage Configuration

#### Stage 1: Database Migration

**Job Type**: Deployment Group Job
**Deployment Group**: `GRC-Production`

| Task # | Task Type | Configuration |
|--------|-----------|---------------|
| 1 | **Command Line** | Run Migrator |

**Task 1 - Run Migrator:**
```
Display Name: Run Database Migrations
Tool: dotnet
Arguments: GRC.Migrator.dll
Working Directory: $(System.DefaultWorkingDirectory)/_GRC-CI/migrator-drop/GRC.Migrator
```

> **Important**: The Migrator reads `appsettings.json` for the connection string. Ensure the Production connection string is configured via variable substitution or a separate `appsettings.Production.json`.

#### Stage 2: Deploy to IIS

**Job Type**: Deployment Group Job
**Deployment Group**: `GRC-Production`

| Task # | Task Type | Configuration |
|--------|-----------|---------------|
| 1 | **IIS Web App Manage** | Create/Update App Pool & Site |
| 2 | **IIS Web App Deploy** | Deploy the application |

**Task 1 - Manage IIS Web App:**
```yaml
Task: IISWebAppManagementOnMachineGroup@0
Inputs:
  IISDeploymentType: 'IISWebsite'
  ActionIISWebsite: 'CreateOrUpdateWebsite'
  WebsiteName: '$(IIS.SiteName)'           # From variable group
  WebsitePhysicalPath: '$(IIS.PhysicalPath)' # From variable group
  AddBinding: true
  Bindings: |
    {
      "bindings": [
        {
          "protocol": "https",
          "ipAddress": "*",
          "port": "443",
          "hostname": "grc.yourdomain.com",
          "sslThumbprint": "YOUR_SSL_CERT_THUMBPRINT",
          "sniFlag": true
        }
      ]
    }
  CreateOrUpdateAppPoolForWebsite: true
  AppPoolNameForWebsite: 'GRC-AppPool'
  DotNetVersionForWebsite: 'No Managed Code'
  PipeLineModeForWebsite: 'Integrated'
```

**Task 2 - Deploy IIS Web App:**
```yaml
Task: IISWebAppDeploymentOnMachineGroup@0
Inputs:
  WebSiteName: '$(IIS.SiteName)'
  Package: '$(System.DefaultWorkingDirectory)/_GRC-CI/web-drop/**/*.zip'
  TakeAppOfflineFlag: true                    # Shows maintenance page during deploy
  RemoveAdditionalFilesFlag: false            # Don't delete uploaded files
  ExcludeFilesFromAppDataFlag: true           # Preserve App_Data folder
  XmlVariableSubstitution: true               # Replace appsettings values
  JSONVariableSubstitution: 'appsettings.json' # Replace JSON config values
```

### 6.3 Variable Substitution

Link the `GRC-Production` variable group to the Release pipeline:

1. Release Pipeline > **Variables** tab
2. **Variable Groups** > Link > Select `GRC-Production`

The `JSONVariableSubstitution: 'appsettings.json'` setting automatically replaces values in `appsettings.json` using pipeline variables:

```
Pipeline Variable Name          →  JSON Path
─────────────────────────────────────────────────
ConnectionStrings.Default       →  $.ConnectionStrings.Default
App.ServerRootAddress           →  $.App.ServerRootAddress
App.ClientRootAddress           →  $.App.ClientRootAddress
```

---

## 7. App Settings & Environment Configuration

### 7.1 appsettings.json (Development - checked into source)

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost;Database=GRCDb;Trusted_Connection=True;"
  },
  "App": {
    "ServerRootAddress": "https://localhost:44302/",
    "ClientRootAddress": "https://localhost:44302/",
    "CorsOrigins": "https://localhost:44302"
  }
}
```

### 7.2 appsettings.Production.json (optional, checked into source)

```json
{
  "App": {
    "ServerRootAddress": "https://grc.yourdomain.com/",
    "ClientRootAddress": "https://grc.yourdomain.com/",
    "CorsOrigins": "https://grc.yourdomain.com"
  },
  "Abp": {
    "RedisCache": {
      "ConnectionString": "localhost:6379",
      "DatabaseId": -1
    }
  }
}
```

> **Note**: The connection string is **NOT** in `appsettings.Production.json` — it's injected by the pipeline via variable substitution for security.

### 7.3 Set Environment on IIS

```powershell
# Set ASPNETCORE_ENVIRONMENT for the App Pool
# Option 1: via web.config (recommended for IIS)
# Already handled by the aspNetCore element in web.config

# Option 2: via Environment Variable (machine-wide)
[Environment]::SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "Production", "Machine")
```

In `web.config`, add the environment variable:
```xml
<aspNetCore processPath="dotnet" arguments=".\GRC.Web.Mvc.dll"
            stdoutLogEnabled="true"
            stdoutLogFile=".\logs\stdout"
            hostingModel="InProcess">
  <environmentVariables>
    <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
  </environmentVariables>
</aspNetCore>
```

---

## 8. IIS Configuration

### 8.1 Create Application Pool

```powershell
Import-Module WebAdministration

# Create App Pool - No Managed Code (required for .NET Core)
New-WebAppPool -Name "GRC-AppPool"
Set-ItemProperty IIS:\AppPools\GRC-AppPool -Name managedRuntimeVersion -Value ""
Set-ItemProperty IIS:\AppPools\GRC-AppPool -Name processModel.identityType -Value "ApplicationPoolIdentity"

# Performance settings
Set-ItemProperty IIS:\AppPools\GRC-AppPool -Name startMode -Value "AlwaysRunning"
Set-ItemProperty IIS:\AppPools\GRC-AppPool -Name recycling.periodicRestart.time -Value "00:00:00"

# Set idle timeout to 0 (never idle)
Set-ItemProperty IIS:\AppPools\GRC-AppPool -Name processModel.idleTimeout -Value "00:00:00"
```

### 8.2 Create Website

```powershell
# Create Website
New-Website -Name "GRC-Web" `
  -PhysicalPath "C:\inetpub\wwwroot\GRC" `
  -ApplicationPool "GRC-AppPool" `
  -Port 443 -Ssl `
  -HostHeader "grc.yourdomain.com"

# Bind SSL Certificate
$cert = Get-ChildItem -Path Cert:\LocalMachine\My | Where-Object { $_.Subject -like "*grc.yourdomain.com*" }
New-WebBinding -Name "GRC-Web" -Protocol "https" -Port 443 -HostHeader "grc.yourdomain.com" -SslFlags 1
$binding = Get-WebBinding -Name "GRC-Web" -Protocol "https"
$binding.AddSslCertificate($cert.Thumbprint, "My")
```

### 8.3 Folder Permissions

```powershell
# Grant App Pool identity access to the site folder
$sitePath = "C:\inetpub\wwwroot\GRC"
$acl = Get-Acl $sitePath
$accessRule = New-Object System.Security.AccessControl.FileSystemAccessRule(
    "IIS AppPool\GRC-AppPool",
    "FullControl",
    "ContainerInherit,ObjectInherit",
    "None",
    "Allow"
)
$acl.SetAccessRule($accessRule)
Set-Acl $sitePath $acl

# Grant write access to logs folder
$logsPath = "C:\inetpub\wwwroot\GRC\logs"
if (-not (Test-Path $logsPath)) { New-Item -ItemType Directory -Path $logsPath }
```

### 8.4 web.config Reference

This file is auto-generated by `dotnet publish`, but verify it contains:

```xml
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <location path="." inheritInChildApplications="false">
    <system.webServer>
      <handlers>
        <add name="aspNetCore" path="*" verb="*"
             modules="AspNetCoreModuleV2" resourceType="Unspecified" />
      </handlers>
      <aspNetCore processPath="dotnet"
                  arguments=".\GRC.Web.Mvc.dll"
                  stdoutLogEnabled="true"
                  stdoutLogFile=".\logs\stdout"
                  hostingModel="InProcess">
        <environmentVariables>
          <environmentVariable name="ASPNETCORE_ENVIRONMENT" value="Production" />
        </environmentVariables>
      </aspNetCore>
    </system.webServer>
  </location>
</configuration>
```

---

## 9. Deployment Group Setup

Since the application deploys to a self-hosted Windows Server with IIS, a **Deployment Group** is required.

### 9.1 Create Deployment Group

1. Azure DevOps > **Project Settings** > **Pipelines** > **Deployment Groups**
2. Click **+ New**
3. Name: `GRC-Production`
4. Description: `Production IIS Server for GRC application`

### 9.2 Register the Server

Azure DevOps generates a PowerShell script. Run it on the Windows Server **as Administrator**:

```powershell
# Example (your script will differ - copy from Azure DevOps UI)
$ErrorActionPreference = "Stop"
$env:VSTS_AGENT_INPUT_URL = "https://dev.azure.com/YOUR_ORG"
$env:VSTS_AGENT_INPUT_AUTH = "pat"
$env:VSTS_AGENT_INPUT_TOKEN = "YOUR_PAT_TOKEN"
$env:VSTS_AGENT_INPUT_POOL = "GRC-Production"
$env:VSTS_AGENT_INPUT_AGENT = "GRC-PROD-SERVER"

# Download and configure agent
mkdir C:\azagent
cd C:\azagent
Invoke-WebRequest -Uri "https://vstsagentpackage.azureedge.net/agent/..." -OutFile agent.zip
Expand-Archive -Path agent.zip -DestinationPath .
.\config.cmd --deploymentgroup --deploymentgroupname "GRC-Production" `
  --url "https://dev.azure.com/YOUR_ORG" `
  --auth pat --token "YOUR_PAT" `
  --projectname "NextLevel-GRC" `
  --agent "GRC-PROD-SERVER" `
  --runAsService --windowsLogonAccount "NT AUTHORITY\SYSTEM"
```

### 9.3 Verify Agent Status

After registration:
1. Azure DevOps > Deployment Groups > `GRC-Production`
2. Server should show as **Online** with a green dot
3. Tags can be added (e.g., `web`, `production`) for targeting

---

## 10. Database Migration Strategy

### 10.1 Automatic Migration (via Migrator)

The `GRC.Migrator` console app handles Entity Framework migrations:

```
Pipeline Flow:
  Build Migrator → Publish artifact → Run on server → Apply pending migrations
```

**Release Pipeline Task:**
```yaml
- task: CmdLine@2
  displayName: 'Run Database Migrations'
  inputs:
    script: 'dotnet GRC.Migrator.dll'
    workingDirectory: '$(System.DefaultWorkingDirectory)/_GRC-CI/migrator-drop/GRC.Migrator'
  env:
    ConnectionStrings__Default: $(ConnectionStrings.Default)
```

### 10.2 Migration Safety Rules

| Rule | Description |
|------|-------------|
| Always backup first | Take DB backup before migration runs |
| Test on staging | Run migrations on staging environment first |
| No data-loss migrations | Avoid `DROP TABLE` or `DROP COLUMN` without data migration |
| Idempotent migrations | Migrator should handle re-runs gracefully |

### 10.3 Pre-Deployment Backup Script

Add as a task before migration:

```powershell
# backup-database.ps1
$serverName = "YOUR_SQL_SERVER"
$databaseName = "GRCDb"
$backupPath = "C:\Backups\GRCDb_$(Get-Date -Format 'yyyyMMdd_HHmmss').bak"

Invoke-Sqlcmd -ServerInstance $serverName -Query @"
BACKUP DATABASE [$databaseName]
TO DISK = N'$backupPath'
WITH NOFORMAT, INIT, SKIP, NOREWIND, NOUNLOAD, STATS = 10
"@

Write-Host "Backup completed: $backupPath"
```

---

## 11. Rollback Strategy

### 11.1 Application Rollback

**Option A: Re-deploy previous build**
1. Azure DevOps > Releases > Select previous successful release
2. Click **Redeploy** on the Production stage

**Option B: Manual rollback**
```powershell
# On the server, keep previous deployment folders
$currentPath = "C:\inetpub\wwwroot\GRC"
$backupPath = "C:\inetpub\wwwroot\GRC_backup_$(Get-Date -Format 'yyyyMMdd')"

# Before deployment (add as pre-deploy script)
Copy-Item -Path $currentPath -Destination $backupPath -Recurse

# To rollback
Stop-WebAppPool -Name "GRC-AppPool"
Remove-Item -Path $currentPath -Recurse -Force
Copy-Item -Path $backupPath -Destination $currentPath -Recurse
Start-WebAppPool -Name "GRC-AppPool"
```

### 11.2 Database Rollback

```powershell
# Restore from backup taken before migration
$serverName = "YOUR_SQL_SERVER"
$databaseName = "GRCDb"
$backupFile = "C:\Backups\GRCDb_LATEST.bak"

Invoke-Sqlcmd -ServerInstance $serverName -Query @"
USE master;
ALTER DATABASE [$databaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [$databaseName] FROM DISK = N'$backupFile' WITH REPLACE;
ALTER DATABASE [$databaseName] SET MULTI_USER;
"@
```

---

## 12. Troubleshooting

### Common Issues

| Issue | Cause | Solution |
|-------|-------|----------|
| **502.5 - Process Failure** | .NET Core Hosting Bundle not installed | Install Hosting Bundle, run `iisreset` |
| **500.30 - ANCM In-Process Start Failure** | Wrong .NET Core version | Install matching .NET Core 3.1 runtime |
| **App Pool crashes on start** | Missing dependencies or config error | Check `logs\stdout` files |
| **Connection string not replaced** | Variable name mismatch | Ensure variable names match JSON paths exactly |
| **Migrator fails** | Wrong connection string in migrator | Set `ConnectionStrings__Default` env variable |
| **Permission denied on deploy** | App Pool identity lacks permissions | Grant FullControl to `IIS AppPool\GRC-AppPool` |
| **Yarn build fails** | Node.js version mismatch | Use Node.js 14.x (compatible with ASP.NET Zero 8.9) |
| **Files locked during deploy** | App not taken offline | Enable `TakeAppOfflineFlag: true` |
| **Old files remain after deploy** | `RemoveAdditionalFilesFlag: false` | Set to `true` (but exclude upload folders) |

### Checking Logs

```powershell
# Check stdout logs (IIS hosting)
Get-Content "C:\inetpub\wwwroot\GRC\logs\stdout_*.log" -Tail 50

# Check Windows Event Log
Get-EventLog -LogName Application -Source "IIS*" -Newest 20

# Check IIS logs
Get-Content "C:\inetpub\logs\LogFiles\W3SVC*\*.log" -Tail 50

# Check App Pool status
Get-WebAppPoolState -Name "GRC-AppPool"
```

### Verify Deployment

```powershell
# Check if the site is responding
Invoke-WebRequest -Uri "https://grc.yourdomain.com/Account/Login" -UseBasicParsing | Select StatusCode

# Check deployed DLL version
(Get-Item "C:\inetpub\wwwroot\GRC\GRC.Web.Mvc.dll").VersionInfo.FileVersion
```

---

## 13. Checklist

### One-Time Setup

- [ ] Azure DevOps project created
- [ ] Repository connected (Azure Repos or GitHub)
- [ ] .NET Core 3.1 Hosting Bundle installed on server
- [ ] Web Deploy installed on server
- [ ] IIS Application Pool created (`No Managed Code`)
- [ ] IIS Website created with SSL binding
- [ ] Folder permissions set for App Pool identity
- [ ] Deployment Group created in Azure DevOps
- [ ] Agent registered on Windows Server
- [ ] Variable Groups created with connection strings
- [ ] `azure-pipelines.yml` committed to repository
- [ ] Release Pipeline configured with stages
- [ ] SSL certificate installed and bound

### Per-Deployment Verification

- [ ] Build pipeline completed successfully (green)
- [ ] Frontend bundles built without errors
- [ ] Artifacts published (web-drop + migrator-drop)
- [ ] Database backup taken before migration
- [ ] Migrator ran successfully (no migration errors)
- [ ] Application deployed to IIS
- [ ] Site responds with HTTP 200
- [ ] Login page loads correctly
- [ ] Test critical functions (create record, view dashboard)
- [ ] Check stdout logs for errors

### Security Checklist

- [ ] Connection strings stored as secret variables (padlock icon)
- [ ] PAT tokens have minimal scope (Build read/write, Agent pools read/manage)
- [ ] `appsettings.Development.json` NOT deployed to production
- [ ] `ASPNETCORE_ENVIRONMENT` set to `Production`
- [ ] HTTPS enforced (HTTP redirect to HTTPS)
- [ ] Sensitive files excluded from deployment (`.env`, `credentials.json`)

---

## Quick Reference Commands

```powershell
# ---- IIS Management ----
iisreset                                    # Restart IIS
Restart-WebAppPool -Name "GRC-AppPool"      # Restart App Pool only
Stop-Website -Name "GRC-Web"                # Stop website
Start-Website -Name "GRC-Web"               # Start website

# ---- Deployment Agent ----
cd C:\azagent
.\config.cmd --help                         # Agent configuration help
Get-Service vstsagent*                      # Check agent service status

# ---- Quick Health Check ----
curl https://grc.yourdomain.com/health      # If health endpoint exists
Test-NetConnection grc.yourdomain.com -Port 443  # Check connectivity

# ---- Database ----
dotnet GRC.Migrator.dll                     # Run migrations manually
```

---

*Document Version: 1.0 | Created: February 2026 | Platform: ASP.NET Zero 8.9.0, .NET Core 3.1*
