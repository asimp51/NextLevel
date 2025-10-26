# KPI Entries Import Template - Clean & Simple

## What Changed

### ❌ OLD Template (Incorrect)
- Used KPI exporter which included ALL KPI fields
- Had unnecessary fields like Description, Metric, RAG thresholds, Organization Unit
- Confused users about what data to enter

### ✅ NEW Template (Correct)
- Only includes fields that exist in `KPIEntry` table
- Clean, minimal template with 2 worksheets
- Clear instructions explaining the difference between KPI Import and KPI Entry Import

## KPIEntry Table Structure

```csharp
public class KPIEntry : FullAuditedEntity, IMayHaveTenant
{
    public int? TenantId { get; set; }
    public virtual decimal? DataValue { get; set; }      // ✅ REQUIRED
    public virtual decimal? TargetValue { get; set; }    // ⚠️ OPTIONAL
    public virtual DateTime EntryDate { get; set; }      // ✅ REQUIRED
    public virtual string Frequency { get; set; }        // ⚠️ OPTIONAL
    public virtual int? KPIId { get; set; }              // ✅ REQUIRED (looked up from KPI Name)
}
```

## New Template Structure

### Sheet 1: KPI Entries Data
**Headers (Only 5 columns)**:
1. **KPI Name (*)** - Must match existing KPI exactly
2. **Entry Date (*)** - YYYY-MM-DD format
3. **Data Value (*)** - The actual measurement
4. **Target Value** - Optional override
5. **Frequency** - Optional text (Daily, Weekly, Monthly, etc.)

**Example Rows**:
| KPI Name | Entry Date | Data Value | Target Value | Frequency |
|----------|------------|------------|--------------|-----------|
| Revenue | 2025-01-01 | 95000 | 100000 | Monthly |
| Revenue | 2025-02-01 | 105000 | 100000 | Monthly |
| Customer Satisfaction | 2025-01-01 | 87 | 95 | Quarterly |

### Sheet 2: Instructions
Comprehensive instructions including:
- Required vs Optional fields
- What gets saved in the database
- Examples for different KPI types
- Important notes (case-sensitive KPI names, date format, etc.)
- Difference between KPI Import and KPI Entry Import
- Typical workflow
- Tips for bulk import

## Key Benefits

1. ✅ **Simple** - Only 5 columns instead of 10+
2. ✅ **Clear** - Users know exactly what data to enter
3. ✅ **Accurate** - Matches actual database schema
4. ✅ **Educational** - Instructions sheet explains everything
5. ✅ **Professional** - Styled headers and examples

## Comparison

### KPI Import Template (4 Worksheets)
- Sheet 1: KPI Data (12 columns) - Creates KPI definitions
- Sheet 2: Frequency Reference
- Sheet 3: Metric Reference
- Sheet 4: Instructions

**Purpose**: One-time setup of KPIs

### KPI Entries Import Template (2 Worksheets)
- Sheet 1: KPI Entries Data (5 columns) - Records measurements
- Sheet 2: Instructions

**Purpose**: Ongoing data collection

## What Users See

### When they download "KPI Import Template":
```
Sheet: "KPI Data"
Headers: KPI Name, Description, Frequency, Metric, Metric Name, Start Value,
         Target Value, RAG01, RAG02, RAG03, RAG04, Organization Unit

Example: "Revenue", "Monthly revenue tracking", "3", "2", "", "0",
         "100000", "60000", "75000", "90000", "100000", "Sales"
```

### When they download "KPI Entries Template":
```
Sheet: "KPI Entries Data"
Headers: KPI Name, Entry Date, Data Value, Target Value, Frequency

Example: "Revenue", "2025-01-01", "95000", "100000", "Monthly"
```

## Instructions Highlights

The instructions sheet explains:

1. **IMPORTANT**: KPIs must already exist before importing entries
2. **Required Fields**: KPI Name, Entry Date, Data Value
3. **Optional Fields**: Target Value, Frequency
4. **What Gets Saved**: Detailed explanation of database operations
5. **Examples**: Both monthly and quarterly KPI data
6. **Important Notes**: Case-sensitive matching, date format, update vs create
7. **Difference from KPI Import**: Clear explanation of the two import types
8. **Workflow**: Step-by-step process
9. **Tips**: Bulk import, historical data, multiple KPIs
10. **Upload**: How to import the filled template

## User Experience Flow

### Scenario: User wants to import revenue data for 3 months

**Before (Confusing)**:
1. Download template → See 12 columns
2. Wonder "Do I need to fill all of these?"
3. Wonder "What's RAG01-RAG04?"
4. Wonder "Why do I need Description and Metric?"
5. Confused about what data to enter

**After (Clear)**:
1. Download template → See 5 columns
2. Read instructions sheet
3. Understand: "Just KPI Name, Date, and Value"
4. Fill 3 rows with revenue data
5. Upload successfully

## Technical Implementation

```csharp
public async Task<FileDto> GetKPIEntriesImportTemplate()
{
    var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();

    // Sheet 1: Data with only 5 columns
    var dataSheet = workbook.CreateSheet("KPI Entries Data");
    // Add headers: KPI Name, Entry Date, Data Value, Target Value, Frequency
    // Add 3 example rows

    // Sheet 2: Comprehensive instructions
    var instructSheet = workbook.CreateSheet("Instructions");
    // Add detailed step-by-step instructions

    // Save to cache
    _tempFileCacheManager.SetFile(file.FileToken, fileBytes);

    return file;
}
```

## Status

✅ KPI Entries template simplified to 5 columns only
✅ Instructions sheet added with comprehensive guide
✅ Example rows show realistic data entry scenarios
✅ Matches actual KPIEntry database schema
✅ Clear distinction from KPI Import explained

## Next Steps

The template is now ready for use. Users will:
1. Download the clean 5-column template
2. Read the instructions sheet
3. Understand the difference between KPI Import and KPI Entry Import
4. Fill in their data correctly
5. Import successfully without confusion

Much better user experience! 🎉
