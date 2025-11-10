# Checklist Excel File Format Specification

**Version**: 1.0
**Date**: November 9, 2025
**Module**: Internal Audit - Checklist Management

---

## Overview

This document defines the expected format for Excel checklist files that can be uploaded through the **ChecklistDetails** module.

---

## File Requirements

### Supported Formats
- **.xls** - Excel 97-2003 format (HSSF Workbook)
- **.xlsx** - Excel 2007+ format (XSSF Workbook)

### File Constraints
- **Maximum Size**: 10 MB
- **Sheets**: Only the **first sheet** is processed
- **Encoding**: Standard Excel encoding (handled by NPOI library)

### MIME Types (for security validation)
- `application/vnd.ms-excel` (.xls files)
- `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` (.xlsx files)

---

## Column Structure

### Fixed Columns (0-5)

| Column Index | Column Name (Suggested) | Data Type | Mapped To Entity | Required | Notes |
|--------------|-------------------------|-----------|------------------|----------|-------|
| 0 | ID / Reference | Text | *(Not processed)* | No | Reserved for future use |
| 1 | Category / Type | Text | *(Not processed)* | No | Reserved for future use |
| 2 | **Main Clause Title** | Text | `ChecklistMaster.MainClauseTitle` | **Yes** | Primary clause identifier |
| 3 | **Sub Clause** | Text | `ChecklistSubClause.SubClause` | **Yes** | Sub-clause identifier |
| 4 | **Question** | Text | `ChecklistQuestion.Question` | **Yes** | The audit question |
| 5 | Notes / Reference | Text | *(Not processed)* | No | Reserved for future use |

### Dynamic Columns (6+)

| Column Index | Column Name | Data Type | Mapped To Entity | Auto-Created |
|--------------|-------------|-----------|------------------|--------------|
| 6+ | **Organization Process Names** | Text (Header) | `OrganizationProcess.OrganizationProcessName` | **Yes** |

**Behavior**:
- Column headers (Row 0) in positions 6+ become **OrganizationProcess** names
- If an OrganizationProcess with that name doesn't exist, it will be **auto-created**
- If it already exists, the existing record will be **referenced**
- Multi-tenant: Processes created under the **current tenant** (`AbpSession.TenantId`)

---

## Row Structure

### Header Row (Row 0)
- **Required**: Yes
- **Purpose**: Defines column names
- **Processing**:
  - Columns 0-5: Column labels (not used for data mapping)
  - Columns 6+: OrganizationProcess names (used to create/match entities)

### Data Rows (Row 1+)
- **Required**: At least one data row
- **Purpose**: Contains checklist data
- **Processing**:
  - Each row represents a potential question
  - Rows are grouped by Main Clause and Sub Clause
  - Blank rows are automatically **skipped**
  - Missing cells are treated as **blank** (NPOI `MissingCellPolicy.CREATE_NULL_AS_BLANK`)

---

## Data Hierarchy

The Excel data is transformed into this entity hierarchy:

```
ChecklistDetail (from filename and user input)
└── ChecklistMaster (grouped by Column 2 - Main Clause Title)
    └── ChecklistSubClause (grouped by Column 3 - Sub Clause)
        └── ChecklistQuestion (each row with Column 4 - Question)
            └── ChecklistQuestionOrganizationProcess (for each "X" in columns 6+)
```

### Example Transformation

**Excel Row**:
```
| | | ISO 9001:2015 | 4.1 Context | Is organizational context documented? | | X | X | |
```

**Creates**:
- `ChecklistMaster`: Main Clause Title = "ISO 9001:2015"
- `ChecklistSubClause`: Sub Clause = "4.1 Context"
- `ChecklistQuestion`: Question = "Is organizational context documented?"
- `ChecklistQuestionOrganizationProcess` (2 records):
  - OrganizationProcessId = Finance (from column 6)
  - OrganizationProcessId = HR (from column 7)

---

## Sample Excel File

### Example Layout

| Col 0 | Col 1 | Main Clause Title | Sub Clause | Question | Col 5 | Finance | HR | Operations | Quality |
|-------|-------|-------------------|------------|----------|-------|---------|----|-----------|---------|
| | | ISO 9001:2015 | 4.1 | Is organizational context documented? | | X | | | |
| | | ISO 9001:2015 | 4.2 | Are stakeholders and their requirements identified? | | X | X | | |
| | | ISO 9001:2015 | 5.1 | Does leadership demonstrate commitment to QMS? | | | X | X | |
| | | ISO 9001:2015 | 5.2 | Is the quality policy established and communicated? | | | | | X |
| | | ISO 14001:2015 | 4.1 | Is organizational context for environmental management defined? | | | | X | |

### Resulting Entities

**ChecklistDetail**:
- ChecklistName: (from user input on upload)
- Description: (from user input on upload)
- FilePath: "SampleChecklistsMaster.xlsx"

**ChecklistMasters** (2 created):
1. Main Clause Title: "ISO 9001:2015"
2. Main Clause Title: "ISO 14001:2015"

**ChecklistSubClauses** (5 created):
1. Sub Clause: "4.1" (under ISO 9001)
2. Sub Clause: "4.2" (under ISO 9001)
3. Sub Clause: "5.1" (under ISO 9001)
4. Sub Clause: "5.2" (under ISO 9001)
5. Sub Clause: "4.1" (under ISO 14001)

**ChecklistQuestions** (5 created):
- One for each row

**OrganizationProcesses** (4 created):
1. Finance
2. HR
3. Operations
4. Quality

**ChecklistQuestionOrganizationProcess** (5 mappings created):
- Row 1: Question 1 → Finance
- Row 2: Question 2 → Finance, HR
- Row 3: Question 3 → HR, Operations
- Row 4: Question 4 → Quality
- Row 5: Question 5 → Operations

---

## Processing Rules

### 1. Sheet Selection
- Only the **first sheet** (index 0) is processed
- All other sheets are ignored

### 2. Cell Reading
- Uses NPOI library for Excel parsing
- Missing cells policy: `MissingCellPolicy.CREATE_NULL_AS_BLANK`
- Empty cells are treated as empty strings

### 3. Row Processing
- **Blank rows**: Skipped (all cells are `CellType.Blank`)
- **Partial rows**: Processed (missing cells created as blank)
- **Row limit**: Last row num from Excel file (`sheet.LastRowNum`)

### 4. Column Processing
- **Columns 0-5**: Processed for checklist structure
- **Columns 6+**: Processed for OrganizationProcess mapping
- **Empty columns**: Skipped (header cell is null or whitespace)

### 5. Data Validation
- No server-side validation of cell content (yet)
- All data stored as-is from Excel
- Empty required fields (columns 2-4) may cause issues

### 6. Duplicate Handling
- **Main Clause**: Multiple rows with same Main Clause → single ChecklistMaster
- **Sub Clause**: Multiple rows with same Sub Clause under same Main Clause → single ChecklistSubClause
- **OrganizationProcess**: Existing process name → references existing entity
- **Questions**: Each row creates a new question (no duplicate checking)

---

## HTML Table Generation

After parsing, the Excel data is converted to an HTML table for preview/editing:

### Table Structure
```html
<table id='checklist' class='table m-0 table-responsive-sm table-striped table-bordered table-hover'>
  <thead>
    <tr>
      <th id='j-0'>Column 0</th>
      <th id='j-1'>Column 1</th>
      <th id='j-2'>Main Clause Title</th>
      <th id='j-3'>Sub Clause</th>
      <th id='j-4'>Question</th>
      <th id='j-5'>Column 5</th>
      <th id='j-6' data-id='123'>Finance</th> <!-- OrganizationProcess.Id = 123 -->
      <th id='j-7' data-id='124'>HR</th>
    </tr>
  </thead>
  <tbody>
    <tr id='tr-1'>
      <td id='td-0' contenteditable='true'></td>
      <td id='td-1' contenteditable='true'></td>
      <td id='td-2' contenteditable='true'>ISO 9001:2015</td>
      <td id='td-3' contenteditable='true'>4.1</td>
      <td id='td-4' contenteditable='true'>Is organizational context documented?</td>
      <td id='td-5' contenteditable='true'></td>
      <td id='td-6' contenteditable='true'>X</td>
      <td id='td-7' contenteditable='true'></td>
    </tr>
    <!-- More rows... -->
  </tbody>
</table>
```

### Key Attributes
- `id='j-{column}'` on `<th>`: Column identifier
- `data-id='{OrganizationProcessId}'` on `<th>`: For columns 6+, stores the database ID
- `id='tr-{row}'` on `<tr>`: Row identifier
- `id='td-{column}'` on `<td>`: Cell identifier
- `contenteditable='true'`: All cells are editable in the preview

### Storage
- HTML table stored in `TempData["checklistDetail"]` as JSON-serialized string
- Filename stored in `TempData["FilePath"]` as JSON-serialized string
- User redirected to `/App/ChecklistDetails/CreateOrEdit/`
- CreateOrEdit view deserializes TempData and displays the table

---

## Common Issues & Solutions

### Issue 1: "OrganizationProcess already exists"
**Cause**: Multiple columns with the same header name
**Solution**: Ensure column headers are unique

### Issue 2: "Missing required data"
**Cause**: Columns 2, 3, or 4 are empty
**Solution**: Fill in Main Clause Title, Sub Clause, and Question for each row

### Issue 3: "File not uploading"
**Cause**: File size > 10MB, or wrong file type
**Solution**: Compress Excel file or split into multiple files

### Issue 4: "Data not appearing"
**Cause**: Only first sheet is processed
**Solution**: Move all data to the first sheet

### Issue 5: "Blank rows appearing"
**Cause**: Rows with formatting but no data
**Solution**: Delete completely blank rows in Excel before upload

---

## Best Practices

### 1. Excel File Preparation
- ✅ Use first sheet only
- ✅ Include descriptive column headers
- ✅ Fill in all required columns (2, 3, 4)
- ✅ Remove completely blank rows
- ✅ Keep file size under 10MB
- ✅ Use standard Excel format (.xls or .xlsx)

### 2. Data Entry
- ✅ Be consistent with Main Clause and Sub Clause naming
- ✅ Use clear, concise questions
- ✅ Mark applicable processes with "X" or "x"
- ✅ Leave non-applicable process cells empty

### 3. OrganizationProcess Naming
- ✅ Use consistent names across checklists
- ✅ Avoid special characters in process names
- ✅ Use descriptive names (e.g., "Finance Department" not "FD")

### 4. File Naming
- ✅ Use descriptive filenames
- ✅ Avoid special characters in filename
- ✅ Include version or date if applicable (e.g., "ISO9001_Checklist_2025.xlsx")

---

## Sample File Location

A sample checklist file is available at:

**Path**: `/wwwroot/Common/assets/SampleFiles/SampleChecklistsMaster.xlsx`

**Download URL**: `{YourDomain}/Common/assets/SampleFiles/SampleChecklistsMaster.xlsx`

This file demonstrates the correct format and can be used as a template.

---

## Technical Implementation

### Backend Processing
- **Controller**: `ChecklistDetailsController.UploadExcelFile()` (line 457)
- **Library**: NPOI (HSSFWorkbook for .xls, XSSFWorkbook for .xlsx)
- **Storage**: Azure Blob Storage via `_checklistDetailsAppService.UploadDocument()`
- **State**: TempData with JSON serialization

### Database Tables
- `ChecklistDetails` - Main checklist record
- `ChecklistMasters` - Main clause records
- `ChecklistSubClauses` - Sub clause records
- `ChecklistQuestions` - Question records
- `OrganizationProcesses` - Organization process records
- `ChecklistQuestionOrganizationProcesses` - Question-to-process mapping

### Multi-Tenancy
All created entities are assigned to the current tenant:
```csharp
if (AbpSession.TenantId != null)
{
    entity.TenantId = (int?)AbpSession.TenantId;
}
```

---

## Version History

| Version | Date | Changes | Author |
|---------|------|---------|--------|
| 1.0 | Nov 9, 2025 | Initial specification based on code analysis | Claude |

---

## Related Documentation

- **Implementation Guide**: `CHECKLIST_EXCEL_UPLOAD_FIXES.md`
- **Original Analysis**: `CHECKLIST_EXCEL_UPLOAD_ANALYSIS.md`
- **Quick Summary**: `CHECKLIST_UPLOAD_QUICK_FIXES_SUMMARY.md`
- **Main Documentation**: `CLAUDE.md` - Audit Module section

---

**Questions or Issues?**

For questions about the Excel format or upload process, refer to:
1. This specification document
2. The sample file in `/wwwroot/Common/assets/SampleFiles/`
3. The comprehensive analysis in `CHECKLIST_EXCEL_UPLOAD_ANALYSIS.md`
