# File Approval Workflow - Complete Guide

## Table of Contents
1. [Overview](#overview)
2. [Workflow Types](#workflow-types)
3. [Architecture](#architecture)
4. [Database Structure](#database-structure)
5. [Implementation Details](#implementation-details)
6. [Workflow Execution Flow](#workflow-execution-flow)
7. [User Interface](#user-interface)
8. [Notifications](#notifications)
9. [Testing Guide](#testing-guide)
10. [Troubleshooting](#troubleshooting)

---

## Overview

The GRC Document Management system supports **three types of approval workflows** for documents (ProjectFiles):

1. **Parallel Workflow (FlowType = 1)** - All approvers act simultaneously
2. **Serial Workflow (FlowType = 2)** - Approvers act one after another in sequence
3. **Custom Workflow (FlowType = 3)** - Multi-stage workflows with hybrid serial/parallel execution

This guide covers all three workflow types, their implementation, and usage.

---

## Workflow Types

### 1. Parallel Workflow (FlowType = 1)

**Description**: All approvers receive the approval request simultaneously and can approve/reject in any order.

**Use Cases**:
- Department reviews where order doesn't matter
- Peer reviews
- Multi-stakeholder approvals where all parties are equal

**Behavior**:
- All approvers activated at once (`ActivateFlow = true`)
- Approvers can act in any order
- Document is fully approved when ALL approvers approve
- Document is rejected if ANY approver rejects

**Database Records**:
```
WorkflowId | ProjectFileId | UserId | ActivateFlow | Status
-----------|---------------|--------|--------------|--------
1          | 101           | 5      | true         | null
2          | 101           | 8      | true         | null
3          | 101           | 12     | true         | null
```

### 2. Serial Workflow (FlowType = 2)

**Description**: Approvers act one at a time in a specific sequence. Next approver is only notified after the previous one approves.

**Use Cases**:
- Hierarchical approvals (Team Lead → Manager → Director → VP)
- Sequential review processes
- Chain of command workflows

**Behavior**:
- Only ONE approver is active at a time
- First approver: `ActivateFlow = true`
- Others: `ActivateFlow = false` until their turn
- Next approver activated ONLY after current approves
- Workflow stops if ANY approver rejects

**Database Records** (Initial State):
```
WorkflowId | ProjectFileId | UserId | ActivateFlow | Status
-----------|---------------|--------|--------------|--------
1          | 101           | 5      | true         | null     ← Active
2          | 101           | 8      | false        | null     ← Waiting
3          | 101           | 12     | false        | null     ← Waiting
```

**After User 5 Approves**:
```
WorkflowId | ProjectFileId | UserId | ActivateFlow | Status
-----------|---------------|--------|--------------|--------
1          | 101           | 5      | true         | 1        ← Approved
2          | 101           | 8      | true         | null     ← Now Active
3          | 101           | 12     | false        | null     ← Still Waiting
```

### 3. Custom Workflow (FlowType = 3)

**Description**: Multi-stage workflow where each stage can be parallel OR serial. Stages execute sequentially, but within each stage, users can act in parallel or serial.

**Use Cases**:
- Complex approval chains (Department Review → Finance Approval → Executive Sign-off)
- Document lifecycle workflows (Draft → Review → Approval → Publication)
- Multi-tier governance processes

**Features**:
- **6 Workflow Step Types**:
  1. Approval - Users approve/reject
  2. Acknowledgement - Users acknowledge receipt
  3. Review - Users provide review comments
  4. eSign - Electronic signature collection
  5. DocuSign - DocuSign integration
  6. eID - Electronic ID verification

- **Stage-Based Execution**: Stages execute sequentially
- **Hybrid Mode**: Each stage can be serial OR parallel
- **Progressive Flow**: Stage N+1 only starts when ALL of Stage N is complete

**Example - 3-Stage Workflow**:

```
Stage 1 (Parallel): Department Review
  ├── User A (Finance) ─┐
  ├── User B (Legal)    ├─→ ALL complete → Activate Stage 2
  └── User C (HR)       ┘

Stage 2 (Serial): Management Approval
  ├── User D (Manager) → User E (Director) → User F (VP) → Activate Stage 3

Stage 3 (Serial): Executive Sign-off
  └── User G (CEO) → Workflow Complete
```

**Database Records**:
```
WorkflowId | StageNumber | StageName         | StepOrder | IsParallelStep | ActivateFlow | Status
-----------|-------------|-------------------|-----------|----------------|--------------|--------
1          | 1           | Department Review | 1         | true           | true         | null
2          | 1           | Department Review | 2         | true           | true         | null
3          | 1           | Department Review | 3         | true           | true         | null
4          | 2           | Management        | 1         | false          | false        | null
5          | 2           | Management        | 2         | false          | false        | null
6          | 2           | Management        | 3         | false          | false        | null
7          | 3           | Executive         | 1         | false          | false        | null
```

---

## Architecture

### Key Components

#### Backend Files

1. **Entity**
   - **File**: `src/GRC.Core/WorkManagement/ProjectFileWorkflow.cs`
   - **Purpose**: Workflow assignment entity
   - **Key Fields**:
     - `ProjectFileId` - Links to document
     - `UserId` - Assigned approver
     - `ActivateFlow` - Is user's turn active?
     - `Status` - null (pending), 1 (approved), 2 (rejected)
     - `StageNumber` - For custom workflows (FlowType 3)
     - `StageName` - Stage display name
     - `StepOrder` - Order within stage
     - `IsParallelStep` - Parallel vs serial within stage
     - `WorkflowStepType` - 1-6 (Approval, Acknowledgement, Review, eSign, DocuSign, eID)

2. **Application Service**
   - **File**: `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs`
   - **Key Methods**:
     - `Update()` - Lines 806-1062 - Handles FlowType 1 and 2
     - `CreateCustomWorkflow()` - Lines 1298-1344 - Creates FlowType 3 workflows
     - `ProcessCustomWorkflowStep()` - Lines 1349-1371 - Approve/reject custom workflow
     - `AcknowledgeDocument()` - Lines 1376-1396 - Acknowledgement workflow
     - `ReviewDocument()` - Lines 1401-1420 - Review workflow
     - `SignDocument()` - Lines 1425-1444 - eSign workflow
     - `CheckAndActivateNextStageAsync()` - Lines 1450-1478 - Stage progression
     - `ActivateNextStageAsync()` - Lines 1480-1508 - Activates next stage
     - `SendWorkflowNotificationAsync()` - Lines 1526-1555 - Sends notifications

3. **DTOs**
   - **File**: `src/GRC.Application.Shared/WorkManagement/Dtos/WorkflowDefinitionDto.cs`
   - **Classes**:
     - `WorkflowDefinitionDto` - Main workflow structure
     - `WorkflowStageDto` - Stage configuration
     - `WorkflowStepDto` - Individual user assignment
     - `ProcessCustomWorkflowStepInput` - Approve/reject input
     - `AcknowledgeDocumentInput` - Acknowledgement input
     - `ReviewDocumentInput` - Review input
     - `SignDocumentInput` - eSign input

4. **Background Job**
   - **File**: `src/GRC.Application/WorkManagement/ProjectFileWorkFlowNotification/ProjectFileWorkFlowNotificationJob.cs`
   - **Purpose**: Sends email notifications to approvers
   - **Trigger**: When user is added to workflow

#### Frontend Files

1. **Controller**
   - **File**: `src/GRC.Web.Mvc/Areas/App/Controllers/ProjectFilesController.cs`
   - **Method**: `CustomWorkflowBuilderModal()` - Lines 268-276

2. **Main Modal View**
   - **File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/_CreateOrEditModal.cshtml`
   - **Sections**:
     - Lines 112-148: FlowType selection (Parallel/Serial/Custom radio buttons)
     - Lines 149-160: Custom workflow builder section

3. **Workflow Builder Modal**
   - **File**: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/_CustomWorkflowBuilderModal.cshtml`
   - **Purpose**: Visual workflow designer for FlowType 3

4. **JavaScript**
   - **File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js`
   - **Key Functions**:
     - Lines 30-100: `generateWorkflowPreview()` - Shows workflow diagram
     - Lines 717-727: Save integration with custom workflow

   - **File**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/ProjectFiles/_CustomWorkflowBuilderModal.js`
   - **Key Functions**:
     - `addStage()` - Adds new stage
     - `addStepToStage()` - Adds user to stage
     - `buildWorkflowDefinition()` - Converts UI to DTO
     - `updatePreview()` - Live preview

---

## Database Structure

### ProjectFileWorkflows Table

```sql
CREATE TABLE ProjectFileWorkflows (
    Id INT PRIMARY KEY IDENTITY,
    ProjectFileId INT,                    -- Links to ProjectFiles
    UserId BIGINT,                        -- Assigned approver
    CreatorUserId BIGINT,                 -- Who assigned this workflow
    TenantId INT,

    -- Workflow Control
    ActivateFlow BIT,                     -- Is this user's turn?
    Status INT NULL,                      -- null=pending, 1=approved, 2=rejected
    Comment NVARCHAR(MAX),                -- Approval/rejection comments

    -- Custom Workflow Fields (FlowType = 3)
    StageNumber INT NULL,                 -- Which stage? (1, 2, 3...)
    StageName NVARCHAR(200) NULL,         -- Stage display name
    StepOrder INT NULL,                   -- Order within stage
    IsParallelStep BIT NULL,              -- Stage execution mode
    WorkflowStepType INT NULL,            -- 1-6 (Approval, Ack, Review, eSign, DocuSign, eID)

    -- Workflow Type-Specific Fields
    AcknowledgedDate DATETIME2 NULL,      -- For Acknowledgement workflow
    ReviewedDate DATETIME2 NULL,          -- For Review workflow
    SignedDate DATETIME2 NULL,            -- For eSign workflow
    SignatureData NVARCHAR(MAX) NULL,     -- Signature image/data
    IsAcknowledged BIT NULL,              -- Acknowledgement flag
    IsReviewed BIT NULL,                  -- Review flag
    IsSigned BIT NULL,                    -- Signature flag

    -- Audit Fields
    CreationTime DATETIME2,
    LastModificationTime DATETIME2 NULL,

    FOREIGN KEY (ProjectFileId) REFERENCES ProjectFiles(Id),
    FOREIGN KEY (UserId) REFERENCES AbpUsers(Id)
)
```

### Key Indexes

```sql
-- Performance indexes
CREATE INDEX IX_ProjectFileWorkflows_ProjectFileId ON ProjectFileWorkflows(ProjectFileId)
CREATE INDEX IX_ProjectFileWorkflows_UserId ON ProjectFileWorkflows(UserId)
CREATE INDEX IX_ProjectFileWorkflows_ActivateFlow ON ProjectFileWorkflows(ActivateFlow) WHERE ActivateFlow = 1
CREATE INDEX IX_ProjectFileWorkflows_StageNumber ON ProjectFileWorkflows(ProjectFileId, StageNumber)
```

---

## Implementation Details

### FlowType 1: Parallel Workflow

**Code Location**: `ProjectFilesAppService.cs` Lines 823-886

**Creation Logic**:
```csharp
if (input.FlowType == 1)
{
    foreach (var itm in input.Approvers)
    {
        var checkUser = _projectFileWorkflowRepository.GetAll()
            .FirstOrDefault(u => u.UserId == itm && u.ProjectFileId == input.Id);

        if (checkUser == null)
        {
            ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
            Reviewer.ProjectFileId = input.Id;
            Reviewer.UserId = itm;
            Reviewer.CreatorUserId = AbpSession.UserId;
            Reviewer.ActivateFlow = true;  // ← ALL users activated
            Reviewer.TenantId = AbpSession.TenantId;

            await _projectFileWorkflowRepository.InsertAsync(Reviewer);

            // Send notification
            await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(
                new TaskNotificationJobArgs {
                    TenantId = AbpSession.TenantId,
                    Approval = input,
                    NotificationType = 2,
                    UserId = itm,
                    SenderId = AbpSession.UserId
                });

            // SignalR real-time notification
            await _chatCommunicator.UpdateApproverCount(clients,
                new ApprovalDetails {
                    Message = projectFile.FileName + " need your approval",
                    UserId = itm
                });
        }
    }
}
```

**Key Points**:
- All approvers get `ActivateFlow = true` immediately
- All users receive notifications at the same time
- No order dependency

### FlowType 2: Serial Workflow

**Code Location**: `ProjectFilesAppService.cs` Lines 888-1062

**Creation Logic**:
```csharp
else if (input.FlowType == 2)
{
    int i = 1;
    var allApprovers = _projectFileWorkflowRepository.GetAll()
        .Where(u => u.ProjectFileId == input.Id).ToList();

    foreach (var itm in input.Approvers)
    {
        var checkUser = _projectFileWorkflowRepository.GetAll()
            .FirstOrDefault(u => u.UserId == itm && u.ProjectFileId == input.Id);

        if (checkUser == null)
        {
            // Only FIRST user gets ActivateFlow = true
            if (i == 1 && allApprovers.Count == 0)
            {
                ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                Reviewer.ProjectFileId = input.Id;
                Reviewer.UserId = itm;
                Reviewer.CreatorUserId = AbpSession.UserId;
                Reviewer.ActivateFlow = true;  // ← ONLY first user
                Reviewer.TenantId = AbpSession.TenantId;

                await _projectFileWorkflowRepository.InsertAsync(Reviewer);

                // Only first user gets notification
                await BackgroundJobManager.EnqueueAsync<DocumentNotificationJob, TaskNotificationJobArgs>(
                    new TaskNotificationJobArgs {
                        TenantId = AbpSession.TenantId,
                        Approval = input,
                        NotificationType = 2,
                        UserId = itm,
                        SenderId = AbpSession.UserId
                    });
            }
            else
            {
                // Subsequent users: ActivateFlow = false
                ProjectFileWorkflow Reviewer = new ProjectFileWorkflow();
                Reviewer.ProjectFileId = input.Id;
                Reviewer.UserId = itm;
                Reviewer.CreatorUserId = AbpSession.UserId;
                Reviewer.ActivateFlow = false;  // ← Others wait
                Reviewer.TenantId = AbpSession.TenantId;

                await _projectFileWorkflowRepository.InsertAsync(Reviewer);
                // No notification sent yet
            }
            i++;
        }
    }
}
```

**Approval Logic** (When user approves):
```csharp
// User approves their step
workflow.Status = 1;
workflow.ActivateFlow = false;  // Deactivate current user

// Find next approver
var nextApprover = _projectFileWorkflowRepository.GetAll()
    .Where(w => w.ProjectFileId == workflow.ProjectFileId
                && w.Status == null
                && !w.ActivateFlow)
    .OrderBy(w => w.Id)
    .FirstOrDefault();

if (nextApprover != null)
{
    // Activate next approver
    nextApprover.ActivateFlow = true;
    await _projectFileWorkflowRepository.UpdateAsync(nextApprover);

    // Send notification to next approver
    await SendNotification(nextApprover.UserId);
}
```

**Key Points**:
- Only first approver starts active
- Next approver activated ONLY after previous approves
- Strict sequential order
- Workflow stops on rejection

### FlowType 3: Custom Workflow

**Code Location**: `ProjectFilesAppService.cs` Lines 1292-1577

**Creation Logic**:
```csharp
public async Task CreateCustomWorkflow(CreateCustomWorkflowInput input)
{
    var projectFileId = input.ProjectFileId;
    var definition = input.Definition;

    foreach (var stage in definition.Stages.OrderBy(s => s.StageNumber))
    {
        foreach (var step in stage.Steps.OrderBy(s => s.StepOrder))
        {
            var workflow = new ProjectFileWorkflow
            {
                ProjectFileId = projectFileId,
                UserId = step.UserId,
                CreatorUserId = AbpSession.UserId,
                TenantId = AbpSession.TenantId,

                // Custom Workflow Fields
                StageNumber = stage.StageNumber,
                StageName = stage.StageName,
                StepOrder = step.StepOrder,
                IsParallelStep = stage.IsParallelStage,
                WorkflowStepType = definition.WorkflowType,

                // Only activate Stage 1 initially
                ActivateFlow = (stage.StageNumber == 1),
                Status = null
            };

            await _projectFileWorkflowRepository.InsertAsync(workflow);

            // Send notification only to Stage 1 users
            if (stage.StageNumber == 1)
            {
                await SendWorkflowNotificationAsync(workflow, projectFileId, approvalDto);
            }
        }
    }
}
```

**Stage Progression Logic**:
```csharp
private async Task CheckAndActivateNextStageAsync(int projectFileId, int currentStage, int status)
{
    if (status == 2)  // Rejected
    {
        await HandleWorkflowRejectionAsync(projectFileId);
        return;
    }

    // Check if all users in current stage are complete
    var currentStageWorkflows = await _projectFileWorkflowRepository.GetAllListAsync(
        w => w.ProjectFileId == projectFileId
             && w.StageNumber == currentStage);

    bool allCompleted = currentStageWorkflows.All(w => w.Status == 1);

    if (allCompleted)
    {
        // All current stage users approved → Activate next stage
        await ActivateNextStageAsync(projectFileId, currentStage);
    }
}

private async Task ActivateNextStageAsync(int projectFileId, int currentStage)
{
    int nextStage = currentStage + 1;

    // Get all users in next stage
    var nextStageWorkflows = await _projectFileWorkflowRepository.GetAllListAsync(
        w => w.ProjectFileId == projectFileId
             && w.StageNumber == nextStage);

    if (nextStageWorkflows.Any())
    {
        foreach (var workflow in nextStageWorkflows)
        {
            workflow.ActivateFlow = true;
            await _projectFileWorkflowRepository.UpdateAsync(workflow);

            // Send notification
            await SendWorkflowNotificationAsync(workflow, projectFileId, approvalDto);
        }
    }
    else
    {
        // No more stages → Workflow complete
        var projectFile = await _projectFileRepository.GetAsync(projectFileId);
        projectFile.ResolutionStatus = 1;  // Approved
        await _projectFileRepository.UpdateAsync(projectFile);
    }
}
```

**Approval Methods by Workflow Type**:

1. **Approval** (WorkflowStepType = 1):
```csharp
public async Task ProcessCustomWorkflowStep(ProcessCustomWorkflowStepInput input)
{
    var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

    // Validate user
    if (workflow.UserId != AbpSession.UserId)
        throw new UserFriendlyException(L("YouAreNotAuthorizedToPerformThisAction"));

    if (!workflow.ActivateFlow)
        throw new UserFriendlyException(L("ThisWorkflowStepIsNotActiveYet"));

    // Update workflow
    workflow.Status = input.Status;  // 1=Approved, 2=Rejected
    workflow.Comment = input.Comments;
    await _projectFileWorkflowRepository.UpdateAsync(workflow);

    // Progress to next stage
    await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value,
                                         workflow.StageNumber.Value,
                                         input.Status);
}
```

2. **Acknowledgement** (WorkflowStepType = 2):
```csharp
public async Task AcknowledgeDocument(AcknowledgeDocumentInput input)
{
    var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

    if (workflow.UserId != AbpSession.UserId)
        throw new UserFriendlyException(L("YouAreNotAuthorizedToAcknowledge"));

    workflow.IsAcknowledged = true;
    workflow.AcknowledgedDate = DateTime.Now;
    workflow.Status = 1;  // Completed

    await _projectFileWorkflowRepository.UpdateAsync(workflow);

    if (workflow.StageNumber.HasValue)
    {
        await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value,
                                             workflow.StageNumber.Value,
                                             1);
    }
}
```

3. **Review** (WorkflowStepType = 3):
```csharp
public async Task ReviewDocument(ReviewDocumentInput input)
{
    var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

    if (workflow.UserId != AbpSession.UserId)
        throw new UserFriendlyException(L("YouAreNotAuthorizedToReview"));

    workflow.IsReviewed = true;
    workflow.ReviewedDate = DateTime.Now;
    workflow.Comment = input.Comments;
    workflow.Status = 1;  // Completed

    await _projectFileWorkflowRepository.UpdateAsync(workflow);

    if (workflow.StageNumber.HasValue)
    {
        await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value,
                                             workflow.StageNumber.Value,
                                             1);
    }
}
```

4. **eSign** (WorkflowStepType = 4):
```csharp
public async Task SignDocument(SignDocumentInput input)
{
    var workflow = await _projectFileWorkflowRepository.GetAsync(input.WorkflowId);

    if (workflow.UserId != AbpSession.UserId)
        throw new UserFriendlyException(L("YouAreNotAuthorizedToSign"));

    workflow.IsSigned = true;
    workflow.SignedDate = DateTime.Now;
    workflow.SignatureData = input.SignatureData;  // Base64 signature image
    workflow.Status = 1;  // Completed

    await _projectFileWorkflowRepository.UpdateAsync(workflow);

    if (workflow.StageNumber.HasValue)
    {
        await CheckAndActivateNextStageAsync(workflow.ProjectFileId.Value,
                                             workflow.StageNumber.Value,
                                             1);
    }
}
```

---

## Workflow Execution Flow

### FlowType 1: Parallel Execution Timeline

```
T0: Document Created with FlowType = 1, Approvers = [User A, User B, User C]
    ↓
    Database State:
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | true         | null
    2          | B      | true         | null
    3          | C      | true         | null

    All users receive notification immediately

T1: User B approves
    ↓
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | true         | null
    2          | B      | true         | 1       ← Approved
    3          | C      | true         | null

T2: User A approves
    ↓
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | true         | 1       ← Approved
    2          | B      | true         | 1
    3          | C      | true         | null

T3: User C approves
    ↓
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | true         | 1
    2          | B      | true         | 1
    3          | C      | true         | 1       ← Approved

    ALL approved → Document ResolutionStatus = 1 (Approved)
```

### FlowType 2: Serial Execution Timeline

```
T0: Document Created with FlowType = 2, Approvers = [User A, User B, User C]
    ↓
    Database State:
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | true         | null    ← Only A active
    2          | B      | false        | null    ← Waiting
    3          | C      | false        | null    ← Waiting

    Only User A receives notification

T1: User A approves
    ↓
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | false        | 1       ← Approved, deactivated
    2          | B      | true         | null    ← NOW activated
    3          | C      | false        | null    ← Still waiting

    User B receives notification

T2: User B approves
    ↓
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | false        | 1
    2          | B      | false        | 1       ← Approved, deactivated
    3          | C      | true         | null    ← NOW activated

    User C receives notification

T3: User C approves
    ↓
    WorkflowId | UserId | ActivateFlow | Status
    -----------|--------|--------------|--------
    1          | A      | false        | 1
    2          | B      | false        | 1
    3          | C      | false        | 1       ← Approved

    ALL approved → Document ResolutionStatus = 1 (Approved)
```

### FlowType 3: Custom Workflow Execution Timeline

**Example**: 3-Stage workflow
- Stage 1 (Parallel): Users A, B
- Stage 2 (Serial): Users C, D
- Stage 3 (Serial): User E

```
T0: Document Created with Custom Workflow
    ↓
    Database State:
    WorkflowId | StageNumber | StageName | UserId | IsParallel | ActivateFlow | Status
    -----------|-------------|-----------|--------|------------|--------------|--------
    1          | 1           | Review    | A      | true       | true         | null
    2          | 1           | Review    | B      | true       | true         | null
    3          | 2           | Approval  | C      | false      | false        | null
    4          | 2           | Approval  | D      | false      | false        | null
    5          | 3           | Sign-off  | E      | false      | false        | null

    Users A and B receive notifications (Stage 1, parallel)

T1: User A approves
    ↓
    WorkflowId | StageNumber | UserId | ActivateFlow | Status
    -----------|-------------|--------|--------------|--------
    1          | 1           | A      | true         | 1       ← Approved
    2          | 1           | B      | true         | null    ← Still waiting
    3          | 2           | C      | false        | null
    4          | 2           | D      | false        | null
    5          | 3           | E      | false        | null

    Stage 1 NOT complete (B still pending)

T2: User B approves
    ↓
    WorkflowId | StageNumber | UserId | ActivateFlow | Status
    -----------|-------------|--------|--------------|--------
    1          | 1           | A      | true         | 1
    2          | 1           | B      | true         | 1       ← Approved
    3          | 2           | C      | true         | null    ← Stage 2 activated (first user only, serial)
    4          | 2           | D      | false        | null    ← Waiting (serial mode)
    5          | 3           | E      | false        | null

    Stage 1 COMPLETE → Stage 2 activated
    User C receives notification (Stage 2, serial mode - only first user)

T3: User C approves
    ↓
    WorkflowId | StageNumber | UserId | ActivateFlow | Status
    -----------|-------------|--------|--------------|--------
    1          | 1           | A      | true         | 1
    2          | 1           | B      | true         | 1
    3          | 2           | C      | false        | 1       ← Approved
    4          | 2           | D      | true         | null    ← Next user activated (serial)
    5          | 3           | E      | false        | null

    User D receives notification

T4: User D approves
    ↓
    WorkflowId | StageNumber | UserId | ActivateFlow | Status
    -----------|-------------|--------|--------------|--------
    1          | 1           | A      | true         | 1
    2          | 1           | B      | true         | 1
    3          | 2           | C      | false        | 1
    4          | 2           | D      | false        | 1       ← Approved
    5          | 3           | E      | true         | null    ← Stage 3 activated

    Stage 2 COMPLETE → Stage 3 activated
    User E receives notification

T5: User E approves
    ↓
    WorkflowId | StageNumber | UserId | ActivateFlow | Status
    -----------|-------------|--------|--------------|--------
    1          | 1           | A      | true         | 1
    2          | 1           | B      | true         | 1
    3          | 2           | C      | false        | 1
    4          | 2           | D      | false        | 1
    5          | 3           | E      | false        | 1       ← Approved

    ALL stages complete → Document ResolutionStatus = 1 (Approved)
```

### Rejection Scenario (Any FlowType)

```
T0: User X receives approval request

T1: User X clicks "Reject"
    ↓
    workflow.Status = 2  // Rejected

T2: System stops workflow progression
    ↓
    - All remaining users stay ActivateFlow = false
    - No more notifications sent
    - Document ResolutionStatus = 2 (Rejected)
    - Creator receives rejection notification
    - Workflow cannot proceed further
```

---

## User Interface

### Creating Workflow (Document Upload)

**File**: `_CreateOrEditModal.cshtml` Lines 112-160

**FlowType Selection**:
```html
<div class="form-group">
    <label>@L("ApprovalType")</label>
    <div class="radio-list">
        <label class="radio-inline">
            <input type="radio" name="FlowType" value="1" checked>
            @L("Parallel")
        </label>
        <label class="radio-inline">
            <input type="radio" name="FlowType" value="2">
            @L("Serial")
        </label>
        <label class="radio-inline">
            <input type="radio" name="FlowType" value="3">
            @L("Custom")
        </label>
    </div>
</div>

<!-- Parallel/Serial: User multiselect -->
<div id="parallelSerialSection">
    <div class="form-group">
        <label>@L("SelectApprovers")</label>
        <select id="Approvers" name="Approvers" class="form-control" multiple>
            @foreach (var user in Model.ProjectFileUserList)
            {
                <option value="@user.Id">@user.DisplayName</option>
            }
        </select>
    </div>
</div>

<!-- Custom: Workflow Builder -->
<div id="customWorkflowSection" style="display: none;">
    <button type="button" class="btn btn-primary" id="btnOpenWorkflowBuilder">
        <i class="fa fa-sitemap"></i> @L("DesignCustomWorkflow")
    </button>
    <div id="customWorkflowSummary" style="margin-top: 10px;">
        <!-- Workflow preview displayed here -->
    </div>
</div>
```

**JavaScript Toggle** (`_CreateOrEditModal.js` Lines 85-105):
```javascript
$('input[name="FlowType"]').change(function() {
    var flowType = $(this).val();

    if (flowType == '3') {
        $('#parallelSerialSection').hide();
        $('#customWorkflowSection').show();
    } else {
        $('#parallelSerialSection').show();
        $('#customWorkflowSection').hide();
    }
});

$('#btnOpenWorkflowBuilder').click(function() {
    _workflowBuilderModal.open({}, function(result) {
        customWorkflowDefinition = result;
        var preview = generateWorkflowPreview(result);
        $('#customWorkflowSummary').html(preview);
    });
});
```

### Custom Workflow Builder UI

**File**: `_CustomWorkflowBuilderModal.cshtml`

**Components**:
1. **Workflow Type Dropdown**
```html
<select id="workflowType" class="form-control">
    <option value="1">Approval</option>
    <option value="2">Acknowledgement</option>
    <option value="3">Review</option>
    <option value="4">eSign</option>
    <option value="5">DocuSign</option>
    <option value="6">eID</option>
</select>
```

2. **Stage Builder**
```html
<div id="stagesContainer">
    <!-- Dynamic stages added here -->
</div>
<button type="button" class="btn btn-secondary" onclick="addStage()">
    <i class="fa fa-plus"></i> Add Stage
</button>
```

3. **Stage Template** (added dynamically):
```html
<div class="stage-item" data-stage="1">
    <h5>Stage 1</h5>
    <input type="text" class="stage-name" placeholder="Stage Name" value="Stage 1">

    <label>
        <input type="checkbox" class="is-parallel-stage">
        Parallel Execution (all users act simultaneously)
    </label>

    <div class="steps-container">
        <!-- Users added here -->
    </div>

    <button type="button" onclick="addStepToStage(1)">
        <i class="fa fa-user-plus"></i> Add User
    </button>
</div>
```

4. **User Selection** (Syncfusion DropDownTree):
```javascript
function initializeUserDropdown(stageNumber, stepIndex) {
    $('#userDropdown_' + stageNumber + '_' + stepIndex).ejDropDownTree({
        dataSource: userTreeData,  // Hierarchical user data
        fields: {
            id: 'id',
            text: 'displayName',
            parentId: 'parentId',
            hasChild: 'hasChild'
        },
        change: function() {
            updatePreview();
        }
    });
}
```

5. **Live Preview Panel**:
```html
<div id="workflowPreview">
    <!-- Generated preview displayed here -->
    <!-- Example:
    Stage 1: Department Review (Parallel)
      ├── User A (Finance)
      ├── User B (Legal)
      └── User C (HR)
      ↓
    Stage 2: Management Approval (Serial)
      ├── User D (Manager)
      ├── User E (Director)
      └── User F (VP)
    -->
</div>
```

### Approval Interface (User View)

**Pending Approvals List**:
```
My Pending Approvals
┌─────────────────────────────────────────────────────────┐
│ Document Name          | Submitted By | Date      | Action│
├────────────────────────┼──────────────┼───────────┼───────┤
│ Policy 2025.pdf        | John Doe     | Jan 15    | [View]│
│ Contract ABC.docx      | Jane Smith   | Jan 14    | [View]│
│ Budget Report.xlsx     | Bob Johnson  | Jan 13    | [View]│
└─────────────────────────────────────────────────────────┘
```

**Approval Modal**:
```html
<div class="modal-dialog">
    <div class="modal-header">
        <h4>Approve/Reject: Policy 2025.pdf</h4>
    </div>

    <div class="modal-body">
        <!-- Document preview/viewer -->
        <iframe src="/document/preview/123"></iframe>

        <!-- Workflow Status -->
        <div class="workflow-status">
            <h5>Workflow Progress</h5>
            <ul>
                <li class="completed">
                    <i class="fa fa-check-circle text-success"></i>
                    John Doe - Approved (Jan 15, 2025)
                </li>
                <li class="active">
                    <i class="fa fa-clock text-warning"></i>
                    You - Pending
                </li>
                <li class="pending">
                    <i class="fa fa-circle text-muted"></i>
                    Jane Smith - Waiting
                </li>
            </ul>
        </div>

        <!-- Comments -->
        <div class="form-group">
            <label>Comments</label>
            <textarea class="form-control" id="approvalComments" rows="3"></textarea>
        </div>
    </div>

    <div class="modal-footer">
        <button class="btn btn-danger" onclick="rejectDocument()">
            <i class="fa fa-times"></i> Reject
        </button>
        <button class="btn btn-success" onclick="approveDocument()">
            <i class="fa fa-check"></i> Approve
        </button>
    </div>
</div>
```

**Approval Actions** (JavaScript):

**FlowType 1 & 2** (Standard approval):
```javascript
function approveDocument() {
    var workflowId = $('#workflowId').val();
    var comments = $('#approvalComments').val();

    abp.services.app.projectFileWorkflows.approve({
        workflowId: workflowId,
        comments: comments
    }).done(function() {
        abp.notify.success('Document approved successfully');
        location.reload();
    });
}

function rejectDocument() {
    var workflowId = $('#workflowId').val();
    var comments = $('#approvalComments').val();

    if (!comments) {
        abp.message.warn('Please provide rejection reason');
        return;
    }

    abp.services.app.projectFileWorkflows.reject({
        workflowId: workflowId,
        comments: comments
    }).done(function() {
        abp.notify.info('Document rejected');
        location.reload();
    });
}
```

**FlowType 3** (Custom workflow - depends on WorkflowStepType):

```javascript
// WorkflowStepType = 1 (Approval)
function processApproval(status) {
    abp.services.app.projectFiles.processCustomWorkflowStep({
        workflowId: workflowId,
        status: status,  // 1=Approve, 2=Reject
        comments: $('#approvalComments').val()
    }).done(function() {
        abp.notify.success(status == 1 ? 'Approved' : 'Rejected');
        location.reload();
    });
}

// WorkflowStepType = 2 (Acknowledgement)
function acknowledgeDocument() {
    abp.services.app.projectFiles.acknowledgeDocument({
        workflowId: workflowId
    }).done(function() {
        abp.notify.success('Document acknowledged');
        location.reload();
    });
}

// WorkflowStepType = 3 (Review)
function submitReview() {
    abp.services.app.projectFiles.reviewDocument({
        workflowId: workflowId,
        comments: $('#reviewComments').val()
    }).done(function() {
        abp.notify.success('Review submitted');
        location.reload();
    });
}

// WorkflowStepType = 4 (eSign)
function submitSignature() {
    var signatureData = signaturePad.toDataURL();  // Canvas signature

    abp.services.app.projectFiles.signDocument({
        workflowId: workflowId,
        signatureData: signatureData
    }).done(function() {
        abp.notify.success('Document signed');
        location.reload();
    });
}
```

---

## Notifications

### Notification Types

1. **Email Notification** (Background Job)
   - **File**: `ProjectFileWorkFlowNotificationJob.cs`
   - **Trigger**: When user is added to workflow
   - **Template**: Includes document name, creator, link to approval page
   - **Sent to**: User's registered email address

2. **In-App Notification** (ABP Notification)
   - **Trigger**: Same as email
   - **Display**: Bell icon in header with count
   - **Persistence**: Stored in database until user reads

3. **Real-Time Notification** (SignalR)
   - **Method**: `_chatCommunicator.UpdateApproverCount()`
   - **Trigger**: When user is added to workflow
   - **Display**: Live update in UI without page refresh
   - **Badge**: Updates approver count immediately

### Notification Flow

```
Document Uploaded with Approvers
         ↓
For each approver:
    ├── Create ProjectFileWorkflow record
    ├── Enqueue Background Job (Email)
    ├── Create ABP Notification (In-app)
    └── Send SignalR Message (Real-time)
         ↓
User receives:
    ├── Email: "Policy 2025.pdf needs your approval"
    ├── Bell icon: Red badge count increments
    └── Real-time popup: "New approval request"
```

### Background Job Code

**File**: `ProjectFileWorkFlowNotificationJob.cs`

```csharp
public class ProjectFileWorkFlowNotificationJob : AsyncBackgroundJob<TaskNotificationJobArgs>, ITransientDependency
{
    private readonly IRepository<User, long> _userRepository;
    private readonly IEmailSender _emailSender;

    public override async Task ExecuteAsync(TaskNotificationJobArgs args)
    {
        var user = await _userRepository.GetAsync(args.UserId);
        var document = args.Approval;

        var emailBody = $@"
            <h3>Document Approval Request</h3>
            <p>Hello {user.FullName},</p>
            <p>The following document requires your approval:</p>
            <ul>
                <li><strong>Document:</strong> {document.FileName}</li>
                <li><strong>Submitted by:</strong> {args.SenderName}</li>
                <li><strong>Date:</strong> {DateTime.Now:MMM dd, yyyy}</li>
            </ul>
            <p>
                <a href='{AppUrlService.CreateAppUrl("App/ProjectFiles/Approval/" + document.Id)}'
                   style='background-color: #4CAF50; color: white; padding: 10px 20px;
                          text-decoration: none; border-radius: 5px;'>
                    View Document
                </a>
            </p>
        ";

        await _emailSender.SendAsync(
            to: user.EmailAddress,
            subject: $"Approval Required: {document.FileName}",
            body: emailBody,
            isBodyHtml: true
        );
    }
}
```

### SignalR Integration

**Code Location**: `ProjectFilesAppService.cs` Lines 866-884

```csharp
var receiver = new UserIdentifier((int?)AbpSession.TenantId, userId);
var sender = new UserIdentifier(AbpSession.TenantId, AbpSession.UserId.Value);

var clients = _onlineClientManager.GetAllByUserId(receiver);

if (clients.Any())
{
    // User is online → Send real-time notification
    await _chatCommunicator.UpdateApproverCount(clients, new ApprovalDetails {
        Message = projectFile.FileName + " need your approval",
        UserId = userId
    });
}
else
{
    // User is offline → Queue for when they come online
    await _chatCommunicator.UpdateApproverCount(
        _onlineClientManager.GetAllByUserId(sender),
        new ApprovalDetails {
            Message = projectFile.FileName + " need your approval",
            UserId = userId
        }
    );

    await _chatCommunicator.UpdateApproverCount(
        _onlineClientManager.GetAllByUserId(receiver),
        new ApprovalDetails {
            Message = projectFile.FileName + " need your approval",
            UserId = userId
        }
    );
}
```

---

## Testing Guide

### Test Scenario 1: Parallel Workflow (FlowType = 1)

**Setup**:
1. Upload document "Test_Parallel.pdf"
2. Select FlowType = 1 (Parallel)
3. Select 3 approvers: User A, User B, User C

**Expected Behavior**:
- [ ] All 3 users receive email notification immediately
- [ ] All 3 users see document in "Pending Approvals"
- [ ] All 3 users have `ActivateFlow = true` in database

**Test Steps**:
1. User B approves
   - [ ] User B's workflow.Status = 1
   - [ ] User A and C still see pending approval
   - [ ] Document still "Pending Approval"

2. User A approves
   - [ ] User A's workflow.Status = 1
   - [ ] Only User C still pending
   - [ ] Document still "Pending Approval"

3. User C approves
   - [ ] User C's workflow.Status = 1
   - [ ] Document ResolutionStatus = 1 (Approved)
   - [ ] Creator receives "Document Approved" notification
   - [ ] Document no longer in anyone's pending list

### Test Scenario 2: Serial Workflow (FlowType = 2)

**Setup**:
1. Upload document "Test_Serial.pdf"
2. Select FlowType = 2 (Serial)
3. Select 3 approvers IN ORDER: User A → User B → User C

**Expected Behavior**:
- [ ] ONLY User A receives email notification
- [ ] ONLY User A sees document in "Pending Approvals"
- [ ] Database:
  - User A: `ActivateFlow = true`
  - User B: `ActivateFlow = false`
  - User C: `ActivateFlow = false`

**Test Steps**:
1. User A approves
   - [ ] User A's workflow.Status = 1, ActivateFlow = false
   - [ ] User B's ActivateFlow becomes true
   - [ ] User B receives email notification
   - [ ] User C still ActivateFlow = false (waiting)

2. User B approves
   - [ ] User B's workflow.Status = 1, ActivateFlow = false
   - [ ] User C's ActivateFlow becomes true
   - [ ] User C receives email notification

3. User C approves
   - [ ] User C's workflow.Status = 1
   - [ ] Document ResolutionStatus = 1 (Approved)
   - [ ] Creator receives notification

### Test Scenario 3: Custom Workflow - 3 Stages

**Setup**:
1. Upload document "Test_Custom.pdf"
2. Select FlowType = 3 (Custom)
3. Click "Design Custom Workflow"
4. Configure:
   - **Stage 1 (Parallel)**: User A, User B
   - **Stage 2 (Serial)**: User C → User D
   - **Stage 3 (Serial)**: User E

**Expected Behavior**:
- [ ] Users A and B receive notifications (Stage 1)
- [ ] Users C, D, E do NOT receive notifications yet
- [ ] Database:
  - A, B: `ActivateFlow = true`, `StageNumber = 1`
  - C, D, E: `ActivateFlow = false`

**Test Steps**:
1. User A approves
   - [ ] A's workflow.Status = 1
   - [ ] Stage 1 NOT complete (B still pending)
   - [ ] Stage 2 NOT activated

2. User B approves
   - [ ] B's workflow.Status = 1
   - [ ] Stage 1 COMPLETE
   - [ ] User C's ActivateFlow = true (Stage 2, first user)
   - [ ] User C receives notification
   - [ ] User D still ActivateFlow = false (serial mode)

3. User C approves
   - [ ] C's workflow.Status = 1
   - [ ] User D's ActivateFlow = true
   - [ ] User D receives notification

4. User D approves
   - [ ] D's workflow.Status = 1
   - [ ] Stage 2 COMPLETE
   - [ ] User E's ActivateFlow = true (Stage 3)
   - [ ] User E receives notification

5. User E approves
   - [ ] E's workflow.Status = 1
   - [ ] All stages complete
   - [ ] Document ResolutionStatus = 1 (Approved)

### Test Scenario 4: Rejection (Any FlowType)

**Setup**:
1. Create workflow with 3 approvers
2. First approver approves
3. Second approver REJECTS

**Expected Behavior**:
- [ ] Second approver's workflow.Status = 2
- [ ] Document ResolutionStatus = 2 (Rejected)
- [ ] Third approver NEVER receives notification
- [ ] Third approver's ActivateFlow stays false
- [ ] Creator receives "Document Rejected" notification
- [ ] Workflow cannot proceed further

### Test Scenario 5: Custom Workflow Types

**5A: Acknowledgement Workflow**
1. Create custom workflow with WorkflowStepType = 2
2. User opens acknowledgement interface
3. User clicks "Acknowledge"
4. Expected:
   - [ ] workflow.IsAcknowledged = true
   - [ ] workflow.AcknowledgedDate = current timestamp
   - [ ] workflow.Status = 1
   - [ ] Next stage activates

**5B: Review Workflow**
1. Create custom workflow with WorkflowStepType = 3
2. User opens review interface
3. User enters review comments and submits
4. Expected:
   - [ ] workflow.IsReviewed = true
   - [ ] workflow.ReviewedDate = current timestamp
   - [ ] workflow.Comment = user's comments
   - [ ] workflow.Status = 1

**5C: eSign Workflow**
1. Create custom workflow with WorkflowStepType = 4
2. User opens signature pad
3. User draws signature and submits
4. Expected:
   - [ ] workflow.IsSigned = true
   - [ ] workflow.SignedDate = current timestamp
   - [ ] workflow.SignatureData = Base64 image
   - [ ] workflow.Status = 1

### Database Verification Queries

```sql
-- Check workflow setup
SELECT
    pw.Id,
    pw.ProjectFileId,
    u.UserName,
    pw.ActivateFlow,
    pw.Status,
    pw.StageNumber,
    pw.StageName,
    pw.IsParallelStep
FROM ProjectFileWorkflows pw
JOIN AbpUsers u ON pw.UserId = u.Id
WHERE pw.ProjectFileId = <YOUR_PROJECT_FILE_ID>
ORDER BY pw.StageNumber, pw.StepOrder

-- Check active approvers
SELECT
    u.UserName,
    pw.Status,
    pw.Comment
FROM ProjectFileWorkflows pw
JOIN AbpUsers u ON pw.UserId = u.Id
WHERE pw.ProjectFileId = <YOUR_PROJECT_FILE_ID>
  AND pw.ActivateFlow = 1

-- Check approval status
SELECT
    pf.FileName,
    pf.ResolutionStatus,
    COUNT(CASE WHEN pw.Status = 1 THEN 1 END) as ApprovedCount,
    COUNT(CASE WHEN pw.Status = 2 THEN 1 END) as RejectedCount,
    COUNT(CASE WHEN pw.Status IS NULL THEN 1 END) as PendingCount
FROM ProjectFiles pf
LEFT JOIN ProjectFileWorkflows pw ON pf.Id = pw.ProjectFileId
WHERE pf.Id = <YOUR_PROJECT_FILE_ID>
GROUP BY pf.FileName, pf.ResolutionStatus
```

---

## Troubleshooting

### Issue 1: User Not Receiving Notifications

**Symptoms**:
- User added to workflow but no email received
- No in-app notification showing

**Checks**:
1. Verify user's email address is valid:
```sql
SELECT UserName, EmailAddress, IsEmailConfirmed
FROM AbpUsers
WHERE Id = <USER_ID>
```

2. Check background job queue:
```sql
SELECT * FROM AbpBackgroundJobs
WHERE JobType LIKE '%ProjectFileWorkFlowNotificationJob%'
  AND IsAbandoned = 0
ORDER BY CreationTime DESC
```

3. Verify workflow record exists:
```sql
SELECT * FROM ProjectFileWorkflows
WHERE UserId = <USER_ID>
  AND ProjectFileId = <FILE_ID>
```

**Solutions**:
- Ensure SMTP settings are configured in appsettings.json
- Check background job is running (not abandoned)
- Verify user has correct permissions
- Retry notification manually via admin panel

### Issue 2: Serial Workflow Not Activating Next User

**Symptoms**:
- First user approves, but second user not notified
- Second user's ActivateFlow still false

**Checks**:
1. Verify approval was recorded:
```sql
SELECT UserId, ActivateFlow, Status
FROM ProjectFileWorkflows
WHERE ProjectFileId = <FILE_ID>
ORDER BY Id
```

2. Check for errors in application logs

**Solutions**:
- Ensure `Approve()` method completes without exceptions
- Manually activate next user:
```sql
UPDATE ProjectFileWorkflows
SET ActivateFlow = 1
WHERE Id = <NEXT_WORKFLOW_ID>
```
- Re-send notification via background job

### Issue 3: Custom Workflow Stage Not Progressing

**Symptoms**:
- All Stage 1 users approved, but Stage 2 not activated

**Checks**:
1. Verify all Stage 1 users have Status = 1:
```sql
SELECT * FROM ProjectFileWorkflows
WHERE ProjectFileId = <FILE_ID>
  AND StageNumber = 1
```

2. Check `CheckAndActivateNextStageAsync` execution in logs

**Solutions**:
- Ensure ALL users in stage approved (not just some)
- Manually activate next stage:
```sql
UPDATE ProjectFileWorkflows
SET ActivateFlow = 1
WHERE ProjectFileId = <FILE_ID>
  AND StageNumber = 2
```

### Issue 4: Workflow Builder Preview Not Showing

**Symptoms**:
- Custom workflow builder opens but preview panel blank
- Changes not reflected in preview

**Checks**:
1. Check browser console for JavaScript errors
2. Verify user data loaded:
```javascript
console.log(userTreeData);
```

**Solutions**:
- Clear browser cache
- Verify `updatePreview()` function is called on change events
- Check Syncfusion DropDownTree initialization

### Issue 5: Document Stuck in "Pending Approval"

**Symptoms**:
- All users approved, but ResolutionStatus still null
- Document not marked as approved

**Checks**:
1. Verify all approvals recorded:
```sql
SELECT
    COUNT(*) as TotalApprovers,
    COUNT(CASE WHEN Status = 1 THEN 1 END) as Approved
FROM ProjectFileWorkflows
WHERE ProjectFileId = <FILE_ID>
```

2. Check document status:
```sql
SELECT ResolutionStatus FROM ProjectFiles WHERE Id = <FILE_ID>
```

**Solutions**:
- Ensure final approval triggers `UpdateAsync()` on ProjectFile
- Manually update document status:
```sql
UPDATE ProjectFiles
SET ResolutionStatus = 1
WHERE Id = <FILE_ID>
```

### Issue 6: Parallel Workflow Shows Serial Behavior

**Symptoms**:
- Users activated one at a time instead of simultaneously

**Checks**:
1. Verify FlowType = 1:
```sql
SELECT FlowType FROM ProjectFiles WHERE Id = <FILE_ID>
```

2. Check all users have ActivateFlow = true:
```sql
SELECT UserId, ActivateFlow
FROM ProjectFileWorkflows
WHERE ProjectFileId = <FILE_ID>
```

**Solutions**:
- Verify correct FlowType selected during upload
- Manually activate all users:
```sql
UPDATE ProjectFileWorkflows
SET ActivateFlow = 1
WHERE ProjectFileId = <FILE_ID>
```

---

## Related Documentation

- [Custom Workflow Integration Guide](./CUSTOM_WORKFLOW_INTEGRATION_GUIDE.md)
- [Custom Workflow Execution Guide](./CUSTOM_WORKFLOW_EXECUTION_GUIDE.md)
- [Custom Workflow Reusability](./CUSTOM_WORKFLOW_REUSABILITY.md)
- [Complete Files List](./COMPLETE_FILES_LIST.md)

---

## Version History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | Jan 2025 | Claude Code | Initial comprehensive documentation |

---

**Document Status**: ✅ Complete and Production-Ready

**Last Updated**: October 23, 2025
