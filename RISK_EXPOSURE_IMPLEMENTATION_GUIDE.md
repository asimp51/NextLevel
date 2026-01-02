# Risk Exposure Implementation - Complete Guide

## 📋 Table of Contents
1. [Overview](#overview)
2. [What Was Implemented](#what-was-implemented)
3. [How to Use](#how-to-use)
4. [Testing Guide](#testing-guide)
5. [Examples](#examples)
6. [API Reference](#api-reference)
7. [Troubleshooting](#troubleshooting)

---

## 🎯 Overview

This implementation adds **dynamic risk exposure calculation** based on mitigation task completion, following the Word Document specification. The system now tracks:

- **Actual Risk Score** - Dynamically calculated based on task completion
- **Mitigation Progress** - Visual progress bars showing control implementation
- **Category-Level Exposure** - Aggregated metrics by risk type
- **Enterprise Dashboard** - Comprehensive heatmap view

---

## ✅ What Was Implemented

### 1. Backend Enhancements

#### **RiskHazardDto** (`src/GRC.Application.Shared/RiskManagement/Dtos/RiskHazardDto.cs`)
**Lines 83-147** - Added calculated properties:

```csharp
// Task Counts (populated from Todolist table)
public virtual int OpenMitigations { get; set; }
public virtual int CompletedMitigations { get; set; }
public virtual int TotalMitigations { get; set; }

// Progress Calculation
public decimal MitigationProgress => TotalMitigations > 0
    ? Math.Round((decimal)CompletedMitigations / TotalMitigations * 100, 0)
    : 100;

// Visual Progress Bar (▰▰▰▱▱)
public string ProgressBarVisual { get; }

// Status Text
public string ProgressStatus { get; }

// Actual Risk Score (Dynamic!)
public int? ActualMatrixScore { get; }  // Switches between Current and Residual
public decimal ActualScoreNormalized { get; }  // 0-100 scale
public string ActualRiskRatingColor { get; }  // 🔴🟠🟡🟢
```

#### **CategoryExposureDto** (`src/GRC.Application.Shared/RiskManagement/Dtos/CategoryExposureDto.cs`)
New DTO for dashboard display with all Word Document columns.

#### **RiskHazardsAppService** (`src/GRC.Application/RiskManagement/RiskHazardsAppService.cs`)
**Lines 1798-2021** - Added exposure calculator methods:
- `GetCategoryExposureHeatmapAsync()` - Dashboard heatmap data
- `GetCategoryExposureAsync(riskTypeId)` - Single category exposure
- `CalculateCategoryExposureAsync(riskTypeId)` - Aggregation logic

**Lines 621-702, 1113-1118** - Updated to populate task counts from Todolist table.

### 2. Frontend Components

#### **ExposureDashboard View** (`src/GRC.Web.Mvc/Areas/App/Views/RiskHazards/ExposureDashboard.cshtml`)
- Executive Summary Cards (4 metrics)
- Heatmap Table with all columns
- Color-coded progress bars
- Status indicators

#### **CSS** (`wwwroot/view-resources/Areas/App/Views/RiskHazards/ExposureDashboard.css`)
- Responsive table styling
- Progress bar animations
- Color coding
- Hover effects

#### **JavaScript** (`wwwroot/view-resources/Areas/App/Views/RiskHazards/ExposureDashboard.js`)
- Tooltips
- Dynamic color coding
- Refresh functionality

### 3. Test Endpoints

**RiskHazardsController** - Added test endpoints for development:
- `/App/RiskHazards/TestExposureHeatmap` - JSON heatmap data
- `/App/RiskHazards/TestCategoryExposure?riskTypeId=1` - Single category JSON

---

## 🚀 How to Use

### Access the Dashboard

**URL**: `https://yourapp.com/App/RiskHazards/ExposureDashboard`

**Navigation** (if added to menu):
```
Risk Management → Risk Hazards → Exposure Dashboard
```

### Understanding the Dashboard

#### Executive Summary Cards
```
┌──────────────────┬──────────────────┬──────────────────┬──────────────────┐
│ High Risk        │ Total Open       │ Avg Mitigation   │ Average          │
│ Categories: 2    │ Tasks: 15        │ Progress: 67%    │ Exposure: 73.3   │
└──────────────────┴──────────────────┴──────────────────┴──────────────────┘
```

#### Heatmap Table Columns

| Column | Description | Example |
|--------|-------------|---------|
| **Risk Category** | RiskType name | "Cybersecurity Risk" |
| **Exposure Score** | Actual risk (0-100) with color | "80/100 🔴" |
| **Trend** | Change vs last period | "↑ Up" |
| **Mitigation Progress** | Visual + percentage | "▰▰▰▱▱ 60%" |
| **Open Tasks** | Count of incomplete mitigations | "3" (badge) |
| **Status** | Progress status | "🟡 In Progress" |
| **Total Risks** | Count of hazards | "5" |
| **Actions** | View details link | Button |

---

## 🧪 Testing Guide

### Step 1: Verify Backend (Test Endpoints)

#### Test 1: Get All Categories
```http
GET /App/RiskHazards/TestExposureHeatmap
```

**Expected Response:**
```json
{
  "success": true,
  "data": [
    {
      "categoryId": 5,
      "categoryName": "Cybersecurity Risk",
      "exposureScore": 80.0,
      "color": "🔴",
      "trend": "Stable",
      "mitigationProgress": 60.0,
      "progressBarVisual": "▰▰▰▱▱",
      "openTasks": 3,
      "status": "🟡 In Progress",
      "totalRisks": 5
    }
  ],
  "message": "Successfully loaded 10 risk categories"
}
```

#### Test 2: Get Single Category
```http
GET /App/RiskHazards/TestCategoryExposure?riskTypeId=5
```

**Expected Response:**
```json
{
  "success": true,
  "data": {
    "categoryId": 5,
    "categoryName": "Cybersecurity Risk",
    "exposureScore": 80.0,
    ...
  },
  "message": "Category: Cybersecurity Risk, Exposure: 80/100"
}
```

### Step 2: Verify ActualMatrixScore Calculation

Create a test scenario:

**Scenario A: Risk with Open Tasks**
```
RiskHazard:
- CurrentMatrixScore = 20
- ResidualMatrixScore = 12

Todolist (ModuleId=9, MasterRecordId=hazardId):
- Task 1: Status = 2 (In Progress) ← Open
- Task 2: Status = 1 (Pending) ← Open
- Task 3: Status = 4 (Completed) ← Complete

Expected Result:
- TotalMitigations = 3
- OpenMitigations = 2
- CompletedMitigations = 1
- MitigationProgress = 33%
- ActualMatrixScore = 20 (because OpenMitigations > 0)
- ActualScoreNormalized = 80
```

**Scenario B: Risk with All Tasks Complete**
```
RiskHazard:
- CurrentMatrixScore = 20
- ResidualMatrixScore = 12

Todolist:
- Task 1: Status = 4 (Completed)
- Task 2: Status = 4 (Completed)
- Task 3: Status = 4 (Completed)

Expected Result:
- TotalMitigations = 3
- OpenMitigations = 0
- CompletedMitigations = 3
- MitigationProgress = 100%
- ActualMatrixScore = 12 (achieved Residual!)
- ActualScoreNormalized = 48
```

### Step 3: Test Dashboard UI

1. **Access Dashboard**: Navigate to `/App/RiskHazards/ExposureDashboard`
2. **Verify Summary Cards**: Check counts are correct
3. **Verify Table Data**: All categories displayed
4. **Verify Progress Bars**: Visual bars match percentages
5. **Verify Colors**:
   - 🔴 for scores ≥ 80
   - 🟠 for scores 60-79
   - 🟡 for scores 40-59
   - 🟢 for scores < 40
6. **Test Navigation**: Click "View Details" buttons

---

## 📚 Examples

### Example 1: Accessing Risk Properties in Code

```csharp
// In a controller or service
var risk = await _risksAppService.GetRiskForView(riskId);
var hazard = risk.Risk.RiskActivities[0].RiskHazards[0];

// Access new properties
Console.WriteLine($"Actual Score: {hazard.ActualMatrixScore}");
Console.WriteLine($"Exposure: {hazard.ActualScoreNormalized}/100");
Console.WriteLine($"Progress: {hazard.MitigationProgress}%");
Console.WriteLine($"Progress Bar: {hazard.ProgressBarVisual}");
Console.WriteLine($"Status: {hazard.ProgressStatus}");
Console.WriteLine($"Open Tasks: {hazard.OpenMitigations}");
```

### Example 2: Getting Category Exposure

```csharp
// In RiskHazardsController
public async Task<IActionResult> GetCategoryData(int riskTypeId)
{
    var exposure = await _riskHazardsAppService.GetCategoryExposureAsync(riskTypeId);

    return Json(new
    {
        category = exposure.CategoryName,
        score = exposure.ExposureScore,
        progress = exposure.MitigationProgress,
        risks = exposure.TotalRisks,
        openTasks = exposure.OpenTasks
    });
}
```

### Example 3: Displaying Progress in a View

```cshtml
@model RiskHazardDto

<div class="risk-card">
    <h5>@Model.Description</h5>

    <div class="risk-score">
        <span class="score">@Model.ActualScoreNormalized</span>
        <span class="color">@Model.ActualRiskRatingColor</span>
    </div>

    <div class="progress-section">
        <div class="progress-bar">@Model.ProgressBarVisual</div>
        <div class="progress-text">@Model.MitigationProgress%</div>
        <div class="status">@Model.ProgressStatus</div>
    </div>

    <div class="tasks-info">
        <span>Open: @Model.OpenMitigations</span>
        <span>Complete: @Model.CompletedMitigations</span>
        <span>Total: @Model.TotalMitigations</span>
    </div>
</div>
```

### Example 4: Creating a Custom Dashboard Widget

```csharp
public async Task<IActionResult> RiskExposureWidget()
{
    var heatmap = await _riskHazardsAppService.GetCategoryExposureHeatmapAsync();

    var summary = new
    {
        HighRiskCount = heatmap.Count(c => c.ExposureScore >= 80),
        TotalOpenTasks = heatmap.Sum(c => c.OpenTasks),
        AvgProgress = Math.Round(heatmap.Average(c => c.MitigationProgress), 1),
        AvgExposure = Math.Round(heatmap.Average(c => c.ExposureScore), 1),
        TopRisks = heatmap.Take(5).Select(c => new
        {
            c.CategoryName,
            c.ExposureScore,
            c.OpenTasks
        })
    };

    return PartialView("_RiskExposureWidget", summary);
}
```

---

## 📖 API Reference

### IRiskHazardsAppService Methods

#### GetCategoryExposureHeatmapAsync()
```csharp
/// <summary>
/// Get Category Exposure Heatmap for all risk categories
/// Returns aggregated exposure data for dashboard display
/// </summary>
/// <returns>List of CategoryExposureDto ordered by exposure score (highest first)</returns>
Task<List<CategoryExposureDto>> GetCategoryExposureHeatmapAsync();
```

**Returns:**
- `List<CategoryExposureDto>` - Sorted by ExposureScore descending
- Empty list if no risk types exist

**Example:**
```csharp
var heatmap = await _riskHazardsAppService.GetCategoryExposureHeatmapAsync();
foreach (var category in heatmap)
{
    Console.WriteLine($"{category.CategoryName}: {category.ExposureScore}/100");
}
```

#### GetCategoryExposureAsync(int riskTypeId)
```csharp
/// <summary>
/// Get exposure data for a single risk category
/// </summary>
/// <param name="riskTypeId">RiskType ID (category)</param>
/// <returns>CategoryExposureDto with aggregated metrics</returns>
Task<CategoryExposureDto> GetCategoryExposureAsync(int riskTypeId);
```

**Parameters:**
- `riskTypeId` - RiskType (category) identifier

**Returns:**
- `CategoryExposureDto` with all metrics

**Example:**
```csharp
var cybersecurity = await _riskHazardsAppService.GetCategoryExposureAsync(5);
Console.WriteLine($"Open Tasks: {cybersecurity.OpenTasks}");
Console.WriteLine($"Progress: {cybersecurity.MitigationProgress}%");
```

### CategoryExposureDto Properties

| Property | Type | Description |
|----------|------|-------------|
| `CategoryId` | int | RiskType ID |
| `CategoryName` | string | RiskType title |
| `ExposureScore` | decimal | Average actual score (0-100) |
| `Color` | string | Color emoji (🔴🟠🟡🟢) |
| `Trend` | string | "Up", "Down", or "Stable" |
| `MitigationProgress` | decimal | Progress percentage (0-100) |
| `ProgressBarVisual` | string | Visual bar "▰▰▰▱▱" |
| `OpenTasks` | int | Count of incomplete tasks |
| `Status` | string | Status text |
| `StatusIcon` | string | Status emoji |
| `TotalRisks` | int | Count of hazards in category |
| `EscalatedRisks` | int | Count of escalated risks |
| `TotalTasks` | int | Total mitigation tasks |
| `CompletedTasks` | int | Completed tasks count |

---

## 🔧 Troubleshooting

### Issue 1: ExposureDashboard Returns 404

**Cause**: Route not registered or view not found

**Solution**:
1. Verify controller method exists: `ExposureDashboard()` in `RiskHazardsController`
2. Verify view exists: `Areas/App/Views/RiskHazards/ExposureDashboard.cshtml`
3. Check application has restarted

### Issue 2: ActualMatrixScore Always Returns CurrentMatrixScore

**Cause**: Tasks not being counted correctly

**Debug Steps**:
1. Check Todolist table has records with:
   - `MasterRecordId` = RiskHazard.Id
   - `ModuleId` = 9 (Risk)
2. Verify Status values (4 = Complete, others = Open)
3. Add breakpoint in `RisksAppService.cs` lines 700-702

**Expected Counts**:
```csharp
TotalMitigations = Count(ModuleId=9 AND MasterRecordId=hazardId)
CompletedMitigations = Count(ModuleId=9 AND MasterRecordId=hazardId AND Status=4)
OpenMitigations = Count(ModuleId=9 AND MasterRecordId=hazardId AND Status!=4)
```

### Issue 3: Progress Bars Not Displaying

**Cause**: CSS file not loaded

**Solution**:
1. Verify CSS file exists: `wwwroot/view-resources/Areas/App/Views/RiskHazards/ExposureDashboard.css`
2. Check view includes: `@section Styles { <link href="~/view-resources/...css" /> }`
3. Clear browser cache

### Issue 4: Category Exposure Shows 0

**Cause**: No risks in category or scoring issue

**Debug**:
```csharp
var hazards = await _riskHazardRepository.GetAll()
    .Where(h => h.RiskTypeId == riskTypeId)
    .ToListAsync();

Console.WriteLine($"Hazards found: {hazards.Count}");
Console.WriteLine($"Scores: {string.Join(", ", hazards.Select(h => h.CurrentMatrixScore))}");
```

### Issue 5: Test Endpoints Return Empty Data

**Possible Causes**:
1. No RiskTypes exist (create via Risk Types module)
2. RiskTypes not published (`IsPublish = false`)
3. No RiskHazards linked to RiskTypes

**Fix**:
```sql
-- Check RiskTypes
SELECT Id, Title, IsActive, IsPublish FROM RiskTypes;

-- Check RiskHazards
SELECT COUNT(*), RiskTypeId FROM RiskHazards GROUP BY RiskTypeId;

-- Check Todolists
SELECT COUNT(*), MasterRecordId FROM Todolists
WHERE ModuleId = 9 GROUP BY MasterRecordId;
```

---

## 🎯 Summary

You now have a complete **Risk Exposure Dashboard** that:
- ✅ Calculates actual risk dynamically based on task completion
- ✅ Shows mitigation progress with visual progress bars
- ✅ Aggregates exposure at category level
- ✅ Provides comprehensive heatmap view
- ✅ Includes test endpoints for development

**Access**: `/App/RiskHazards/ExposureDashboard`

**Key Files**:
- Backend: `RiskHazardsAppService.cs` (lines 1798-2021)
- DTO: `RiskHazardDto.cs` (lines 83-147), `CategoryExposureDto.cs`
- View: `ExposureDashboard.cshtml`
- Controller: `RiskHazardsController.cs` (lines 1501-1535)

Enjoy your new Risk Exposure tracking system! 🚀
