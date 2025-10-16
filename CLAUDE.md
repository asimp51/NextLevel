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

## CorrectiveAction Module Workflow Modifications

### Overview
The CorrectiveAction module was enhanced to allow creators and administrators better access to workflow sections while maintaining proper access controls for regular users.

### Key Changes Made

#### 1. Index Datatable Edit Visibility Fix
**File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/CorrectiveActions/Index.js`
- **Lines 75-82**: Enhanced edit button visibility condition to allow creators and assigned users to see edit options
- **Logic**: Users can see edit button if they have general edit permissions OR are the creator OR are assigned to any workflow step

#### 2. Workflow Section Access Control
**File**: `src/GRC.Web.Mvc/Areas/App/Views/CorrectiveActions/CreateOrEdit.cshtml`

##### Panel Overlay Admin Exceptions
Added `!IsGranted(AppPermissions.Pages_Administration)` to all panel overlay conditions:
- **Line 902**: Containment section overlay condition  
- **Line 1296**: Investigation section overlay condition
- **Line 1622**: Correction section overlay condition  
- **Line 1948**: Review and Approve section overlay condition
- **Line 2083**: Implementation section overlay condition
- **Line 2286**: Review and Verification section overlay condition

##### Creator Participation in Workflow
Enhanced workflow conditions to allow creators to participate when they have appropriate roles:
- **Lines 2651-2663**: Modified Save button conditions to allow creator participation
- **Lines 1287-1294**: Fixed containment section visibility for MR creators
- **Lines 1613-1620**: Fixed investigation section visibility for assigned creators
- **Lines 2074-2081**: Fixed implementation section visibility for assigned creators

### Access Control Behavior

#### Regular Users
- Can only work on workflow sections they're specifically assigned to
- Other sections show overlay restrictions with access denied messages
- Must have appropriate workflow assignments to participate

#### Admin Users (Pages_Administration permission)
- Have unrestricted access to all workflow sections regardless of assignments
- No overlay restrictions applied
- Can edit and modify any CorrectiveAction at any workflow stage

#### Creator/Initiator Users  
- Can see edit buttons in Index datatable for their own CARs
- Can participate in workflow sections when assigned appropriate roles
- Management Representatives (MR) can access MR functions on their own CARs
- Can access workflow sections when assigned (containment, investigation, etc.)

### Technical Implementation Details

#### Permission Checks Used
- `IsGranted(AppPermissions.Pages_Administration)` for admin bypass
- `AbpSession.UserId` comparisons for creator and assignment checks
- Role-based checks for Management Representative (IsMR)

#### Workflow Status Integration
- Status progression: WaitingForApproval → ReviewedAndAssigned → Containment → Investigation → Implementation → etc.
- Section visibility tied to workflow status progression
- Assignment-based access control integrated with status checks

### Files Modified
1. `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/CorrectiveActions/Index.js`
2. `src/GRC.Web.Mvc/Areas/App/Views/CorrectiveActions/CreateOrEdit.cshtml`

### Key Workflow Assignments
- `CreatorUserId` - Original CAR initiator
- `CorrectionAssignedTo` - Containment/Correction team member
- `InvestigationUserId` - Investigation/Cause Analysis team member  
- `CorrectiveUserId` - Corrective Action implementation team member
- `ReviewAndApproveUserId` - Review and approval team member
- `ReviewAndVerificationUserId` - Final verification team member

This implementation ensures proper segregation of duties while providing administrative flexibility and creator participation when appropriately assigned.
- Recovery Strategy
- MOC DDL
- DependencyDiagram
- Teams
- BCP
- BIGeneral ProcessVC
- Training Matrix
- Audit Module
- Document management