# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a **GRC (Governance, Risk & Compliance)** enterprise application built with **ASP.NET Core MVC** and **ABP Framework (ASP.NET Boilerplate)**. The system manages various compliance domains including:

- **Risk Management** - Risk assessment, mitigation, controls
- **Incident Management** - Safety incidents, investigations, corrective actions  
- **Internal Audits** - Audit planning, execution, findings
- **Training Management** - Skills tracking, training records
- **Document Control** - Document management, workflows
- **Objective Management** - Corporate goals, KPIs, tracking
- **BCM (Business Continuity Management)** - Business impact analysis, continuity planning
- **HSE (Health, Safety & Environment)** - Environmental aspects, hazards
- **MOC (Management of Change)** - Change control processes

## Architecture

**Multi-layered ABP application** with clear separation of concerns:

### Core Projects
- **GRC.Core** - Domain entities, business logic, domain services
- **GRC.Core.Shared** - Shared constants and DTOs
- **GRC.Application** - Application services, business workflows
- **GRC.Application.Shared** - Application service interfaces, DTOs
- **GRC.EntityFrameworkCore** - Data access layer, Entity Framework configurations

### Web Projects  
- **GRC.Web.Mvc** - Main MVC web application with UI
- **GRC.Web.Core** - Shared web infrastructure 
- **GRC.Web.Host** - Web API host for mobile/SPA clients
- **GRC.Web.Public** - Public-facing website

### Mobile Projects
- **GRC.Mobile.Shared** - Shared Xamarin code
- **GRC.Mobile.Droid** - Android application
- **GRC.Mobile.iOS** - iOS application

### Supporting Projects
- **GRC.Migrator** - Database migration tool
- **GRC.GraphQL** - GraphQL API layer
- **GRC.Application.Client** - Client proxy generation
- **GRC.FileStorage** - File/blob storage abstraction

## Common Development Commands

### Frontend Build Commands
```bash
# Build frontend assets for development with watch
cd src/GRC.Web.Mvc
yarn create-bundles

# Production build with minification
cd src/GRC.Web.Mvc  
yarn build
```

### Database Operations
```bash
# Run database migrations
cd src/GRC.Migrator
dotnet run

# Create new migration (from EntityFrameworkCore project)
cd src/GRC.EntityFrameworkCore
dotnet ef migrations add MigrationName
```

### Solution Build
```bash
# Build entire solution
dotnet build GRC.All.sln

# Run web application
cd src/GRC.Web.Mvc
dotnet run

# Run Web API host  
cd src/GRC.Web.Host
dotnet run
```

## Key Patterns

### Application Services
All business logic exposed through Application Services following pattern:
- Interface in `GRC.Application.Shared`
- Implementation in `GRC.Application` 
- DTOs for input/output with AutoMapper configurations

### Domain Structure
Each domain area (Risk, Incident, Audit, etc.) follows consistent structure:
- Entities in Core project
- Application services for CRUD operations
- Controllers in Web.Mvc for UI
- Views with Bootstrap/jQuery frontend

### Multi-tenancy
Application supports multi-tenant architecture via ABP Framework. Most entities inherit from tenant-aware base classes.

### File Organization
Domain areas organized by module (e.g., RiskManagement/, Inspection/, InternalAudit/) with consistent naming:
- `[Domain][Entity]AppService.cs` for application services
- `[Domain][Entity]Controller.cs` for MVC controllers  
- Views in `Areas/App/Views/[Domain]/`

## Development Notes

- Frontend uses **Gulp** for asset bundling (JavaScript/CSS minification)
- **jQuery + Bootstrap 4** for UI components
- **DevExpress** components for grids and reporting
- **SignalR** for real-time notifications
- Database supports **SQL Server** via Entity Framework Core
- File uploads handled through **Azure Blob Storage** integration