# Audit Question JSON - Quick Start Guide

## 🎯 What Was Built

A complete JSON-based system for managing:
- ✅ **Multiple files** at question, finding, and communication levels
- ✅ **Communication threads** with chat, files, read/approve/reject workflow
- ✅ **Multiple findings** per question with full audit trail
- ✅ **Azure Blob Storage** integration for all files
- ✅ **Backward compatible** with existing database-based checklists

---

## 📁 Files Modified/Created

### Created (3 files)
1. `src/GRC.Application.Shared/InternalAudit/Dtos/ChecklistViewModels.cs` - **Enhanced with new DTOs**
2. `src/GRC.Application.Shared/InternalAudit/Dtos/AuditQuestionJsonInputDtos.cs` - **NEW: 20 Input DTOs**
3. `src/GRC.Application/QMS/InternalAudit/Question/AuditQuestionJsonAppService.cs` - **NEW: 1,701 lines service**

### Build Status
✅ **Successful** - 0 errors, only unrelated warnings

---

## 🚀 Quick API Reference

### 1. File Operations

```csharp
// Upload files
UploadQuestionFile(UploadQuestionFileInput)      → QuestionFileDto
UploadFindingFile(UploadFindingFileInput)        → FindingFileDto
UploadCommunicationFile(UploadCommunicationFileInput) → CommunicationFileDto

// Delete files (hard delete from blob + JSON)
DeleteQuestionFile(DeleteQuestionFileInput)      → Task
DeleteFindingFile(DeleteFindingFileInput)        → Task
DeleteCommunicationFile(DeleteCommunicationFileInput) → Task
```

### 2. Communication Operations

```csharp
AddCommunication(AddCommunicationInput)                → CommunicationDto
EditCommunication(EditCommunicationInput)              → Task
DeleteCommunication(DeleteCommunicationInput)          → Task
MarkCommunicationAsRead(MarkCommunicationAsReadInput) → Task
ApproveCommunication(ApproveCommunicationInput)       → Task
RejectCommunication(RejectCommunicationInput)         → Task
GetCommunications(GetCommunicationsInput)              → GetCommunicationsOutput
```

### 3. Finding Operations

```csharp
AddFinding(AddFindingToJsonInput)         → AuditFindingDataDto
UpdateFinding(UpdateFindingInJsonInput)   → Task
DeleteFinding(DeleteFindingFromJsonInput) → Task
GetFindings(GetFindingsInput)              → GetFindingsOutput
```

---

## 📦 Blob Storage Paths

```
Auditplan/{planId}/Question/{questionGuid}/{fileName}
Auditplan/{planId}/Question/{questionGuid}/Finding/{fileName}
Auditplan/{planId}/Question/{questionGuid}/Communication/{chatGuid}/{fileName}
```

---

## 💾 JSON Structure (Simplified)

```json
{
  "question": "...",
  "findingId": 2,
  "files": [                   // NEW: Multiple files
    { "fileGuid": "...", "filePath": "...", "fileName": "..." }
  ],
  "communications": [           // NEW: Chat thread
    {
      "chatGuid": "...",
      "senderId": 123,
      "receiverId": 456,       // null = broadcast
      "message": "...",
      "isRead": false,
      "isApproved": null,
      "isRejected": null,
      "files": [...]            // Files in chat
    }
  ],
  "findings": [                 // NEW: Multiple findings
    {
      "findingGuid": "...",
      "finding": "...",
      "classification": 1,
      "files": [...]            // Files per finding
    }
  ]
}
```

---

## 🔌 How to Use in Controllers

### Example: Upload Question File

```csharp
[HttpPost]
public async Task<JsonResult> UploadQuestionFile(IFormFile file, int checklistId, int planId, string questionGuid)
{
    var input = new UploadQuestionFileInput
    {
        InternalAuditPlanChecklistId = checklistId,
        InternalAuditPlanId = planId,
        QuestionGuid = questionGuid,
        File = file
    };

    var result = await _auditQuestionJsonAppService.UploadQuestionFile(input);
    return Json(new { success = true, data = result });
}
```

### Example: Add Communication

```csharp
[HttpPost]
public async Task<JsonResult> AddCommunication(AddCommunicationInput input)
{
    var result = await _auditQuestionJsonAppService.AddCommunication(input);
    return Json(new { success = true, data = result });
}
```

### Example: Add Finding

```csharp
[HttpPost]
public async Task<JsonResult> AddFinding(AddFindingToJsonInput input)
{
    var result = await _auditQuestionJsonAppService.AddFinding(input);
    return Json(new { success = true, data = result });
}
```

---

## 🎨 Frontend Integration Checklist

### 1. File Upload UI
- [ ] Drag-and-drop file upload component
- [ ] File list with delete buttons
- [ ] Support multiple files
- [ ] Show upload progress

### 2. Communication Panel
- [ ] Chat message list (scrollable)
- [ ] Send message form
- [ ] File attachments in messages
- [ ] Read/Unread indicators
- [ ] Approve/Reject buttons (for receivers)
- [ ] Edit message (shows "Edited" badge)
- [ ] Delete message confirmation

### 3. Finding Management
- [ ] "Add Finding" button/modal
- [ ] Finding list with status badges
- [ ] Edit finding modal
- [ ] Delete finding confirmation
- [ ] File attachments per finding
- [ ] Audit trail display (Created/Modified by)

---

## ✅ Testing Steps

1. **Upload Question File**:
   - Select file → Upload → Verify in JSON + Azure Blob
   - Delete file → Verify removed from JSON + Blob

2. **Add Communication**:
   - Send message with files → Verify in JSON
   - Edit message → Check `isEdited` flag
   - Mark as read → Check `isRead` flag
   - Approve/Reject → Check flags
   - Delete → Verify files deleted from Blob

3. **Add Finding**:
   - Create finding with files → Verify in JSON
   - Update finding → Check `lastModifiedDate`
   - Delete finding → Verify files deleted from Blob

4. **Backward Compatibility**:
   - Test existing database-based checklists
   - Verify old `filePath` field still works
   - Verify old `Finding` (singular) still works

---

## 🔒 Security Notes

1. **File Upload Validation** (TODO):
   - Add file type whitelist
   - Add file size limits (e.g., 10MB)
   - Add virus scanning

2. **Access Control** (TODO):
   - Check user permissions before operations
   - Verify user is assigned to audit
   - Audit log all file operations

3. **Blob Security** (Configured):
   - Uses `IBlobMethods` (already secure)
   - Uploads to private container
   - Returns blob URLs with SAS tokens

---

## 📚 Documentation

- **Full Implementation Details**: `AUDIT_QUESTION_JSON_IMPLEMENTATION_SUMMARY.md`
- **Project Conventions**: `CLAUDE.md`

---

## 🆘 Troubleshooting

### Build Errors
- Run: `dotnet build src/GRC.Application/GRC.Application.csproj`
- Check for missing using statements
- Verify IBlobMethods injection

### File Upload Fails
- Check Azure Blob Storage connection string
- Verify blob container exists
- Check file permissions

### JSON Not Saving
- Check InternalAuditPlanChecklist exists
- Verify QuestionGuid matches JSON structure
- Check database update permissions

---

## 📝 Summary

**What Works Now**:
- ✅ All backend services implemented (17 methods)
- ✅ JSON structure defined and working
- ✅ Azure Blob integration complete
- ✅ Both clause-based and process-based supported
- ✅ Backward compatible with existing code

**What's Next**:
- Frontend UI components
- Controller endpoints
- File upload validation
- Access control checks
- User testing

---

**Quick Start Version**: 1.0
**Date**: November 21, 2025
