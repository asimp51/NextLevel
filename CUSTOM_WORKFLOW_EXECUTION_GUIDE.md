# 📋 CUSTOM WORKFLOW EXECUTION GUIDE

## Overview

This guide explains what happens when custom workflows execute, what users see, and how different workflow types behave.

**Date:** January 19, 2025
**Custom Workflow Types:** 6 (Approval, Acknowledgement, Review, eSign, DocuSign, eID)

---

## 🎯 WORKFLOW TYPES EXPLAINED

### 1. **Approval Workflow** (WorkflowType = 1)

**Purpose:** Multi-stage approval process with Approve/Reject decisions

**User Actions:**
- ✅ **Approve** - Move to next step/stage
- ❌ **Reject** - Stop workflow, return to creator

**Use Cases:**
- Document approval workflows
- Budget approval chains
- Policy review and approval

---

### 2. **Acknowledgement Workflow** (WorkflowType = 2)

**Purpose:** Users acknowledge they have read/received the document

**User Actions:**
- ✅ **Acknowledge** - Confirm receipt/reading
- No reject option (acknowledgement cannot be rejected)

**Use Cases:**
- Policy distribution (employees acknowledge reading)
- Training material distribution
- Safety bulletin acknowledgements

**Key Difference from Approval:**
- No reject button
- Simpler action: "I have read this"
- Tracks `AcknowledgedDate` instead of approval date

---

### 3. **Review Workflow** (WorkflowType = 3)

**Purpose:** Users review and provide comments/feedback

**User Actions:**
- ✅ **Submit Review** - Provide feedback and move forward
- 📝 **Comments Required** - Must provide review comments

**Use Cases:**
- Document review cycles
- Peer review processes
- Quality review workflows

**Key Difference from Approval:**
- Focus on feedback, not approval/rejection
- Comments are mandatory
- Tracks `ReviewedDate`

---

### 4. **eSign Workflow** (WorkflowType = 4)

**Purpose:** Electronic signature collection

**User Actions:**
- ✅ **Sign Document** - Electronically sign
- 🖊️ **Signature Capture** - May include signature pad/input

**Use Cases:**
- Contract signing
- Agreement approvals
- Official document signing

**Key Features:**
- Stores `SignatureData` (signature image/data)
- Tracks `SignedDate`
- Legal audit trail

---

### 5. **DocuSign Workflow** (WorkflowType = 5)

**Purpose:** Integration with DocuSign service

**User Actions:**
- Opens DocuSign interface
- Follows DocuSign signature process

**Use Cases:**
- External party signatures
- Legally binding agreements
- Enterprise signing workflows

---

### 6. **eID Workflow** (WorkflowType = 6)

**Purpose:** Electronic ID verification and signature

**User Actions:**
- eID authentication
- Verified electronic signature

**Use Cases:**
- Government document signing
- High-security approvals
- Compliance-required signatures

---

## 📊 WORKFLOW EXECUTION FLOW

### Example Configuration:

**Document:** "Q4 Budget Proposal"
**Workflow Type:** Approval
**Stages:**
1. **Stage 1:** "Department Review" (Serial) - Alice → Bob → Charlie
2. **Stage 2:** "Finance Approval" (Parallel) - David, Emma, Frank
3. **Stage 3:** "Executive Sign-off" (Serial) - Grace → Henry

---

## 🔄 EXECUTION TIMELINE

### **T0: Workflow Starts**

**Database State:**
```
ProjectFileWorkflows Table:
┌────┬───────────────┬────────┬──────────┬──────────────────┬──────────┬───────────────┬────────────────┬──────────────┐
│ ID │ ProjectFileId │ UserId │ Stage    │ StageName        │ StepOrder│ IsParallelStep│ WorkflowStatus │ ActivateFlow │
├────┼───────────────┼────────┼──────────┼──────────────────┼──────────┼───────────────┼────────────────┼──────────────┤
│ 1  │ 456           │ Alice  │ 1        │ Dept Review      │ 1        │ false         │ null (Pending) │ 1 (Active)   │
│ 2  │ 456           │ Bob    │ 1        │ Dept Review      │ 2        │ false         │ null           │ 0 (Waiting)  │
│ 3  │ 456           │ Charlie│ 1        │ Dept Review      │ 3        │ false         │ null           │ 0            │
│ 4  │ 456           │ David  │ 2        │ Finance Approval │ 1        │ true          │ null           │ 0            │
│ 5  │ 456           │ Emma   │ 2        │ Finance Approval │ 2        │ true          │ null           │ 0            │
│ 6  │ 456           │ Frank  │ 2        │ Finance Approval │ 3        │ true          │ null           │ 0            │
│ 7  │ 456           │ Grace  │ 3        │ Executive Sign   │ 1        │ false         │ null           │ 0            │
│ 8  │ 456           │ Henry  │ 3        │ Executive Sign   │ 2        │ false         │ null           │ 0            │
└────┴───────────────┴────────┴──────────┴──────────────────┴──────────┴───────────────┴────────────────┴──────────────┘
```

**Notifications Sent:**
- ✉️ **Alice** → "Action Required: Q4 Budget Proposal - Department Review (Step 1 of 3)"

**What Alice Sees:**
```
┌─────────────────────────────────────────────┐
│ 📄 Q4 Budget Proposal                       │
├─────────────────────────────────────────────┤
│ Status: Pending Approval                    │
│ Stage: Department Review (Step 1 of 3)      │
│ Your Action: REQUIRED                       │
│                                             │
│ [View Document]                             │
│                                             │
│ Comments: [________________]                │
│                                             │
│ [✅ Approve]  [❌ Reject]                   │
└─────────────────────────────────────────────┘
```

**What Bob Sees:**
```
┌─────────────────────────────────────────────┐
│ 📄 Q4 Budget Proposal                       │
├─────────────────────────────────────────────┤
│ Status: Pending Approval                    │
│ Stage: Department Review (Step 2 of 3)      │
│ Your Action: Waiting for Alice              │
│                                             │
│ [View Only]                                 │
└─────────────────────────────────────────────┘
```

---

### **T1: Alice Clicks "Approve"**

**Backend Process:**
```csharp
// ProjectFilesAppService.cs - Line 1297
ProcessCustomWorkflowStep(new ProcessCustomWorkflowStepInput {
    ProjectFileWorkflowId = 1,
    Status = 1,  // Approved
    Comments = "Budget looks good"
});

// Updates Alice's record
workflow.WorkflowStatus = 1;  // Approved
workflow.ActivateFlow = 0;    // No longer active

// Calls CheckAndActivateNextStageAsync - Line 1406
// Checks: Are all users in Stage 1 done? NO (Bob and Charlie pending)
// Activates next STEP in Stage 1 (Bob)
```

**Database State After:**
```
ID 1: Alice  - Stage 1 - WorkflowStatus = 1 (Approved) - ActivateFlow = 0
ID 2: Bob    - Stage 1 - WorkflowStatus = null         - ActivateFlow = 1 ✨ ACTIVATED
ID 3: Charlie- Stage 1 - WorkflowStatus = null         - ActivateFlow = 0
```

**Notifications Sent:**
- ✉️ **Bob** → "Action Required: Q4 Budget Proposal - Department Review (Step 2 of 3)"
- ✉️ **All watchers** → "Alice approved Q4 Budget Proposal"

**What Bob Sees Now:**
```
┌─────────────────────────────────────────────┐
│ 📄 Q4 Budget Proposal                       │
├─────────────────────────────────────────────┤
│ Status: Pending Approval                    │
│ Stage: Department Review (Step 2 of 3)      │
│ Your Action: REQUIRED                       │
│                                             │
│ Previous: ✅ Alice (Approved)               │
│                                             │
│ [View Document]                             │
│                                             │
│ Comments: [________________]                │
│                                             │
│ [✅ Approve]  [❌ Reject]                   │
└─────────────────────────────────────────────┘
```

---

### **T2: Bob Clicks "Approve"**

**Backend Process:**
```csharp
// Same process as Alice
// Activates Charlie (next in serial)
```

**Database State:**
```
ID 1: Alice  - Stage 1 - WorkflowStatus = 1 - ActivateFlow = 0
ID 2: Bob    - Stage 1 - WorkflowStatus = 1 - ActivateFlow = 0
ID 3: Charlie- Stage 1 - WorkflowStatus = null - ActivateFlow = 1 ✨ ACTIVATED
```

**Notifications:**
- ✉️ **Charlie** → "Action Required"

---

### **T3: Charlie Clicks "Approve"**

**Backend Process:**
```csharp
// ProcessCustomWorkflowStep
workflow.WorkflowStatus = 1;
workflow.ActivateFlow = 0;

// CheckAndActivateNextStageAsync - Line 1406
// Checks: Are all users in Stage 1 done? YES! (All approved)
// Calls ActivateNextStageAsync - Line 1436
// Activates ALL users in Stage 2 (because IsParallelStep = true)
```

**Database State:**
```
ID 1: Alice  - Stage 1 - WorkflowStatus = 1 - ActivateFlow = 0 ✅
ID 2: Bob    - Stage 1 - WorkflowStatus = 1 - ActivateFlow = 0 ✅
ID 3: Charlie- Stage 1 - WorkflowStatus = 1 - ActivateFlow = 0 ✅
ID 4: David  - Stage 2 - WorkflowStatus = null - ActivateFlow = 1 ✨ ACTIVATED
ID 5: Emma   - Stage 2 - WorkflowStatus = null - ActivateFlow = 1 ✨ ACTIVATED
ID 6: Frank  - Stage 2 - WorkflowStatus = null - ActivateFlow = 1 ✨ ACTIVATED
```

**Notifications Sent (Simultaneously):**
- ✉️ **David** → "Action Required: Finance Approval"
- ✉️ **Emma** → "Action Required: Finance Approval"
- ✉️ **Frank** → "Action Required: Finance Approval"

**What David, Emma, and Frank See (All at Same Time):**
```
┌─────────────────────────────────────────────┐
│ 📄 Q4 Budget Proposal                       │
├─────────────────────────────────────────────┤
│ Status: Pending Approval                    │
│ Stage: Finance Approval (Parallel)          │
│ Your Action: REQUIRED                       │
│                                             │
│ Stage 1 Complete: ✅ Alice, Bob, Charlie    │
│                                             │
│ Parallel Approvers:                         │
│ • David (You)                               │
│ • Emma                                      │
│ • Frank                                     │
│                                             │
│ [View Document]                             │
│                                             │
│ Comments: [________________]                │
│                                             │
│ [✅ Approve]  [❌ Reject]                   │
└─────────────────────────────────────────────┘
```

---

### **T4: Emma Clicks "Approve" (First in Parallel)**

**Database State:**
```
ID 4: David  - Stage 2 - WorkflowStatus = null - ActivateFlow = 1 (Still active)
ID 5: Emma   - Stage 2 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
ID 6: Frank  - Stage 2 - WorkflowStatus = null - ActivateFlow = 1 (Still active)
```

**Backend:**
- Checks if Stage 2 complete? NO (David and Frank still pending)
- Does NOT activate Stage 3 yet

**Notifications:**
- ✉️ **David, Frank** → "Emma approved (2 of 3 complete)"

---

### **T5: Frank Clicks "Approve" (Second in Parallel)**

**Database State:**
```
ID 4: David  - Stage 2 - WorkflowStatus = null - ActivateFlow = 1 (Still active)
ID 5: Emma   - Stage 2 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
ID 6: Frank  - Stage 2 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
```

**Backend:**
- Checks if Stage 2 complete? NO (David still pending)
- Waits for David

---

### **T6: David Clicks "Approve" (Last in Parallel)**

**Backend Process:**
```csharp
// CheckAndActivateNextStageAsync
// ALL Stage 2 users complete? YES!
// ActivateNextStageAsync
// Stage 3 is Serial, so activate ONLY first user (Grace)
```

**Database State:**
```
ID 4: David  - Stage 2 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
ID 5: Emma   - Stage 2 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
ID 6: Frank  - Stage 2 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
ID 7: Grace  - Stage 3 - WorkflowStatus = null - ActivateFlow = 1 ✨ ACTIVATED
ID 8: Henry  - Stage 3 - WorkflowStatus = null - ActivateFlow = 0
```

**Notifications:**
- ✉️ **Grace** → "Action Required: Executive Sign-off"

---

### **T7: Grace Clicks "Approve"**

**Database State:**
```
ID 7: Grace  - Stage 3 - WorkflowStatus = 1    - ActivateFlow = 0 ✅
ID 8: Henry  - Stage 3 - WorkflowStatus = null - ActivateFlow = 1 ✨ ACTIVATED
```

**Notifications:**
- ✉️ **Henry** → "Action Required: Executive Sign-off (Final Step)"

---

### **T8: Henry Clicks "Approve" (FINAL USER)**

**Backend Process:**
```csharp
// CheckAndActivateNextStageAsync - Line 1406
// ALL Stage 3 users complete? YES!
// Is there a Stage 4? NO!
// WORKFLOW COMPLETE ✅

// ProjectFile.IsApproved = true
// ProjectFile.ApprovalDate = DateTime.Now
```

**Database State:**
```
ID 7: Grace  - Stage 3 - WorkflowStatus = 1 - ActivateFlow = 0 ✅
ID 8: Henry  - Stage 3 - WorkflowStatus = 1 - ActivateFlow = 0 ✅

ALL 8 RECORDS APPROVED ✅
```

**Notifications Sent (To Everyone):**
- ✉️ **Creator** → "Q4 Budget Proposal - APPROVED"
- ✉️ **All approvers** → "Workflow Complete - Document Approved"

**Document Status:**
```
┌─────────────────────────────────────────────┐
│ 📄 Q4 Budget Proposal                       │
├─────────────────────────────────────────────┤
│ Status: ✅ APPROVED                         │
│ Approval Date: 2025-01-19                   │
│                                             │
│ Workflow Complete:                          │
│ ✅ Stage 1: Dept Review (Alice→Bob→Charlie) │
│ ✅ Stage 2: Finance (David, Emma, Frank)    │
│ ✅ Stage 3: Executive (Grace→Henry)         │
│                                             │
│ [View Final Document]                       │
└─────────────────────────────────────────────┘
```

---

## ❌ REJECTION SCENARIO

### **Alternative T2: Bob Clicks "Reject"**

**Backend Process:**
```csharp
// ProcessCustomWorkflowStep
workflow.WorkflowStatus = 2;  // Rejected
workflow.ActivateFlow = 0;

// HandleWorkflowRejectionAsync - Line 1479
// Marks workflow as rejected
// STOPS all further progression
// No more users activated
```

**Database State:**
```
ID 1: Alice  - Stage 1 - WorkflowStatus = 1 - ActivateFlow = 0 ✅
ID 2: Bob    - Stage 1 - WorkflowStatus = 2 - ActivateFlow = 0 ❌ REJECTED
ID 3: Charlie- Stage 1 - WorkflowStatus = null - ActivateFlow = 0 (Never activated)
ID 4-8: All remain ActivateFlow = 0 (Never activated)
```

**Notifications Sent:**
- ✉️ **Creator** → "REJECTED: Q4 Budget Proposal by Bob"
- ✉️ **Alice** → "Workflow rejected by Bob"
- ✉️ **All watchers** → "Workflow stopped - Rejection by Bob"

**Document Status:**
```
┌─────────────────────────────────────────────┐
│ 📄 Q4 Budget Proposal                       │
├─────────────────────────────────────────────┤
│ Status: ❌ REJECTED                         │
│ Rejected By: Bob                            │
│ Rejection Date: 2025-01-19                  │
│                                             │
│ Reason: Budget figures need revision        │
│                                             │
│ Progress:                                   │
│ ✅ Alice (Approved)                         │
│ ❌ Bob (Rejected) ← Stopped here           │
│                                             │
│ [Revise Document]  [View Comments]          │
└─────────────────────────────────────────────┘
```

---

## 🧪 TEST SCENARIOS

### **Test Scenario 1: Approval Workflow - All Approve**

**Setup:**
- Workflow Type: Approval
- Stage 1: "Initial Review" (Serial) - User A → User B
- Stage 2: "Final Approval" (Parallel) - User C, User D

**Test Steps:**
1. Create document with custom workflow
2. Start workflow
3. **User A:** Login → See approval request → Click "Approve"
4. **User B:** Login → See approval request → Click "Approve"
5. **User C & D:** Login simultaneously → Both see approval requests
6. **User C:** Click "Approve"
7. **User D:** Click "Approve"

**Expected Results:**
- ✅ After Step 3: User B gets notified, User A's status = Approved
- ✅ After Step 4: Users C & D get notified simultaneously
- ✅ After Step 6: User D still sees approval pending
- ✅ After Step 7: Workflow complete, document approved

---

### **Test Scenario 2: Approval Workflow - Early Rejection**

**Setup:**
- Same as Scenario 1

**Test Steps:**
1. Create document with custom workflow
2. Start workflow
3. **User A:** Click "Approve"
4. **User B:** Click "Reject" with comment "Needs more data"

**Expected Results:**
- ✅ After Step 4: Workflow STOPS
- ✅ Users C & D are NEVER notified
- ✅ Document status = Rejected
- ✅ Creator receives rejection notification with Bob's comments

---

### **Test Scenario 3: Acknowledgement Workflow**

**Setup:**
- Workflow Type: Acknowledgement
- Stage 1: "All Staff" (Parallel) - User A, User B, User C, User D

**Test Steps:**
1. Create policy document
2. Start acknowledgement workflow
3. **All users:** Receive notification simultaneously
4. **User A:** Click "Acknowledge"
5. **User C:** Click "Acknowledge"
6. **User B:** Click "Acknowledge"
7. **User D:** Click "Acknowledge"

**Expected Results:**
- ✅ All users get notification at T0
- ✅ No "Reject" button shown
- ✅ Only "Acknowledge" button visible
- ✅ After each acknowledgement, counter updates (e.g., "3 of 4 acknowledged")
- ✅ After Step 7: All acknowledged, workflow complete
- ✅ Database: All have `IsAcknowledged = true` and `AcknowledgedDate` set

**What Users See:**
```
┌─────────────────────────────────────────────┐
│ 📄 New Safety Policy                        │
├─────────────────────────────────────────────┤
│ Status: Acknowledgement Required            │
│ Stage: All Staff                            │
│                                             │
│ [View Policy]                               │
│                                             │
│ ☑️ I acknowledge that I have read and      │
│    understand this policy                   │
│                                             │
│ [✅ Acknowledge]                            │
└─────────────────────────────────────────────┘
```

---

### **Test Scenario 4: Review Workflow**

**Setup:**
- Workflow Type: Review
- Stage 1: "Peer Review" (Serial) - Reviewer A → Reviewer B

**Test Steps:**
1. Create draft document
2. Start review workflow
3. **Reviewer A:** Add comments "Section 3 needs clarification" → Submit Review
4. **Reviewer B:** Add comments "References look good" → Submit Review

**Expected Results:**
- ✅ Comments are REQUIRED (cannot submit without comments)
- ✅ After Step 3: Reviewer B gets notified
- ✅ After Step 4: Workflow complete
- ✅ Database: Both have `IsReviewed = true` and `ReviewedDate` set
- ✅ Creator can see all review comments

**What Reviewers See:**
```
┌─────────────────────────────────────────────┐
│ 📄 Research Paper Draft                     │
├─────────────────────────────────────────────┤
│ Status: Review Required                     │
│ Stage: Peer Review (Step 1 of 2)            │
│                                             │
│ [View Document]                             │
│                                             │
│ Review Comments: (Required)                 │
│ [________________________________]          │
│ [________________________________]          │
│                                             │
│ [📝 Submit Review]                          │
└─────────────────────────────────────────────┘
```

---

### **Test Scenario 5: eSign Workflow**

**Setup:**
- Workflow Type: eSign
- Stage 1: "Signatories" (Serial) - Signer A → Signer B → Signer C

**Test Steps:**
1. Create contract document
2. Start eSign workflow
3. **Signer A:** View document → Enter signature → Sign
4. **Signer B:** View document → Enter signature → Sign
5. **Signer C:** View document → Enter signature → Sign

**Expected Results:**
- ✅ Signature input field displayed
- ✅ After each signature: Next signer notified
- ✅ Database: Each has `IsSigned = true`, `SignedDate`, and `SignatureData` (base64)
- ✅ After Step 5: All signed, document locked
- ✅ Final document shows all signatures with timestamps

**What Signers See:**
```
┌─────────────────────────────────────────────┐
│ 📄 Employment Contract                      │
├─────────────────────────────────────────────┤
│ Status: Signature Required                  │
│ Stage: Signatories (Step 2 of 3)            │
│                                             │
│ [View Full Contract]                        │
│                                             │
│ Previous Signatures:                        │
│ ✅ Signer A - 2025-01-19 10:30 AM           │
│                                             │
│ Your Signature:                             │
│ ┌─────────────────────────────────────┐    │
│ │ [Signature Pad/Input]               │    │
│ │                                     │    │
│ └─────────────────────────────────────┘    │
│                                             │
│ [🖊️ Sign Document]                         │
└─────────────────────────────────────────────┘
```

---

## 📊 COMPARISON: Custom vs Old Workflows

### **Old Serial Workflow (FlowType = 2)**
```
User A → User B → User C → User D → User E
│        │        │        │        │
└────────┴────────┴────────┴────────┴──→ ALL in sequence
```

**Limitations:**
- No stages/grouping
- Cannot have parallel sections
- All users treated equally

---

### **Old Parallel Workflow (FlowType = 1)**
```
User A ─┐
User B ─┤
User C ─┼──→ ALL at once, complete when last finishes
User D ─┤
User E ─┘
```

**Limitations:**
- No stages/progression
- Cannot have serial sections
- All or nothing

---

### **New Custom Workflow (FlowType = 3)**
```
Stage 1 (Serial):        User A → User B → User C
                                             │
                                             ↓
Stage 2 (Parallel):      User D ─┐
                         User E ─┼──→ All at once
                         User F ─┘
                                  │
                                  ↓
Stage 3 (Serial):        User G → User H
```

**Advantages:**
- ✅ Mix serial and parallel execution
- ✅ Logical stage grouping
- ✅ Progressive workflow control
- ✅ Multiple workflow types (Approval, Acknowledgement, etc.)
- ✅ Better visualization
- ✅ More flexible business processes

---

## 🔍 BACKEND CODE FLOW

### **Method Call Sequence:**

```
User clicks "Approve"
    │
    ↓
1. ProjectFilesAppService.ProcessCustomWorkflowStep()
   (Line 1297 in ProjectFilesAppService.cs)
    │
    ├─→ Update workflow.WorkflowStatus = 1 (Approved)
    ├─→ Update workflow.ActivateFlow = 0 (No longer active)
    ├─→ Save to database
    │
    ↓
2. CheckAndActivateNextStageAsync()
   (Line 1406)
    │
    ├─→ Query: Get all users in current stage
    ├─→ Check: Are ALL users in stage complete?
    │
    ├─→ If NO:  Activate next user in same stage (Serial)
    │           Exit
    │
    ├─→ If YES: Continue to step 3
    │
    ↓
3. ActivateNextStageAsync()
   (Line 1436)
    │
    ├─→ Get next stage number (currentStage + 1)
    ├─→ Query: Get all users in next stage
    ├─→ Check: Is next stage parallel or serial?
    │
    ├─→ If Parallel: Set ActivateFlow = 1 for ALL users in stage
    │                Send notifications to ALL
    │
    ├─→ If Serial:   Set ActivateFlow = 1 for FIRST user only
    │                Send notification to first user only
    │
    ↓
4. SendWorkflowNotificationAsync()
   (Line 1512)
    │
    ├─→ Create notification record
    ├─→ Send email/push notification
    └─→ Update dashboard
```

---

## 🎯 KEY BEHAVIORS

### **Serial Stage Execution:**
- Only ONE user active at a time
- Next user activated AFTER previous approves
- Rejection stops workflow immediately

### **Parallel Stage Execution:**
- ALL users in stage activated simultaneously
- Any user can act in any order
- Stage complete when LAST user acts
- If ANY user rejects → workflow stops

### **Stage Progression:**
- Stage N+1 starts ONLY when ALL of Stage N complete
- No skipping stages
- Sequential stage flow

### **Workflow Completion:**
- Complete when last user in last stage acts
- Document.IsApproved = true (for Approval workflows)
- All notifications sent

---

## 📞 SUPPORT REFERENCE

**Related Files:**
- Backend Logic: `src/GRC.Application/WorkManagement/ProjectFilesAppService.cs` (Lines 1259-1577)
- DTOs: `src/GRC.Application.Shared/WorkManagement/Dtos/WorkflowDefinitionDto.cs`
- UI Builder: `src/GRC.Web.Mvc/Areas/App/Views/ProjectFiles/_CustomWorkflowBuilderModal.cshtml`

**Testing Guide:** `VERIFICATION_AND_TESTING_GUIDE.md`
**Integration Guide:** `CUSTOM_WORKFLOW_INTEGRATION_GUIDE.md`
**Reusability Guide:** `CUSTOM_WORKFLOW_REUSABILITY.md`

---

**End of Execution Guide**

✅ All 6 workflow types explained
✅ Complete execution flow documented
✅ Test scenarios provided
✅ User interface examples included
✅ Backend code flow mapped
