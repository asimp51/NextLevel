# Document Vault - Module/Department/File Structure Implementation

**Implementation Date**: November 2, 2025
**Structure**: Module → Department/OrganizationUnit → Files
**Status**: 📋 Implementation Guide

---

## Desired Structure

```
File Explorer (Root)
├── Document Management (Module 6)
│   ├── Finance Department
│   │   ├── Budget_2025.pdf
│   │   └── Financial_Report.xlsx
│   ├── HR Department
│   │   └── Employee_Policy.docx
│   └── IT Department
│       └── IT_Procedures.pdf
├── Risk Management (Module 9)
│   ├── Finance Department
│   │   └── Risk_Assessment.pdf
│   └── Operations Department
│       └── Risk_Matrix.xlsx
├── Incident Management (Module 7)
│   └── Safety Department
│       ├── Incident_Report_001.pdf
│       └── Investigation_Summary.docx
└── Management Of Change (Module 13)
    └── Engineering Department
        └── Change_Request.pdf
```

---

## Implementation Steps

### Step 1: Create/Update Stored Procedure

**File**: Create in your database

**Stored Procedure Name**: `GetOrganizationUnitsFoldersWithModules`

```sql
CREATE OR ALTER PROCEDURE [dbo].[GetOrganizationUnitsFoldersWithModules]
    @Id NVARCHAR(MAX),  -- Comma-separated Organization Unit IDs
    @TenantId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Temporary table to hold Organization Unit IDs
    CREATE TABLE #OrgUnits (OrgUnitId BIGINT);

    -- Split comma-separated IDs and insert into temp table
    INSERT INTO #OrgUnits (OrgUnitId)
    SELECT CAST(value AS BIGINT)
    FROM STRING_SPLIT(@Id, ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    -- Get hierarchical structure: Modules → Departments → Files
    WITH OrganizationUnitHierarchy AS (
        -- Get base organization units
        SELECT
            ou.Id,
            ou.ParentId,
            ou.DisplayName AS name,
            CAST(ou.DisplayName AS NVARCHAR(MAX)) AS Hierarchy,
            0 AS Level
        FROM AbpOrganizationUnits ou
        WHERE ou.TenantId = @TenantId
          AND ou.Id IN (SELECT OrgUnitId FROM #OrgUnits)

        UNION ALL

        -- Get parent hierarchy
        SELECT
            parent.Id,
            parent.ParentId,
            parent.DisplayName,
            CAST(parent.DisplayName + '\' + child.Hierarchy AS NVARCHAR(MAX)),
            child.Level + 1
        FROM AbpOrganizationUnits parent
        INNER JOIN OrganizationUnitHierarchy child ON parent.Id = child.ParentId
        WHERE parent.TenantId = @TenantId
    )
    SELECT DISTINCT
        -- Module Information
        CASE
            WHEN pf.ModuleId IS NOT NULL THEN CAST(pf.ModuleId AS NVARCHAR(50))
            ELSE NULL
        END AS moduleId,
        CASE pf.ModuleId
            WHEN 1 THEN 'Management Review'
            WHEN 2 THEN 'Objective'
            WHEN 3 THEN 'Key Result'
            WHEN 4 THEN 'Project'
            WHEN 5 THEN 'Checklist'
            WHEN 6 THEN 'Document Management'
            WHEN 7 THEN 'Incident'
            WHEN 8 THEN 'Internal Audit'
            WHEN 9 THEN 'Risk'
            WHEN 10 THEN 'Task'
            WHEN 11 THEN 'Parent Risk'
            WHEN 12 THEN 'Corrective Action'
            WHEN 13 THEN 'Management Of Change'
            WHEN 14 THEN 'Form Builder'
            WHEN 15 THEN 'BC Plan'
            ELSE NULL
        END AS moduleName,

        -- Department Information
        CAST(ou.Id AS NVARCHAR(50)) AS id,
        CASE
            WHEN ou.ParentId IS NULL THEN CAST(pf.ModuleId AS NVARCHAR(50))
            ELSE CAST(ou.ParentId AS NVARCHAR(50))
        END AS parentId,
        ou.name,
        ouh.Hierarchy,

        -- File Information
        pf.Id AS fileid,
        pf.FileName AS filename,
        pf.FileExtension AS type,
        pf.FileSize AS size,
        pf.CreationTime AS dateCreated,
        pf.LastModificationTime AS dateModified
    FROM OrganizationUnitHierarchy ouh
    INNER JOIN AbpOrganizationUnits ou ON ou.Id = ouh.Id
    LEFT JOIN ProjectFiles pf ON pf.OrganizationUnitId = ou.Id
        AND pf.TenantId = @TenantId
        AND pf.IsDeleted = 0
        AND pf.CurrentFile = 1
    WHERE ou.TenantId = @TenantId
    ORDER BY moduleId, ouh.Level, ou.name, pf.FileName;

    -- Cleanup
    DROP TABLE #OrgUnits;
END
GO
```

---

### Step 2: Update AppService Method

**File**: `src/GRC.Application/DocumentControl/DocumentManagementsAppService.cs`

**Replace the entire `GetOrganizationFolders()` method** (lines 726-845):

```csharp
public async Task<List<FileData>> GetOrganizationFolders()
{
    var claims = _httpContextAccessor.HttpContext.User.Claims;

    // Extract claims for Application_OrganizationUnits (array of numbers)
    var organizationUnitsClaims = claims
        .Where(c => c.Type == "Application_OrganizationUnits")
        .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
        .SelectMany(c => c);

    // Extract claim for Application_OrganizationUnit (single number)
    var singleUnitClaims = claims
        .Where(c => c.Type == "Application_OrganizationUnit")
        .Select(c => Convert.ToInt64(c.Value));

    // Combine both lists
    var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
    string Ids = string.Join(",", organizationUnitIds.Select(i => i.ToString()));

    var parameters = new SqlParameter[] {
        new SqlParameter("@Id", Ids),
        new SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
    };

    // Call updated stored procedure
    var data = ObjectMapper.Map<List<FileData>>(
        await _storeProcedureRepository.GetStoreProcedureService(
            "GetOrganizationUnitsFoldersWithModules",
            parameters
        )
    );

    List<FileData> result = new List<FileData>();

    // Add root node
    result.Add(new FileData
    {
        dateCreated = DateTime.Now,
        dateModified = DateTime.Now,
        filterPath = "",
        hasChild = true,
        id = "0",
        isFile = false,
        name = "File Explorer",
        parentId = "",
        type = "folder",
    });

    // Group by Module
    var moduleGroups = data
        .Where(d => d.moduleId != null)
        .GroupBy(d => new { d.moduleId, d.moduleName })
        .ToList();

    foreach (var moduleGroup in moduleGroups)
    {
        // Add Module folder
        var moduleNode = new FileData
        {
            id = $"M{moduleGroup.Key.moduleId}",  // M6, M7, M9, etc.
            parentId = "0",  // Parent is root
            name = moduleGroup.Key.moduleName,
            filterPath = "\\",
            isFile = false,
            type = "folder",
            hasChild = true,
            dateCreated = DateTime.Now,
            dateModified = DateTime.Now,
        };
        result.Add(moduleNode);

        // Group departments under this module
        var departmentGroups = moduleGroup
            .GroupBy(d => new { d.id, d.name, d.parentId, d.dateCreated, d.dateModified, d.Hierarchy })
            .ToList();

        foreach (var deptGroup in departmentGroups)
        {
            // Check if department folder already added
            if (result.Any(r => r.id == deptGroup.Key.id))
                continue;

            // Add Department folder under Module
            var departmentNode = new FileData
            {
                id = deptGroup.Key.id,
                parentId = $"M{moduleGroup.Key.moduleId}",  // Parent is Module
                name = deptGroup.Key.name,
                filterPath = "\\" + moduleGroup.Key.moduleName + "\\",
                isFile = false,
                type = "folder",
                hasChild = deptGroup.Any(d => d.filename != null),
                dateCreated = deptGroup.Key.dateCreated ?? DateTime.Now,
                dateModified = deptGroup.Key.dateModified ?? DateTime.Now,
            };
            result.Add(departmentNode);

            // Add Files under Department
            foreach (var item in deptGroup)
            {
                if (item.filename != null)
                {
                    var fileNode = new FileData
                    {
                        fileid = item.fileid,
                        id = $"{item.fileid}_{deptGroup.Key.id}",  // Unique file ID
                        parentId = deptGroup.Key.id,  // Parent is Department
                        name = item.filename + item.type,
                        filterPath = "\\" + moduleGroup.Key.moduleName + "\\" + deptGroup.Key.name + "\\",
                        isFile = true,
                        type = item.type?.TrimStart('.'),
                        size = item.size ?? 0,
                        hasChild = false,
                        dateCreated = item.dateCreated ?? DateTime.Now,
                        dateModified = item.dateModified ?? DateTime.Now,
                    };
                    result.Add(fileNode);
                }
            }
        }
    }

    return result;
}
```

---

### Step 3: Update FileData DTO (if needed)

**File**: Check if `FileData` class has these properties in `src/GRC.Application.Shared/...`

If not, add these properties:

```csharp
public class FileData
{
    public string id { get; set; }
    public string parentId { get; set; }
    public string name { get; set; }
    public string filterPath { get; set; }
    public bool isFile { get; set; }
    public string type { get; set; }
    public long? size { get; set; }
    public bool hasChild { get; set; }
    public DateTime? dateCreated { get; set; }
    public DateTime? dateModified { get; set; }
    public string Hierarchy { get; set; }
    public string filename { get; set; }
    public string fileid { get; set; }

    // NEW PROPERTIES for Module support
    public string moduleId { get; set; }
    public string moduleName { get; set; }
}
```

---

## Testing Steps

### 1. Test with Sample Data

Create test files in different modules:

```sql
-- Insert test file in Document Management module for Finance department
INSERT INTO ProjectFiles (
    TenantId, ModuleId, OrganizationUnitId, FileName, FileExtension,
    FileSize, CurrentFile, IsDeleted, CreationTime
)
VALUES (
    1, 6, 123, 'Budget_2025', '.pdf',
    1024000, 1, 0, GETDATE()
);

-- Insert test file in Risk module for Operations department
INSERT INTO ProjectFiles (
    TenantId, ModuleId, OrganizationUnitId, FileName, FileExtension,
    FileSize, CurrentFile, IsDeleted, CreationTime
)
VALUES (
    1, 9, 456, 'Risk_Assessment', '.xlsx',
    512000, 1, 0, GETDATE()
);

-- Insert test file in Incident module for Safety department
INSERT INTO ProjectFiles (
    TenantId, ModuleId, OrganizationUnitId, FileName, FileExtension,
    FileSize, CurrentFile, IsDeleted, CreationTime
)
VALUES (
    1, 7, 789, 'Incident_Report_001', '.docx',
    256000, 1, 0, GETDATE()
);
```

### 2. Expected Structure

After implementation, you should see:

```
File Explorer
├── Document Management
│   └── Finance Department
│       └── Budget_2025.pdf
├── Risk
│   └── Operations Department
│       └── Risk_Assessment.xlsx
└── Incident
    └── Safety Department
        └── Incident_Report_001.docx
```

### 3. Verification Checklist

- [ ] Stored procedure runs without errors
- [ ] Modules appear as top-level folders under "File Explorer"
- [ ] Departments appear under correct modules
- [ ] Files appear under correct departments
- [ ] Can navigate into modules → departments → files
- [ ] Can download files
- [ ] Can create new folders (if implemented)
- [ ] Multi-selection works
- [ ] Search works across all levels

---

## Module ID Reference

```csharp
public enum ChatModuleName
{
    ManagementReview = 1,
    Objective = 2,
    KeyResult = 3,
    Project = 4,
    Checklist = 5,
    Document = 6,           // Document Management
    Incident = 7,
    InternalAuditPlan = 8,
    Risk = 9,
    Task = 10,
    ParentRisk = 11,
    CorrectiveAction = 12,
    MOC = 13,               // Management Of Change
    FormBuilder = 14,
    BCPlan = 15
}
```

---

## Troubleshooting

### Issue 1: No modules showing

**Problem**: Only "File Explorer" appears, no modules

**Check**:
1. Stored procedure returns data:
   ```sql
   EXEC GetOrganizationUnitsFoldersWithModules @Id='123,456,789', @TenantId=1
   ```
2. Check if ProjectFiles have ModuleId set:
   ```sql
   SELECT ModuleId, COUNT(*) FROM ProjectFiles
   WHERE IsDeleted = 0 AND CurrentFile = 1
   GROUP BY ModuleId
   ```

**Solution**: Update existing files to have ModuleId:
```sql
UPDATE ProjectFiles
SET ModuleId = 6  -- Document Management
WHERE ModuleId IS NULL AND IsDeleted = 0
```

---

### Issue 2: Files not showing under departments

**Problem**: Folders appear but files don't

**Check**:
1. Files have correct OrganizationUnitId:
   ```sql
   SELECT Id, FileName, OrganizationUnitId, ModuleId
   FROM ProjectFiles
   WHERE IsDeleted = 0 AND CurrentFile = 1
   ```

2. Organization units match user claims:
   ```sql
   SELECT * FROM AbpOrganizationUnits WHERE Id IN (123,456,789)
   ```

**Solution**: Ensure files are linked to correct departments

---

### Issue 3: Duplicate folders

**Problem**: Same department appears multiple times

**Cause**: Grouping logic issue in AppService

**Solution**: Check the distinct check:
```csharp
if (result.Any(r => r.id == deptGroup.Key.id))
    continue;
```

---

## Performance Considerations

### For Large Datasets

If you have thousands of files, consider:

1. **Add Pagination** in stored procedure:
   ```sql
   ORDER BY moduleId, ouh.Level, ou.name, pf.FileName
   OFFSET @PageSize * (@PageNumber - 1) ROWS
   FETCH NEXT @PageSize ROWS ONLY
   ```

2. **Lazy Loading**: Load modules first, then departments on expand, then files

3. **Caching**: Cache module/department structure (changes infrequently)

4. **Indexes**: Ensure indexes exist:
   ```sql
   CREATE INDEX IX_ProjectFiles_ModuleId_OrgUnitId
   ON ProjectFiles(ModuleId, OrganizationUnitId, CurrentFile)
   WHERE IsDeleted = 0;
   ```

---

## Alternative: Hardcoded Module List

If you want to show all modules even if empty:

```csharp
// Define all modules
var allModules = new Dictionary<int, string>
{
    { 1, "Management Review" },
    { 2, "Objective" },
    { 6, "Document Management" },
    { 7, "Incident" },
    { 9, "Risk" },
    { 12, "Corrective Action" },
    { 13, "Management Of Change" },
    { 15, "BC Plan" }
};

// Add all modules to result
foreach (var module in allModules)
{
    result.Add(new FileData
    {
        id = $"M{module.Key}",
        parentId = "0",
        name = module.Value,
        filterPath = "\\",
        isFile = false,
        type = "folder",
        hasChild = moduleGroups.Any(m => m.Key.moduleId == module.Key.ToString()),
        dateCreated = DateTime.Now,
        dateModified = DateTime.Now,
    });
}
```

---

## Summary

**Changes Required**:
1. ✅ Create new stored procedure `GetOrganizationUnitsFoldersWithModules`
2. ✅ Update `GetOrganizationFolders()` method in AppService
3. ✅ Add `moduleId` and `moduleName` to FileData DTO
4. ✅ Test with sample data

**Structure Achieved**:
```
File Explorer (Root Level 0)
  └── Modules (Level 1) - M6, M7, M9, etc.
      └── Departments (Level 2) - OrgUnit IDs
          └── Files (Level 3) - File IDs
```

**Benefits**:
- ✅ Organized by module for easier navigation
- ✅ Security: Users only see their department's files
- ✅ Scalable: Can add more modules easily
- ✅ Filterable: Can filter by module or department

---

## Next Steps

1. **Run the stored procedure** in your database
2. **Update the AppService** method
3. **Test with your data**
4. **Adjust as needed** based on your specific requirements
5. **(Optional) Implement upload/create folder** for the new structure

Let me know if you need any clarifications or modifications to this implementation!
