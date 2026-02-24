# Inspection Module - Communication System Architecture

## Visual Guide: Internal & External User Communication Flows

---

## 1. Overall Architecture

```
+----------------------------------------------------------+
|                    INSPECTION MODULE                      |
|                                                          |
|  +------------------+        +----------------------+    |
|  |  INTERNAL USER   |        |   EXTERNAL USER      |    |
|  |  (Logged-in)     |        |   (Via Email Token)  |    |
|  +--------+---------+        +----------+-----------+    |
|           |                             |                |
|           v                             v                |
|  +------------------+        +----------------------+    |
|  | InspectionsCtrl  |        | ExternalInspection   |    |
|  | /App/Inspections |        | Ctrl (Public)        |    |
|  +--------+---------+        +----------+-----------+    |
|           |                             |                |
|           +----------+    +-------------+                |
|                      |    |                              |
|                      v    v                              |
|              +------------------+                        |
|              | InspectionsApp   |                        |
|              | Service          |                        |
|              | (Shared Logic)   |                        |
|              +--------+---------+                        |
|                       |                                  |
|                       v                                  |
|              +------------------+                        |
|              | Inspection       |                        |
|              | Entity           |                        |
|              | (JsonData)       |                        |
|              +------------------+                        |
+----------------------------------------------------------+
```

---

## 2. Internal User Flow

### Step 1: Finding a Non-Conformity (NC)

```
INTERNAL USER
    |
    v
+----------------------------------+
| Inspection Index Page            |
| /App/Inspections                 |
| (Index.js + Index.cshtml)        |
+----------------------------------+
    |
    | Clicks "Execute" on inspection
    v
+----------------------------------+
| Execute Visual Checklist         |
| ExecuteVisualChecklist.cshtml    |
| ExecuteVisualChecklist.js        |
+----------------------------------+
    |
    | User answers questions
    | Flags an item as Non-Conformity
    | Clicks "NC" button on question
    v
+----------------------------------+
| NC Created in JsonData           |
| {                                |
|   ncId: "guid",                  |
|   title: "...",                  |
|   status: "Open",               |
|   communications: [],            |
|   files: []                      |
| }                                |
+----------------------------------+
```

### Step 2: NC Details Modal (View/Edit NC)

```
INTERNAL USER
    |
    | Clicks NC item in list
    v
+------------------------------------------+
|  NC Details Modal                        |
|  _NcDetailsModal.cshtml                  |
|  _NcDetailsModal.js                      |
+------------------------------------------+
|                                          |
|  +------------------------------------+  |
|  | TABS:                              |  |
|  |                                    |  |
|  | [Communication] [Documents]        |  |
|  | [Root Cause]    [Audit Trail]      |  |
|  +------------------------------------+  |
|                                          |
|  Communication Tab:                      |
|  +------------------------------------+  |
|  | Chat Container                     |  |
|  | #ncModal_ChatContainer             |  |
|  |                                    |  |
|  | +-------------------------------+  |  |
|  | | Internal: "Found crack..."   |  |  |
|  | | (blue, left-aligned)         |  |  |
|  | +-------------------------------+  |  |
|  |                                    |  |
|  | +-------------------------------+  |  |
|  | | External: "Will investigate" |  |  |
|  | | (green, right-aligned)       |  |  |
|  | +-------------------------------+  |  |
|  |                                    |  |
|  | [Type message...] [Send]          |  |
|  +------------------------------------+  |
|                                          |
|  ACTION BUTTONS:                         |
|  [Edit] [Send External] [Send Internal]  |
|  [Close NC]                              |
+------------------------------------------+
```

### Step 3A: Send to External (Email + Token)

```
INTERNAL USER
    |
    | Clicks "Send to External" button
    v
+------------------------------------------+
|  Send to External Flow                   |
+------------------------------------------+
    |
    | 1. Creates unique access token
    | 2. Stores token in Inspection.JsonData
    | 3. Sends email with tokenized URL
    v
+------------------------------------------+
| EMAIL SENT TO EXTERNAL USER              |
|                                          |
| Subject: NC Notification - [Title]       |
| Body:                                    |
|   "You have been assigned to review      |
|    a non-conformity..."                  |
|                                          |
|   [Click Here to Respond]               |
|   URL: /ExternalInspection?token=xyz123  |
+------------------------------------------+
```

### Step 3B: Send to Internal (In-App Notification)

```
INTERNAL USER
    |
    | Clicks "Send to Internal" button
    v
+------------------------------------------+
|  Send to Internal Flow                   |
+------------------------------------------+
    |
    | 1. Creates notification for target user
    | 2. SignalR pushes real-time alert
    | 3. Target user sees in notification bell
    v
+------------------------------------------+
| TARGET INTERNAL USER                     |
|                                          |
| [Bell Icon] (1) New Notification         |
|   "You've been assigned NC: [Title]"     |
|                                          |
| Clicks notification -> Opens NC Details  |
+------------------------------------------+
```

---

## 3. External User Flow

```
EXTERNAL USER (No login required)
    |
    | Receives email with tokenized link
    | Clicks: /ExternalInspection?token=xyz123
    v
+------------------------------------------+
| ExternalInspectionController             |
| (Public - No [Authorize])               |
+------------------------------------------+
    |
    | 1. ValidateToken(token)
    |    - Check token exists in JsonData
    |    - Check token not expired
    |    - Check token not revoked
    |
    | Token INVALID?
    |    -> Error page "Link expired"
    |
    | Token VALID?
    |    -> Load inspection + NC data
    v
+------------------------------------------+
| External Inspection View                 |
| ExternalInspection/Index.cshtml          |
| (Standalone page, no ABP layout)         |
+------------------------------------------+
|                                          |
|  +------------------------------------+  |
|  | NC Information (Read-Only)         |  |
|  | Title: Structural Crack Found      |  |
|  | Status: Open                       |  |
|  | Priority: High                     |  |
|  | Created: Feb 20, 2026              |  |
|  +------------------------------------+  |
|                                          |
|  +------------------------------------+  |
|  | COMMUNICATION PANEL                |  |
|  |                                    |  |
|  | +-------------------------------+  |  |
|  | | Internal: "Found crack..."   |  |  |
|  | | (blue background)            |  |  |
|  | +-------------------------------+  |  |
|  |                                    |  |
|  | +-------------------------------+  |  |
|  | | External: "Noted, we will    |  |  |
|  | |  send team on Monday"        |  |  |
|  | | (green background)           |  |  |
|  | +-------------------------------+  |  |
|  |                                    |  |
|  | [Type your response...] [Send]    |  |
|  +------------------------------------+  |
|                                          |
|  +------------------------------------+  |
|  | FILE UPLOAD SECTION                |  |
|  |                                    |  |
|  | [Choose File] [Upload]            |  |
|  |                                    |  |
|  | Uploaded Files:                    |  |
|  | - report.pdf (2.3 MB) [Download]  |  |
|  | - photo.jpg (1.1 MB)  [Download]  |  |
|  +------------------------------------+  |
|                                          |
|  +------------------------------------+  |
|  | ROOT CAUSE ANALYSIS FORM           |  |
|  |                                    |  |
|  | Immediate Cause: [___________]    |  |
|  | Underlying Cause: [___________]   |  |
|  | Corrective Action: [__________]   |  |
|  | Preventive Action: [__________]   |  |
|  |                                    |  |
|  | [Submit Root Cause Analysis]       |  |
|  +------------------------------------+  |
+------------------------------------------+
```

---

## 4. Backend API Endpoints

### Internal API (Requires Authentication)

```
InspectionsController (/App/Inspections)
================================================

GET  /GetNcDetails            -> NC info for modal
POST /UpdateNonConformity     -> Edit NC title/description
POST /AddCommunication        -> Send internal message
GET  /GetNcCommunications     -> Load chat messages
POST /SendToExternal          -> Generate token + send email
POST /SendToInternal          -> Notify internal user
POST /CloseNc                 -> Close NC with comment
GET  /GetNcFiles              -> List uploaded files
POST /UploadNcFile            -> Upload file to NC
GET  /GetRootCause            -> Get root cause analysis
GET  /GetAuditTrail           -> Get NC audit trail

InspectionsAppService (Shared Business Logic)
================================================

UpdateNonConformity(input)
  -> Finds NC in JsonData
  -> Updates title/description
  -> Saves to database
  -> Returns success

AddCommunication(input)
  -> Finds NC in JsonData
  -> Appends message to communications[]
  -> Sets isExternal = false (internal)
  -> Saves + triggers SignalR

GetNcCommunications(inspectionId, ncId)
  -> Loads inspection JsonData
  -> Returns communications[] for NC

SendToExternal(input)
  -> Generates unique token (Guid)
  -> Stores in NC.externalTokens[]
  -> Sends email via EmailSender
  -> Logs in audit trail

CloseNc(input)
  -> Updates NC status to "Closed"
  -> Records closure comment
  -> Logs in audit trail
  -> Notifies assigned users
```

### External API (Public - No Auth Required)

```
ExternalInspectionController (/ExternalInspection)
====================================================

GET  /Index?token=xyz         -> Validate token + load view
POST /AddExternalMessage      -> Send message as external
POST /UploadExternalFile      -> Upload file as external
POST /SubmitRootCause         -> Submit root cause form

ExternalInspectionController Flow:
====================================================

Index(token):
  1. Call inspectionService.ValidateExternalToken(token)
  2. If invalid -> return ErrorView("Link expired")
  3. If valid -> load inspection + NC data
  4. Build ExternalInspectionViewModel
  5. Return View with NC details

AddExternalMessage(token, message):
  1. Validate token
  2. Call inspectionService.AddCommunication({
       inspectionId, ncId, message,
       isExternal: true,   // <-- KEY DIFFERENCE
       externalName: "External User"
     })
  3. SignalR notifies internal users

UploadExternalFile(token, file):
  1. Validate token
  2. Upload to Azure Blob Storage
  3. Add file reference to NC.files[]
  4. Return file info

SubmitRootCause(token, rootCauseData):
  1. Validate token
  2. Save root cause to NC.rootCause
  3. Notify internal users
  4. Log in audit trail
```

---

## 5. SignalR Real-Time Communication

```
+------------------+                    +------------------+
| INTERNAL USER    |                    | EXTERNAL USER    |
| (Browser)        |                    | (Browser)        |
+--------+---------+                    +--------+---------+
         |                                       |
         | SignalR WebSocket                      | HTTP POST
         | Connection                             | (No SignalR)
         |                                       |
         v                                       v
+----------------------------------------------------------+
|                    SERVER                                 |
|                                                          |
|  AddCommunication() is called                            |
|       |                                                  |
|       v                                                  |
|  Save message to JsonData                                |
|       |                                                  |
|       v                                                  |
|  _chatCommunicator.SendMessage(                          |
|      targetUserId,                                       |
|      "New NC message from [sender]"                      |
|  )                                                       |
|       |                                                  |
|       v                                                  |
|  SignalR Hub pushes to connected internal users           |
|                                                          |
+----------------------------------------------------------+
         |
         v
+------------------+
| INTERNAL USER    |
| Gets real-time   |
| notification     |
| (toast + bell)   |
+------------------+

NOTE: External users do NOT have SignalR.
They see new messages on page refresh only.
```

---

## 6. Chat UI Message Rendering

### Internal View (NC Details Modal)

```
+------------------------------------------+
| Chat Container                           |
|                                          |
| +--------------------------------------+ |
| | [Avatar] John Smith - Feb 20, 10:30  | |
| | "Found structural crack in beam B3"  | |
| | Background: Light Blue               | |
| | Alignment: Left                      | |
| | Class: .chat-message.internal        | |
| +--------------------------------------+ |
|                                          |
| +--------------------------------------+ |
| |    Ahmed Hassan - Feb 20, 14:15 [Av] | |
| |    "Will send team to investigate"   | |
| |              Background: Light Green | |
| |                  Alignment: Right    | |
| |     Class: .chat-message.external    | |
| +--------------------------------------+ |
|                                          |
| +--------------------------------------+ |
| | [Avatar] John Smith - Feb 21, 09:00  | |
| | "Any update on the investigation?"   | |
| | Background: Light Blue               | |
| +--------------------------------------+ |
|                                          |
| [____Type message here____] [Send >]    |
+------------------------------------------+
```

### External View (ExternalInspection/Index)

```
+------------------------------------------+
| Communication Panel                      |
|                                          |
| +--------------------------------------+ |
| | Internal - Feb 20, 10:30             | |
| | "Found structural crack in beam B3"  | |
| | Badge: [Internal] (badge1)           | |
| | Background: #e3f2fd (blue tint)      | |
| +--------------------------------------+ |
|                                          |
| +--------------------------------------+ |
| | You - Feb 20, 14:15                  | |
| | "Will send team to investigate"      | |
| | Badge: [External] (badge1)           | |
| | Background: #e8f5e9 (green tint)     | |
| +--------------------------------------+ |
|                                          |
| +--------------------------------------+ |
| | Internal - Feb 21, 09:00             | |
| | "Any update on the investigation?"   | |
| | Background: #e3f2fd (blue tint)      | |
| +--------------------------------------+ |
|                                          |
| [____Type your response____] [Send >]   |
+------------------------------------------+
```

---

## 7. Data Storage Structure

### Inspection.JsonData (NC Communications)

```json
{
  "pages": [...],
  "nonConformities": [
    {
      "ncId": "a1b2c3d4-...",
      "title": "Structural Crack in Beam B3",
      "description": "Visible crack found during inspection...",
      "status": "Open",
      "createdBy": "John Smith",
      "createdDate": "2026-02-20T10:30:00",
      "questionId": "q-123",
      "pageIndex": 2,

      "communications": [
        {
          "id": "msg-001",
          "message": "Found structural crack in beam B3",
          "userName": "John Smith",
          "isExternal": false,
          "timestamp": "2026-02-20T10:30:00"
        },
        {
          "id": "msg-002",
          "message": "Will send team to investigate",
          "userName": "Ahmed Hassan",
          "isExternal": true,
          "timestamp": "2026-02-20T14:15:00"
        }
      ],

      "files": [
        {
          "fileId": "file-001",
          "fileName": "crack-photo.jpg",
          "fileExtension": ".jpg",
          "fileSize": 1153434,
          "blobUrl": "https://storage.blob.core.windows.net/...",
          "uploadedBy": "Ahmed Hassan",
          "uploadedAt": "2026-02-20T14:20:00",
          "isExternal": true,
          "status": 1
        }
      ],

      "rootCause": {
        "immediateCause": "Concrete mix ratio incorrect",
        "underlyingCause": "Supplier changed formula",
        "correctiveAction": "Replace beam section",
        "preventiveAction": "Implement supplier QC checks",
        "submittedBy": "Ahmed Hassan",
        "submittedDate": "2026-02-21T09:00:00"
      },

      "externalTokens": [
        {
          "token": "xyz123-abc456-...",
          "email": "ahmed@contractor.com",
          "createdDate": "2026-02-20T10:35:00",
          "expiryDate": "2026-03-20T10:35:00",
          "isRevoked": false
        }
      ],

      "auditTrail": [
        {
          "action": "Created",
          "userName": "John Smith",
          "timestamp": "2026-02-20T10:30:00",
          "actionDescription": "NC created during inspection"
        },
        {
          "action": "SentToExternal",
          "userName": "John Smith",
          "timestamp": "2026-02-20T10:35:00",
          "actionDescription": "Sent to ahmed@contractor.com"
        }
      ]
    }
  ]
}
```

---

## 8. Key Differences Summary

| Aspect | Internal User | External User |
|--------|--------------|---------------|
| **Authentication** | ABP login required | Token-based (no login) |
| **Access URL** | `/App/Inspections/...` | `/ExternalInspection?token=xyz` |
| **Controller** | `InspectionsController` | `ExternalInspectionController` |
| **Token Required** | No | Yes (in URL query string) |
| **Messages** | `isExternal: false` | `isExternal: true` |
| **Message Color** | Blue/Left-aligned | Green/Right-aligned |
| **File Upload** | Via NC Details Modal | Via External View |
| **Root Cause** | View only (in modal tab) | Can submit form |
| **Real-Time** | SignalR notifications | Page refresh only |
| **NC Actions** | Edit, Close, Send | Respond, Upload, Root Cause |
| **Layout** | ABP App Layout (sidebar) | Standalone page (no sidebar) |
| **Session** | Full ABP session | Stateless token validation |
| **Audit Trail** | Full access | Not visible |
| **Multiple NCs** | See all NCs on inspection | See only assigned NC |

---

## 9. Complete Communication Sequence Diagram

```
TIMELINE OF A TYPICAL NC COMMUNICATION:

T0: Internal user executes checklist, flags NC
    |
    | [InspectionsAppService.CreateNonConformity()]
    | [NC saved in JsonData with status: "Open"]
    v

T1: Internal user opens NC Details Modal
    |
    | [_NcDetailsModal opens]
    | [loadCommunications() -> empty]
    v

T2: Internal user clicks "Send to External"
    |
    | [SendToExternal() called]
    | [Token generated: xyz123]
    | [Email sent to contractor]
    | [Audit trail: "Sent to external"]
    v

T3: External user receives email, clicks link
    |
    | [GET /ExternalInspection?token=xyz123]
    | [Token validated -> NC data loaded]
    | [External view rendered]
    v

T4: External user sends message
    |
    | [POST /AddExternalMessage]
    | [isExternal: true]
    | [Message saved to communications[]]
    | [SignalR -> Internal user notified]
    v

T5: Internal user sees notification
    |
    | [Toast: "New message on NC"]
    | [Opens NC Details Modal]
    | [loadCommunications() shows all messages]
    v

T6: Internal user replies
    |
    | [AddCommunication(isExternal: false)]
    | [Message saved to communications[]]
    | [External user sees on next page load]
    v

T7: External user uploads file
    |
    | [POST /UploadExternalFile]
    | [File -> Azure Blob Storage]
    | [File ref added to NC.files[]]
    | [Status: Pending (1)]
    v

T8: External user submits root cause
    |
    | [POST /SubmitRootCause]
    | [Root cause saved to NC.rootCause]
    | [Internal users notified]
    | [Audit trail: "Root cause submitted"]
    v

T9: Internal user reviews & closes NC
    |
    | [CloseNc(comment)]
    | [Status -> "Closed"]
    | [Audit trail: "NC closed"]
    | [All parties notified]
    v

DONE
```

---

## 10. Frontend File Map

```
INTERNAL USER FILES:
====================

Views:
  Areas/App/Views/Inspections/
    Index.cshtml                          <- Inspection list
    ExecuteVisualChecklist.cshtml          <- Execute checklist
    _NcDetailsModal.cshtml                <- NC details modal view
    _GetInspectionChecklistModal.cshtml   <- View checklist modal

JavaScript:
  wwwroot/view-resources/.../Inspections/
    Index.js                              <- DataTable + actions
    ExecuteVisualChecklist.js             <- Checklist execution
    _NcDetailsModal.js                    <- NC modal logic
    NcDetails.js                          <- NC details page logic

EXTERNAL USER FILES:
====================

Views:
  Views/ExternalInspection/
    Index.cshtml                          <- Full external view

Controllers:
  Controllers/
    ExternalInspectionController.cs       <- Token validation + API

Models:
  Models/External/
    ExternalInspectionViewModel.cs        <- View model for external

SHARED BACKEND:
===============

Services:
  GRC.Application/Inpection/
    InspectionsAppService.cs              <- All NC business logic

Interfaces:
  GRC.Application.Shared/Inpection/
    IInspectionsAppService.cs             <- Service interface

DTOs:
  GRC.Application.Shared/Inpection/Dtos/
    InspectionChecklistJsonDto.cs         <- JSON structure DTOs
    InspectionOperationInputDtos.cs       <- Input DTOs for operations

Entity:
  GRC.Core/Inspection/
    Inspection.cs                         <- Main entity with JsonData
```

---

*Generated: February 24, 2026*
*Module: Inspection Communication System*
*Project: NextLevel GRC*
