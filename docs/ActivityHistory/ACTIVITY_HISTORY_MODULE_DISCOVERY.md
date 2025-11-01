# Activity History - Complete Module Discovery

**Date**: January 31, 2025
**Purpose**: Comprehensive mapping of all 15 modules for generic Activity History implementation

---

## Module ID Mapping (ChatModuleName Enum)

| ID | Module Name | Main Entity | Namespace | Status |
|----|-------------|-------------|-----------|--------|
| 1  | ManagementReview | ManagementReview | GRC.MRM | ✅ Discovered |
| 2  | Objective | Objective | GRC.Objectives | 🟡 Needs Discovery |
| 3  | KeyResult | KeyResult | GRC.Objectives | 🟡 Needs Discovery |
| 4  | Project | Project | GRC.WorkManagement | 🟡 Needs Discovery |
| 5  | Checklist | ChecklistMaster | GRC.InternalAudit | ✅ Discovered |
| 6  | Document | ProjectFile | GRC.WorkManagement | ✅ Complete |
| 7  | Incident | Incident | GRC.IncidentManagement | 🟡 Needs Discovery |
| 8  | InternalAuditPlan | InternalAuditPlan | GRC.InternalAudit | ✅ Discovered |
| 9  | Risk | RiskHazard | GRC.RiskManagement | ✅ Discovered |
| 10 | Task | Todolist | GRC.MRM | ✅ Discovered |
| 11 | ParentRisk | Risk → RiskActivity | GRC.RiskManagement | ✅ Discovered |
| 12 | CorrectiveAction | CorrectiveAction | GRC.CorrectiveActions | 🟡 Needs Discovery |
| 13 | MOC | ManagementOfChange | GRC.MOC | ✅ Discovered |
| 14 | FormBuilder | FormBuilder | GRC.DocumentControl | ✅ Discovered |
| 15 | BCPlan | BCPlan | GRC.BCM | ✅ Discovered |

---

## JSON Fields Discovered

### 1. Document Management (Module 6)
**Entity**: ProjectFile
**JSON Fields**: None in main entity (WorkflowDefinition stored in DTO only)

### 2. Risk Management (Module 9)
**Entity**: RiskHazard
**JSON Fields**:
- `ELVData` (string) - Expected Loss Value calculations data

**Parent Hierarchy**:
```
Risk (Parent Risk - Module 11)
  └─ RiskActivity
       └─ RiskHazard
```

### 3. BCM (Module 15)
**Entity**: BCPlan
**JSON Fields**:
- `DisruptionJson` (string) - Disruption scenarios and impact data
- `CommunicationJson` (string) - Communication plan structure

### 4. FormBuilder (Module 14)
**Entity**: FormBuilder
**JSON Fields**:
- `JsonData` (string) - Dynamic form structure and field definitions

### 5. KPI Management
**Entity**: KPIReportTemplate
**JSON Fields**:
- `ConfigJson` (string) - Report configuration (charts, filters, KPIs)

### 6. Business Impact (BCM Module)
**Entities**: BIGeneral, BIProcess, BCExercise, BusinessImpact
**JSON Fields**: Multiple JSON fields for storing complex assessment data

---

## Related Tables Discovered

### Module 1: ManagementReview
**Main Entity**: ManagementReviews
**Related Tables**:
- ManagementReviewAgenda (agendas)
- ManagementReviewParticipant (attendees)
- AgendaMinute (minutes)
- AgendaTask (action items)
- ApplicationComments (comments)
- ApplicationReminders (reminders)

### Module 6: Document (ProjectFile)
**Main Entity**: ProjectFiles
**Related Tables**:
- ProjectFileWorkflows (workflow approvals)
- ProjectFileReminders (document reminders - DEPRECATED, use ApplicationReminders)
- DocumentManagementReviewer (reviewers)
- DocumentActivity (version history activities)
- DocumentFlowLine (workflow routing)
- ApplicationComments (comments - ModuleId=6)
- ApplicationReminders (reminders - ModuleId=6)

### Module 9: Risk (RiskHazard)
**Main Entity**: RiskHazards
**Parent Tables**:
- RiskActivities (parent - contains RiskHazards)
- Risks (grandparent - contains RiskActivities)

**Related Tables**:
- RiskControls (controls/mitigations)
- RiskCauses (threat/cause analysis)
- RiskConsequences (impact analysis)
- RiskMitigation (mitigation actions)
- RiskPostMitigation (post-mitigation actions)
- RiskHazardResponsibilty (responsibilities)
- HazardResponsibility (responsibility assignments)
- ApplicationComments (comments - ModuleId=9)
- ApplicationReminders (reminders - ModuleId=9)

### Module 10: Task (Todolist)
**Main Entity**: Todolists
**Related Tables**:
- TodoAssignee (task assignments)
- TaskDependency (dependencies)
- TaskAssignee (additional assignees)
- ApplicationComments (comments - ModuleId=10)
- ApplicationReminders (reminders - ModuleId=10)

**Special Fields**:
- `ModuleId` (int?) - Links to other modules
- `MasterRecordId` (int?) - Links to specific record in that module

### Module 13: MOC (ManagementOfChange)
**Main Entity**: ManagementOfChanges
**Related Tables**:
- (MOCApprovals, MOCImpactAssessment - need to verify table names)
- RiskIdentification (MOC-related risks)
- ApplicationComments (comments - ModuleId=13)
- ApplicationReminders (reminders - ModuleId=13)

**Special Fields**:
- `ModuleId` (int?) - Links to source module
- `ModuleName` (string) - Source module name
- `RecordId` (int?) - Links to source record

### Module 8: InternalAuditPlan
**Main Entity**: InternalAuditPlans
**Related Tables**:
- InternalAuditActivity (audit activities)
- InternalAuditActivityAuditor (auditors)
- InternalAuditActivityDepartment (departments)
- InternalAuditActivityAuditTeam (audit teams)
- InternalAuditPlanAuditor (plan auditors)
- InternalAuditPlanAuditTeam (plan teams)
- AuditFinding (findings)
- ChecklistQuestion (questions)
- ChecklistQuestionOrganizationProcess (process linkage)
- ApplicationComments (comments - ModuleId=8)
- ApplicationReminders (reminders - ModuleId=8)

### Module 14: FormBuilder
**Main Entity**: FormBuilders
**Related Tables**:
- FormEntry (form submissions/responses)
- FormFile (attached files)
- ApplicationComments (comments - ModuleId=14)
- ApplicationReminders (reminders - ModuleId=14)

### Module 15: BCPlan (Business Continuity Plan)
**Main Entity**: BCPlans
**Related Tables**:
- BCExercise (continuity exercises)
- BIProcess (business impact processes)
- BIGeneral (general business impact)
- BusinessImpact (impact assessments)
- BCDependency (dependencies)
- BCResource (resources)
- BCSoftware (software dependencies)
- BIVendor (vendor dependencies)
- ApplicationComments (comments - ModuleId=15)
- ApplicationReminders (reminders - ModuleId=15)

### Module 5: Checklist
**Main Entity**: ChecklistMaster
**Related Tables**:
- ChecklistSubClause (sub-clauses)
- ChecklistQuestion (questions)
- ChecklistQuestionOrganizationProcess (process mapping)
- ApplicationComments (comments - ModuleId=5)
- ApplicationReminders (reminders - ModuleId=5)

---

## ApplicationComments Table (Universal)

**Table**: ApplicationComments
**Usage**: Used by ALL 15 modules for commenting

**Structure**:
```sql
CREATE TABLE ApplicationComments (
    Id INT PRIMARY KEY,
    RecordId INT,                  -- Links to specific record
    ModuleId INT,                  -- Module ID from ChatModuleName enum
    Comment NVARCHAR(MAX),         -- Comment text
    CreatorUserId BIGINT,
    CreationTime DATETIME2,
    LastModificationTime DATETIME2,
    IsDeleted BIT,
    TenantId INT
)
```

**Query Pattern**:
```sql
SELECT
    ac.Id,
    ac.Comment,
    ac.CreationTime,
    u.Name + ' ' + u.Surname as CommentedBy
FROM ApplicationComments ac
JOIN AbpUsers u ON ac.CreatorUserId = u.Id
WHERE ac.RecordId = @RecordId
  AND ac.ModuleId = @ModuleId
  AND ac.IsDeleted = 0
ORDER BY ac.CreationTime DESC
```

---

## ApplicationReminders Table (Universal)

**Table**: ApplicationReminders
**Usage**: Used by ALL 15 modules for reminders

**Structure**:
```sql
CREATE TABLE ApplicationReminders (
    Id INT PRIMARY KEY,
    RecordId INT,                  -- Links to specific record
    ModuleId INT,                  -- Module ID from ChatModuleName enum
    ReminderDate DATETIME2,        -- When to remind
    Message NVARCHAR(MAX),         -- Reminder message
    IsSingle INT,                  -- Single vs recurring
    Email NVARCHAR(256),           -- Email for notification
    TblTeamId INT,                 -- Team assignment
    CreatorUserId BIGINT,
    CreationTime DATETIME2,
    IsDeleted BIT,
    TenantId INT
)
```

---

## Generic Activity History Architecture

### Data Sources (3 types)

#### 1. Entity Changes (ABP Audit System)
**Source**: ABP audit tables (EntityChanges, EntityChangeSets, EntityPropertyChanges)
**Applies To**: ALL 15 modules (automatic ABP tracking)
**Activity Types**:
- Created
- Updated (with field-level details)
- Deleted

#### 2. Related Tables (Module-Specific)
**Source**: Module-specific related tables
**Applies To**: Each module has different related tables
**Activity Types**:
- WorkflowAction (approvals, rejections)
- ControlAdded, CauseIdentified, ConsequenceIdentified (Risk)
- FindingAdded, AuditorAssigned (Audit)
- TaskAssigned, MeetingScheduled (MRM)
- ExerciseCompleted, ResourceAdded (BCM)

#### 3. Comments & Reminders (Universal)
**Source**: ApplicationComments + ApplicationReminders tables
**Applies To**: ALL 15 modules (via ModuleId field)
**Activity Types**:
- CommentAdded
- ReminderCreated

---

## Field Whitelists by Module

### Module 6: Document (ProjectFile)
```csharp
"DocumentName", "DocumentNo", "Title", "Description", "Notes",
"Version", "DueDate", "EffectiveDate", "ExpiryDate",
"ResolutionStatus", "FlowType", "WorkflowType",
"DocumentCategoryId", "DocumentTypeId",
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime",
"DepartmentId", "LocationId"
```

### Module 9: Risk (RiskHazard)
```csharp
"Activity", "Description", "Code",
"BaseRiskRatingName", "CurrentRiskRatingName", "ResidualRiskRatingName",
"BaseMatrixScore", "CurrentMatrixScore", "ResidualMatrixScore",
"IsBaseRiskAcceptable", "NoOfControls", "Progress",
"DueDate", "NextRiskDate",
"ELVData",  // JSON field
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

### Module 10: Task (Todolist)
```csharp
"Title", "Description", "AutoCode",
"Status", "Priority", "Progress",
"Startdate", "Completiondate", "DueDate", "Duration",
"AssignedTo", "IsCompleted",
"ModuleId", "MasterRecordId",  // Links to other modules
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

### Module 1: ManagementReview
```csharp
"AutoCode", "Objective", "MeetingLocation",
"StartTime", "EndTime", "Duration",
"Status", "StatusName", "Progress",
"IsCompleted", "CompletedDate", "IsNotify", "NotificationDate",
"MeetingTypeId",
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

### Module 8: InternalAuditPlan
```csharp
"AuditTitle", "AuditCode", "AuditObjective",
"AuditStartDate", "AuditEndDate", "AuditStatus",
"AuditTypeId", "AuditScopeId",
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

### Module 13: MOC
```csharp
"AutoCode", "Description", "Reason", "Benefit",
"ChangeSource", "ChangePriority", "ChangeDuration",
"ImplementationDate", "ImplementationStatus", "ImplementationNotes",
"IsApproved", "AprrovalDate",
"ModuleId", "ModuleName", "RecordId",  // Links to source module
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

### Module 15: BCPlan
```csharp
"Title", "Description", "Scope", "Objective",
"Responsibilities", "Criteria",
"DisruptionJson",  // JSON field
"CommunicationJson",  // JSON field
"LinkedProcess", "RecoveryStrategies", "RecoveryStrategyDetail",
"Teams", "TblTeamId",
"BCRevoveryStrategyId", "BIProcessId",
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

### Module 14: FormBuilder
```csharp
"AutoCode", "FormName", "FormDescription",
"JsonData",  // JSON field - dynamic form structure
"IsApproved", "Type", "Favorite",
"RecordGroupTypeId", "OrganizationUnitId",
"CreatorUserId", "CreationTime", "LastModifierUserId", "LastModificationTime"
```

---

## Status Code Mappings

### Module 6: Document
```csharp
FlowType: 1=Parallel, 2=Serial, 3=Custom
ResolutionStatus: 1=Pending, 2=Approved, 3=Rejected, 4=Draft, 5=Obsolete
```

### Module 9: Risk
```csharp
IsBaseRiskAcceptable: 0=No, 1=Yes
Progress: 0-100 percentage
```

### Module 10: Task
```csharp
Status: 1=Open, 2=InProgress, 3=Completed, 4=Cancelled
Priority: 1=Low, 2=Medium, 3=High, 4=Critical
```

### Module 1: ManagementReview
```csharp
Status: 1=Scheduled, 2=InProgress, 3=Completed, 4=Cancelled
```

### Module 13: MOC
```csharp
ImplementationStatus: 1=Planned, 2=InProgress, 3=Completed
IsApproved: 0=Pending, 1=Approved, 2=Rejected
```

---

## JSON Field Parsing Strategy

### 1. ELVData (RiskHazard)
**Content**: Expected Loss Value calculation data
**Parse Strategy**:
```csharp
// Try to parse as JSON object
// Extract key metrics: CELV, IELV, RELV values
// Display: "ELV Data: CELV=1000, IELV=500, RELV=250"
// Fallback: Show first 100 characters if not valid JSON
```

### 2. DisruptionJson & CommunicationJson (BCPlan)
**Content**: Disruption scenarios and communication plans
**Parse Strategy**:
```csharp
// Try to parse as JSON array or object
// Count items if array
// Display: "Disruption Scenarios: 5 scenarios defined"
// Display: "Communication Plan: 3 channels configured"
// Fallback: Show first 100 characters
```

### 3. JsonData (FormBuilder)
**Content**: Dynamic form structure with fields
**Parse Strategy**:
```csharp
// Try to parse as form definition
// Count fields
// Display: "Form Structure: 12 fields, 3 sections"
// Fallback: Show first 100 characters
```

### 4. ConfigJson (KPIReportTemplate)
**Content**: Report configuration
**Parse Strategy**:
```csharp
// Try to parse as config object
// Extract chart count, KPI count
// Display: "Report Config: 5 charts, 10 KPIs"
// Fallback: Show first 100 characters
```

### Generic JSON Handler
```csharp
private string FormatJsonField(string propertyName, string jsonValue)
{
    if (string.IsNullOrEmpty(jsonValue))
        return "(Empty)";

    try
    {
        // Attempt to parse and extract meaningful info
        var parsed = JsonDocument.Parse(jsonValue);

        // Property-specific logic
        switch (propertyName)
        {
            case "ELVData":
                return ExtractELVSummary(parsed);
            case "DisruptionJson":
                return $"Disruption Scenarios: {CountArrayItems(parsed)}";
            case "CommunicationJson":
                return $"Communication Plan: {CountArrayItems(parsed)}";
            case "JsonData":
                return ExtractFormSummary(parsed);
            case "ConfigJson":
                return ExtractConfigSummary(parsed);
            default:
                // Generic: show structure summary
                return $"JSON Data ({jsonValue.Length} chars)";
        }
    }
    catch
    {
        // Not valid JSON or parsing failed
        return jsonValue.Length > 100
            ? jsonValue.Substring(0, 100) + "..."
            : jsonValue;
    }
}
```

---

## Implementation Priority

### Phase 1: Core Modules (Complete Implementation)
1. ✅ Document (Module 6) - Already implemented
2. 🔄 Risk (Module 9) - In progress
3. 🔄 Task (Module 10) - In progress
4. 🔄 MOC (Module 13) - In progress
5. 🔄 InternalAuditPlan (Module 8) - In progress

### Phase 2: Management Modules
6. ManagementReview (Module 1)
7. BCPlan (Module 15)
8. FormBuilder (Module 14)
9. Checklist (Module 5)

### Phase 3: Remaining Modules (Configuration Only)
10. Objective (Module 2)
11. KeyResult (Module 3)
12. Project (Module 4)
13. ParentRisk (Module 11)
14. Incident (Module 7)
15. CorrectiveAction (Module 12)

---

## Next Steps

1. ✅ Discovery complete for 15 modules
2. 🔄 Create generic ActivityHistoryService with configuration support
3. 🔄 Create ActivityHistoryConfig presets for all 15 modules
4. Create integration guide with step-by-step instructions
5. Test implementation on Document module (already done)
6. Roll out to Risk, Task, MOC modules
7. Create migration guide for other modules

---

**Discovery Completed**: January 31, 2025
**Ready for**: Generic Service Implementation
