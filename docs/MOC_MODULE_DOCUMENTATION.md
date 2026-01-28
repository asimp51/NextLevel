# MOC (Management of Change) Module Documentation

## Overview

The Management of Change (MOC) module provides a comprehensive system for managing organizational changes, including document changes, process modifications, equipment changes, and more. It integrates with the Document Management System (DMS), approval workflows, and task management.

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [Integration 1: Document Reference (DMS Link)](#integration-1-document-reference-dms-link)
3. [Integration 2: Approval Workflow (ProjectFile)](#integration-2-approval-workflow-projectfile)
4. [Integration 3: Documents Vault (Azure Blob)](#integration-3-documents-vault-azure-blob)
5. [Integration 4: Task Management](#integration-4-task-management)
6. [MOC Lifecycle Flow](#moc-lifecycle-flow)
7. [Key Entities](#key-entities)
8. [API Endpoints](#api-endpoints)
9. [Frontend Components](#frontend-components)
10. [Configuration](#configuration)

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              MOC MODULE                                          │
│                        (ManagementOfChange Entity)                               │
├─────────────────────────────────────────────────────────────────────────────────┤
│                                                                                  │
│   ┌──────────────────┐    ┌──────────────────┐    ┌──────────────────┐          │
│   │ DocumentMgmtId   │    │  ProjectFileId   │    │  Documents Vault │          │
│   │   (FK to DMS)    │    │ (FK to Workflow) │    │  (Azure Blob)    │          │
│   └────────┬─────────┘    └────────┬─────────┘    └────────┬─────────┘          │
│            │                       │                       │                     │
└────────────┼───────────────────────┼───────────────────────┼─────────────────────┘
             │                       │                       │
             ▼                       ▼                       ▼
┌─────────────────────┐  ┌─────────────────────┐  ┌─────────────────────┐
│  INTEGRATION 1      │  │  INTEGRATION 2      │  │  INTEGRATION 3      │
│  Document Reference │  │  Approval Workflow  │  │  File Attachments   │
│  (DMS Controlled)   │  │  (ProjectFile)      │  │  (Azure Blob)       │
└─────────────────────┘  └─────────────────────┘  └─────────────────────┘
```

### Key Relationships

| Field | Foreign Key To | Purpose |
|-------|----------------|---------|
| `DocumentManagementId` | `DocumentManagement` | Links to controlled document in DMS |
| `ProjectFileId` | `ProjectFile` | Links to approval workflow |
| `OrganizationUnitId` | `OrganizationUnit` | Department/Location |
| `TypeOfChangeId` | `TypeOfChange` | Type of change category |

---

## Integration 1: Document Reference (DMS Link)

### Purpose
Link MOC to existing controlled documents that need to be changed.

### How It Works

```
┌─────────────────────────────────────────────────────────────────┐
│                    DOCUMENT MANAGEMENT SYSTEM                    │
│                      (DocumentManagement)                        │
├─────────────────────────────────────────────────────────────────┤
│  • DocumentName                                                  │
│  • DocumentNumber                                                │
│  • Version, Revision                                             │
│  • DocumentType, Category                                        │
│  • Current File (Azure Blob)                                     │
│  • Reviewers, Approvers                                          │
│  • View/Change Rights                                            │
└─────────────────────────────────────────────────────────────────┘
                              ▲
                              │ DocumentManagementId
                              │
┌─────────────────────────────────────────────────────────────────┐
│                         MOC RECORD                               │
│   "We need to change Document XYZ"                               │
│   ┌─────────────────────────────────────────────────────────┐   │
│   │  Documents Dropdown  ──► Select existing DMS document   │   │
│   └─────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
```

### Flow

1. User creates MOC for document change
2. Selects document from DMS dropdown (shows all controlled documents)
3. `MOC.DocumentManagementId` = Selected Document ID
4. MOC now "references" which document needs change
5. After MOC approval → Document can be revised in DMS

### Related Files

- **Entity**: `src/GRC.Core/MOC/ManagementOfChange.cs` (Line 33: `DocumentManagementId`)
- **View**: `_CreateOrEditModal.cshtml` (Line 422-426: Document dropdown)
- **AppService**: `ManagementOfChangesAppService.cs` - `GetAllDocumentManagementForTableDropdown()`

---

## Integration 2: Approval Workflow (ProjectFile)

### Purpose
Route MOC through multi-stage approval process before implementation.

### Workflow Types

| FlowType | Name | Description |
|----------|------|-------------|
| 1 | Parallel | All approvers act simultaneously |
| 2 | Serial | Approvers act one after another |
| 3 | Custom | Multi-stage with mixed parallel/serial |

### Workflow Step Types

| WorkflowType | Name | User Action |
|--------------|------|-------------|
| 1 | Approval | Approve / Reject |
| 2 | Acknowledgement | Acknowledge receipt |
| 3 | Review | Review with comments |
| 4 | eSign | Electronic signature |
| 5 | DocuSign | DocuSign integration |
| 6 | eID | Electronic ID verification |

### Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                      PROJECT FILE                                │
│                  (Approval Workflow Engine)                      │
├─────────────────────────────────────────────────────────────────┤
│  • Title (MOC Approval - MOC-001)                                │
│  • FlowType (1=Parallel, 2=Serial, 3=Custom)                     │
│  • ResolutionStatus (1=Pending, 2=Approved, 3=Rejected)          │
│  • ModuleId = 13 (MOC)                                           │
│  • RecordId = MOC.Id                                             │
└─────────────────────────────────────────────────────────────────┘
                              │
                              │ Has Many
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│                  PROJECT FILE WORKFLOWS                          │
│                    (Approval Steps)                              │
├─────────────────────────────────────────────────────────────────┤
│  Stage 1: Department Review                                      │
│    ├── User A (StepOrder: 1) ──► Approve/Reject                  │
│    └── User B (StepOrder: 2) ──► Approve/Reject                  │
│                                                                  │
│  Stage 2: Safety Review (Parallel)                               │
│    ├── User C ──► Approve/Reject    (All at same time)           │
│    └── User D ──► Approve/Reject                                 │
│                                                                  │
│  Stage 3: Final Approval                                         │
│    └── User E (Manager) ──► Approve/Reject                       │
└─────────────────────────────────────────────────────────────────┘
```

### Flow

1. User creates & saves MOC
2. Clicks "Send for Approval" button
3. Opens workflow builder modal
4. Designs workflow (stages, approvers, parallel/serial)
5. Creates `ProjectFile` + `ProjectFileWorkflow` records
6. `MOC.ProjectFileId` = New ProjectFile ID
7. Stage 1 users get notifications
8. Each approver Approves/Rejects
9. Workflow progresses through stages
10. Final approval → MOC can be implemented

### Related Files

- **Entity**: `src/GRC.Core/MOC/ManagementOfChange.cs` (Line 151: `ProjectFileId`)
- **DTO**: `src/GRC.Application.Shared/MOC/Dtos/SendMOCForApprovalInput.cs`
- **AppService**: `ManagementOfChangesAppService.cs` - `SendForApproval()`, `GetMOCWorkflowDefinition()`
- **View**: `_SendForApprovalModal.cshtml`
- **JavaScript**: `_SendForApprovalModal.js`

---

## Integration 3: Documents Vault (Azure Blob)

### Purpose
Store MOC-specific attachments (not DMS controlled documents).

### Storage Structure

```
Azure Blob Container: grc-files
│
└── /MOC/
    ├── MOC-001/
    │   ├── impact_assessment.pdf
    │   ├── risk_analysis.xlsx
    │   ├── vendor_quote.pdf
    │   └── photos/
    │       ├── before_change.jpg
    │       └── after_change.jpg
    │
    ├── MOC-002/
    │   ├── engineering_drawing.dwg
    │   └── safety_checklist.docx
    │
    └── MOC-003/
        └── ...
```

### Features

- **Dual View**: Grid view (thumbnails) and List view
- **File Types**: Supports PDF, Word, Excel, PowerPoint, images, archives
- **Actions**: View, Download, Delete
- **Upload**: Multi-file upload with drag & drop

### Flow

1. User opens MOC → Documents Vault tab
2. Clicks Upload / Drag & Drop files
3. Files uploaded to: `/MOC/{AutoCode}/filename`
4. `MOCFileDto` retrieved from blob storage
5. Displayed in grid/list view

### Related Files

- **DTO**: `src/GRC.Application.Shared/MOC/Dtos/MOCFileDto.cs`
- **AppService**: `ManagementOfChangesAppService.cs` - `GetMOCFiles()`, `UploadMOCDocument()`, `DeleteMOCDocument()`
- **Controller**: `ManagementOfChangesController.cs` - `GetMOCDocuments()`, `UploadMOCDocuments()`, `DeleteMOCDocument()`
- **View**: `_MOCFileExplorer.cshtml`
- **JavaScript**: `_CreateOrEditModal.js` - Document tab functions

---

## Integration 4: Task Management

### Purpose
Track implementation tasks for approved MOCs.

### Configuration

| Setting | Value |
|---------|-------|
| ModuleId | 13 (MOC) |
| MasterRecordId | MOC.Id |
| Entity | `Todolist` |

### Flow

1. MOC is approved
2. User assigns tasks from MOC Tasks tab
3. Tasks created with `ModuleId = 13` and `MasterRecordId = MOC.Id`
4. Tasks appear in MOC Tasks tab
5. MOC cannot be closed until all tasks are completed

### Closure Validation

```csharp
public async Task ValidateMOCCanBeClosed(int mocId)
{
    var openTasksCount = await GetOpenTasksCount(mocId);
    if (openTasksCount > 0)
    {
        throw new UserFriendlyException(L("CannotCloseMOCWithOpenTasks", openTasksCount));
    }
}
```

### Related Files

- **AppService**: `ManagementOfChangesAppService.cs` - `GetMOCTasks()`, `HasOpenTasks()`, `ValidateMOCCanBeClosed()`
- **View**: `_CreateOrEditModal.cshtml` - Tasks tab with DataTable

---

## MOC Lifecycle Flow

```
                                    START
                                      │
                                      ▼
┌─────────────────────────────────────────────────────────────────┐
│  1. CREATE MOC                                                   │
│     • Fill in change details                                     │
│     • Select Document from DMS (if changing a document)          │
│     • Add impact items, cost items                               │
│     • Upload supporting files to Documents Vault                 │
└─────────────────────────────────────────────────────────────────┘
                                      │
                                      ▼
┌─────────────────────────────────────────────────────────────────┐
│  2. SEND FOR APPROVAL                                            │
│     • Click "Send for Approval"                                  │
│     • Design workflow (stages, approvers)                        │
│     • Creates ProjectFile + Workflow records                     │
└─────────────────────────────────────────────────────────────────┘
                                      │
                                      ▼
┌─────────────────────────────────────────────────────────────────┐
│  3. APPROVAL PROCESS                                             │
│     • Approvers receive notifications                            │
│     • Review MOC details + linked DMS document                   │
│     • Review uploaded files in Documents Vault                   │
│     • Approve or Reject with comments                            │
└─────────────────────────────────────────────────────────────────┘
                                      │
                         ┌────────────┴────────────┐
                         ▼                         ▼
                   ┌──────────┐              ┌──────────┐
                   │ APPROVED │              │ REJECTED │
                   └────┬─────┘              └────┬─────┘
                        │                         │
                        ▼                         ▼
┌─────────────────────────────────┐    ┌─────────────────────────┐
│  4. IMPLEMENTATION              │    │  Return to initiator    │
│     • Assign tasks              │    │  for revision           │
│     • Update DMS document       │    └─────────────────────────┘
│     • Upload evidence files     │
│     • Track progress            │
└─────────────────────────────────┘
                        │
                        ▼
┌─────────────────────────────────────────────────────────────────┐
│  5. CLOSURE                                                      │
│     • All tasks must be completed                                │
│     • Verification completed                                     │
│     • MOC closed                                                 │
└─────────────────────────────────────────────────────────────────┘
                        │
                        ▼
                       END
```

---

## Key Entities

### ManagementOfChange

| Property | Type | Description |
|----------|------|-------------|
| Id | int | Primary key |
| AutoCode | string | Auto-generated MOC code (MOC-001) |
| Title | string | MOC title |
| Description | string | Detailed description |
| TypeOfChangeId | int? | FK to TypeOfChange |
| OrganizationUnitId | long? | FK to Department |
| DocumentManagementId | int? | FK to DMS document |
| ProjectFileId | int? | FK to approval workflow |
| ChangePriority | int? | 1=Low, 2=Medium, 3=High, 4=Critical |
| ChangeDuration | int? | 1=Permanent, 2=Temporary |
| IsApproved | int? | 0=Rejected, 1=Approved, null=Pending |
| ImpactItemsJson | string | JSON array of impact items |
| CostItemsJson | string | JSON array of cost items |
| TrainingItemsJson | string | JSON array of training items |

### MOCFileDto

| Property | Type | Description |
|----------|------|-------------|
| Id | int | Entity ID |
| FilePath | string | Blob path |
| FileExtension | string | File extension (.pdf, .docx) |
| URL | string | Full blob URL |
| FileName | string | Display name |
| FileSize | decimal | Size in bytes |
| ContentType | string | MIME type |
| ManagementOfChangeId | int? | FK to MOC |

---

## API Endpoints

### AppService Methods

| Method | Description |
|--------|-------------|
| `GetAll()` | Get paginated list of MOCs |
| `GetManagementOfChangeForView(id)` | Get MOC for viewing |
| `GetManagementOfChangeForEdit(id)` | Get MOC for editing |
| `CreateOrEdit(input)` | Create or update MOC |
| `Delete(id)` | Delete MOC |
| `SendForApproval(input)` | Send MOC for approval workflow |
| `GetMOCWorkflowDefinition(mocId)` | Get workflow definition |
| `GetMOCFiles(mocId)` | Get files from Azure Blob |
| `UploadMOCDocument(...)` | Upload file to Azure Blob |
| `DeleteMOCDocument(url)` | Delete file from Azure Blob |
| `GetMOCTasks(mocId)` | Get tasks linked to MOC |
| `ValidateMOCCanBeClosed(mocId)` | Check if MOC can be closed |

### Controller Actions

| Action | Route | Description |
|--------|-------|-------------|
| `Index` | `/App/ManagementOfChanges` | List page |
| `CreateOrEditModal` | `/App/ManagementOfChanges/CreateOrEditModal` | Create/Edit modal |
| `SendForApprovalModal` | `/App/ManagementOfChanges/SendForApprovalModal` | Approval workflow modal |
| `GetMOCDocuments` | `/App/ManagementOfChanges/GetMOCDocuments` | Get documents partial |
| `UploadMOCDocuments` | `/App/ManagementOfChanges/UploadMOCDocuments` | Upload files |
| `DeleteMOCDocument` | `/App/ManagementOfChanges/DeleteMOCDocument` | Delete file |
| `ViewFile` | `/App/ManagementOfChanges/ViewFile` | View document |

---

## Frontend Components

### Views

| File | Description |
|------|-------------|
| `Index.cshtml` | Main list page with DataTable |
| `_CreateOrEditModal.cshtml` | Full-screen create/edit modal |
| `_SendForApprovalModal.cshtml` | Workflow builder modal |
| `_MOCFileExplorer.cshtml` | Documents vault partial view |
| `ViewFile.cshtml` | Office document viewer |

### JavaScript

| File | Description |
|------|-------------|
| `Index.js` | DataTable, modal managers |
| `_CreateOrEditModal.js` | Form handling, charts, documents tab |
| `_SendForApprovalModal.js` | Workflow builder functionality |

### Tab Structure

| Tab | Visible On Create | Description |
|-----|-------------------|-------------|
| MOC Details | Yes | Basic information |
| Review & Approval | Hidden (CSS) | Shown after save |
| Implementation | No | Implementation details |
| MOC Tasks | No | Task management |
| Documents Vault | No | File attachments |

---

## Configuration

### TypeOfChange Static Data

Default types seeded for new tenants:

1. Process Change
2. Equipment Change
3. Organizational Change
4. Technology Change
5. Regulatory Change
6. Safety Change
7. Environmental Change
8. Other

### Module ID

- MOC Module ID: **13** (defined in `StatusName.cs`)

### Permissions

| Permission | Description |
|------------|-------------|
| `Pages_ManagementOfChanges` | View MOC list |
| `Pages_ManagementOfChanges_Create` | Create new MOC |
| `Pages_ManagementOfChanges_Edit` | Edit existing MOC |
| `Pages_ManagementOfChanges_Delete` | Delete MOC |

---

## Summary Table

| Integration | Entity/System | Purpose | Status |
|-------------|---------------|---------|--------|
| Document Reference | `DocumentManagement` | Link to DMS controlled documents | ✅ Integrated |
| Approval Workflow | `ProjectFile` + `ProjectFileWorkflow` | Multi-stage approval | ✅ Integrated |
| Documents Vault | Azure Blob Storage | MOC-specific attachments | ✅ Integrated |
| Task Management | `Todolist` (ModuleId=13) | Implementation tasks | ✅ Integrated |

---

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | Jan 2026 | Initial MOC module |
| 1.1 | Jan 2026 | Added Send for Approval workflow |
| 1.2 | Jan 2026 | Added Documents Vault with Azure Blob |
| 1.3 | Jan 2026 | Added Task Management integration |
| 1.4 | Jan 2026 | Added MOC closure validation |
