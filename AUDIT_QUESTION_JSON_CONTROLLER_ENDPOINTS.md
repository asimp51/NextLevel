# Audit Question JSON - Controller Endpoints Reference

## Overview
This document provides a complete reference for the 17 controller endpoints added to `InternalAuditPlansController.cs` for managing JSON-based audit questions.

**File**: `src/GRC.Web.Mvc/Areas/App/Controllers/InternalAuditPlansController.cs`
**Lines**: 1450-1770
**Date**: November 21, 2025

---

## 📋 Endpoint Summary

### File Operations (6 endpoints)
- 3 Upload endpoints (Question, Finding, Communication)
- 3 Delete endpoints (Hard delete from blob + JSON)

### Communication Operations (7 endpoints)
- Add, Edit, Delete, MarkAsRead, Approve, Reject, Get

### Finding Operations (4 endpoints)
- Add, Update, Delete, Get

---

## 🔧 File Upload Endpoints

### 1. UploadQuestionFile
**Route**: `POST /App/InternalAuditPlans/UploadQuestionFile`

**Parameters**:
```javascript
{
    file: IFormFile,
    checklistId: int,
    planId: int,
    questionGuid: string
}
```

**Response**:
```json
{
    "success": true,
    "data": {
        "fileGuid": "...",
        "filePath": "https://...",
        "fileName": "document.pdf",
        "fileExtension": ".pdf",
        "contentType": "application/pdf",
        "fileSize": 12345,
        "uploadedDate": "2025-11-21T10:00:00Z",
        "uploadedBy": 123,
        "uploadedByName": "John Doe"
    },
    "message": "Saved successfully"
}
```

**JavaScript Example**:
```javascript
var formData = new FormData();
formData.append('file', fileInput.files[0]);
formData.append('checklistId', checklistId);
formData.append('planId', planId);
formData.append('questionGuid', questionGuid);

$.ajax({
    url: abp.appPath + 'App/InternalAuditPlans/UploadQuestionFile',
    type: 'POST',
    data: formData,
    processData: false,
    contentType: false,
    success: function(result) {
        if (result.success) {
            // Add file to UI
            displayFile(result.data);
        }
    }
});
```

---

### 2. UploadFindingFile
**Route**: `POST /App/InternalAuditPlans/UploadFindingFile`

**Parameters**:
```javascript
{
    file: IFormFile,
    checklistId: int,
    planId: int,
    questionGuid: string,
    findingGuid: string  // Additional: which finding to attach to
}
```

**Response**: Same structure as UploadQuestionFile

---

### 3. UploadCommunicationFile
**Route**: `POST /App/InternalAuditPlans/UploadCommunicationFile`

**Parameters**:
```javascript
{
    file: IFormFile,
    checklistId: int,
    planId: int,
    questionGuid: string,
    chatGuid: string  // Additional: which message to attach to
}
```

**Response**: Same structure as UploadQuestionFile

---

## 🗑️ File Delete Endpoints

### 4. DeleteQuestionFile
**Route**: `POST /App/InternalAuditPlans/DeleteQuestionFile`

**Parameters**:
```javascript
{
    checklistId: int,
    questionGuid: string,
    fileGuid: string,
    filePath: string
}
```

**Response**:
```json
{
    "success": true,
    "message": "Successfully deleted"
}
```

**JavaScript Example**:
```javascript
$.ajax({
    url: abp.appPath + 'App/InternalAuditPlans/DeleteQuestionFile',
    type: 'POST',
    data: {
        checklistId: checklistId,
        questionGuid: questionGuid,
        fileGuid: fileGuid,
        filePath: filePath
    },
    success: function(result) {
        if (result.success) {
            // Remove file from UI
            $('#file-' + fileGuid).remove();
        }
    }
});
```

---

### 5. DeleteFindingFile
**Route**: `POST /App/InternalAuditPlans/DeleteFindingFile`

**Parameters**:
```javascript
{
    checklistId: int,
    questionGuid: string,
    findingGuid: string,
    fileGuid: string,
    filePath: string
}
```

**Response**: Same structure as DeleteQuestionFile

---

### 6. DeleteCommunicationFile
**Route**: `POST /App/InternalAuditPlans/DeleteCommunicationFile`

**Parameters**:
```javascript
{
    checklistId: int,
    questionGuid: string,
    chatGuid: string,
    fileGuid: string,
    filePath: string
}
```

**Response**: Same structure as DeleteQuestionFile

---

## 💬 Communication Endpoints

### 7. AddCommunication
**Route**: `POST /App/InternalAuditPlans/AddCommunication`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "receiverId": 456,  // null for broadcast
    "message": "Please review this question",
    "files": [/* IFormFile array - optional */]
}
```

**Response**:
```json
{
    "success": true,
    "data": {
        "chatGuid": "xyz-789",
        "senderId": 123,
        "senderName": "John Doe",
        "receiverId": 456,
        "receiverName": "Jane Smith",
        "message": "Please review this question",
        "isRead": false,
        "isApproved": null,
        "isRejected": null,
        "createdDate": "2025-11-21T10:00:00Z",
        "isEdited": false,
        "editedDate": null,
        "files": [...]
    },
    "message": "Saved successfully"
}
```

**JavaScript Example**:
```javascript
$.ajax({
    url: abp.appPath + 'App/InternalAuditPlans/AddCommunication',
    type: 'POST',
    contentType: 'application/json',
    data: JSON.stringify({
        internalAuditPlanChecklistId: checklistId,
        questionGuid: questionGuid,
        receiverId: selectedUserId || null,  // null for broadcast
        message: messageText,
        files: []  // Handle files separately with UploadCommunicationFile
    }),
    success: function(result) {
        if (result.success) {
            // Add message to chat UI
            displayMessage(result.data);
        }
    }
});
```

---

### 8. EditCommunication
**Route**: `POST /App/InternalAuditPlans/EditCommunication`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "chatGuid": "xyz-789",
    "message": "Updated message text"
}
```

**Response**:
```json
{
    "success": true,
    "message": "Saved successfully"
}
```

**Note**: Sets `isEdited = true` and `editedDate = now()` automatically

---

### 9. DeleteCommunication
**Route**: `POST /App/InternalAuditPlans/DeleteCommunication`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "chatGuid": "xyz-789"
}
```

**Response**:
```json
{
    "success": true,
    "message": "Successfully deleted"
}
```

**Note**: Hard deletes all attached files from blob storage

---

### 10. MarkCommunicationAsRead
**Route**: `POST /App/InternalAuditPlans/MarkCommunicationAsRead`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "chatGuid": "xyz-789"
}
```

**Response**:
```json
{
    "success": true,
    "message": "Saved successfully"
}
```

**Use Case**: Call when receiver opens/views the message

---

### 11. ApproveCommunication
**Route**: `POST /App/InternalAuditPlans/ApproveCommunication`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "chatGuid": "xyz-789"
}
```

**Response**:
```json
{
    "success": true,
    "message": "Approved successfully"
}
```

**Use Case**: Receiver approves the request/question

---

### 12. RejectCommunication
**Route**: `POST /App/InternalAuditPlans/RejectCommunication`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "chatGuid": "xyz-789"
}
```

**Response**:
```json
{
    "success": true,
    "message": "Rejected successfully"
}
```

**Use Case**: Receiver rejects the request/question

---

### 13. GetCommunications
**Route**: `GET /App/InternalAuditPlans/GetCommunications`

**Parameters** (query string):
```
?checklistId=123&questionGuid=abc-123
```

**Response**:
```json
{
    "success": true,
    "data": [
        {
            "chatGuid": "xyz-789",
            "senderId": 123,
            "senderName": "John Doe",
            "receiverId": 456,
            "receiverName": "Jane Smith",
            "message": "Please review",
            "isRead": true,
            "isApproved": true,
            "isRejected": false,
            "createdDate": "2025-11-21T10:00:00Z",
            "isEdited": false,
            "files": [...]
        }
    ]
}
```

**JavaScript Example**:
```javascript
$.ajax({
    url: abp.appPath + 'App/InternalAuditPlans/GetCommunications',
    type: 'GET',
    data: {
        checklistId: checklistId,
        questionGuid: questionGuid
    },
    success: function(result) {
        if (result.success) {
            // Display all messages
            result.data.forEach(function(msg) {
                displayMessage(msg);
            });
        }
    }
});
```

---

## 🔍 Finding Endpoints

### 14. AddFinding
**Route**: `POST /App/InternalAuditPlans/AddFinding`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "standard": 1,
    "requirement": "ISO 9001:2015 Clause 8.5",
    "finding": "Process documentation is incomplete",
    "evidence": "Reviewed process docs, found 3 missing procedures",
    "classification": 1,  // 1=Major NC, 2=Minor NC, 4=To be determined
    "files": [/* IFormFile array - optional */]
}
```

**Response**:
```json
{
    "success": true,
    "data": {
        "findingGuid": "find-123",
        "standard": 1,
        "requirement": "ISO 9001:2015 Clause 8.5",
        "finding": "Process documentation is incomplete",
        "evidence": "Reviewed process docs, found 3 missing procedures",
        "classification": 1,
        "statusId": 1,
        "statusName": "Open",
        "createdDate": "2025-11-21T10:00:00Z",
        "createdUserId": 123,
        "createdByName": "John Doe",
        "lastModifiedDate": null,
        "lastModifiedUserId": null,
        "lastModifiedByName": null,
        "files": [...]
    },
    "message": "Saved successfully"
}
```

**JavaScript Example**:
```javascript
$.ajax({
    url: abp.appPath + 'App/InternalAuditPlans/AddFinding',
    type: 'POST',
    contentType: 'application/json',
    data: JSON.stringify({
        internalAuditPlanChecklistId: checklistId,
        questionGuid: questionGuid,
        standard: standardId,
        requirement: requirementText,
        finding: findingText,
        evidence: evidenceText,
        classification: classificationId,
        files: []  // Handle files separately with UploadFindingFile
    }),
    success: function(result) {
        if (result.success) {
            // Add finding to UI
            displayFinding(result.data);
        }
    }
});
```

---

### 15. UpdateFinding
**Route**: `POST /App/InternalAuditPlans/UpdateFinding`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "findingGuid": "find-123",
    "standard": 1,
    "requirement": "Updated requirement",
    "finding": "Updated finding",
    "evidence": "Updated evidence",
    "classification": 2,
    "statusId": 2  // Optional: update status
}
```

**Response**:
```json
{
    "success": true,
    "message": "Saved successfully"
}
```

**Note**: Updates `lastModifiedDate` and `lastModifiedUserId` automatically

---

### 16. DeleteFinding
**Route**: `POST /App/InternalAuditPlans/DeleteFinding`

**Parameters** (JSON body):
```json
{
    "internalAuditPlanChecklistId": 123,
    "questionGuid": "abc-123",
    "findingGuid": "find-123"
}
```

**Response**:
```json
{
    "success": true,
    "message": "Successfully deleted"
}
```

**Note**: Hard deletes all attached files from blob storage

---

### 17. GetFindings
**Route**: `GET /App/InternalAuditPlans/GetFindings`

**Parameters** (query string):
```
?checklistId=123&questionGuid=abc-123
```

**Response**:
```json
{
    "success": true,
    "data": [
        {
            "findingGuid": "find-123",
            "standard": 1,
            "requirement": "ISO 9001:2015 Clause 8.5",
            "finding": "Process documentation is incomplete",
            "evidence": "Reviewed process docs",
            "classification": 1,
            "statusId": 1,
            "statusName": "Open",
            "createdDate": "2025-11-21T10:00:00Z",
            "createdByName": "John Doe",
            "lastModifiedDate": "2025-11-21T11:00:00Z",
            "lastModifiedByName": "Jane Smith",
            "files": [...]
        }
    ]
}
```

**JavaScript Example**:
```javascript
$.ajax({
    url: abp.appPath + 'App/InternalAuditPlans/GetFindings',
    type: 'GET',
    data: {
        checklistId: checklistId,
        questionGuid: questionGuid
    },
    success: function(result) {
        if (result.success) {
            // Display all findings
            result.data.forEach(function(finding) {
                displayFinding(finding);
            });
        }
    }
});
```

---

## 🎯 Common Patterns

### Error Handling
All endpoints return the same error structure:
```json
{
    "success": false,
    "message": "Error description"
}
```

Always check `result.success` before processing data:
```javascript
if (result.success) {
    // Process result.data
} else {
    // Show error: result.message
    abp.message.error(result.message);
}
```

---

### File Upload Pattern
1. Create the parent object (Communication, Finding) first
2. Get the generated GUID (chatGuid, findingGuid)
3. Upload files separately using the Upload endpoint
4. Refresh the parent object to show files

Example:
```javascript
// Step 1: Add communication
var chatGuid = null;
await $.ajax({
    url: '...AddCommunication',
    data: {...},
    success: function(result) {
        chatGuid = result.data.chatGuid;
    }
});

// Step 2: Upload file
var formData = new FormData();
formData.append('file', fileInput.files[0]);
formData.append('chatGuid', chatGuid);
// ... other params

await $.ajax({
    url: '...UploadCommunicationFile',
    data: formData,
    processData: false,
    contentType: false
});

// Step 3: Reload to show file
await loadCommunications();
```

---

### Authentication
All endpoints are protected by `[AbpAuthorize(AppPermissions.Pages_InternalAuditPlans)]` permission.

Users must have Internal Audit Plans permission to access any of these endpoints.

---

## 📝 Frontend Integration Checklist

### For Each Question:

#### File Upload UI
- [ ] File upload button with drag-and-drop
- [ ] File list with delete buttons
- [ ] Show file metadata (name, size, uploaded by, date)
- [ ] Support multiple files

#### Communication Panel
- [ ] Chat message list (scrollable)
- [ ] Send message form with user picker
- [ ] Broadcast option (null receiver)
- [ ] File attachments in messages
- [ ] Read/Unread indicators
- [ ] Approve/Reject buttons (for receivers only)
- [ ] Edit message (shows "Edited" badge)
- [ ] Delete message confirmation

#### Finding Management
- [ ] "Add Finding" button/modal
- [ ] Finding list with status badges
- [ ] Edit finding modal
- [ ] Delete finding confirmation
- [ ] File attachments per finding
- [ ] Audit trail display (Created by X on Y, Modified by A on B)
- [ ] Classification dropdown (Major NC, Minor NC, TBD)
- [ ] Status dropdown (Open, In Progress, Closed)

---

## 🔒 Security Considerations

1. **File Upload Validation** (TODO):
   - Add file type whitelist (e.g., pdf, doc, xls, jpg, png)
   - Add file size limits (e.g., 10MB per file)
   - Add virus scanning

2. **Access Control** (TODO):
   - Verify user is assigned to audit before allowing operations
   - Check if user is auditor/auditee
   - Audit log all file operations

3. **Input Validation** (TODO):
   - Sanitize message input (prevent XSS)
   - Validate GUIDs format
   - Validate required fields

---

## 📚 Related Documentation

- **Implementation Guide**: `AUDIT_QUESTION_JSON_IMPLEMENTATION_SUMMARY.md`
- **Quick Start**: `AUDIT_QUESTION_JSON_QUICK_START.md`
- **Project Conventions**: `CLAUDE.md`

---

**Document Version**: 1.0
**Date**: November 21, 2025
**Status**: Controller endpoints complete, frontend UI pending
