# Real KPI Data Integration Guide

## Overview

This guide explains how to integrate real KPI data from your database into the Highcharts Dashboard V2.

---

## Quick Start

### Step 1: Access Dashboard V2

Navigate to:
```
http://localhost:PORT/App/KPIs/GetDashboardV2
```

### Step 2: Load Real Data

Click the **"Load Real KPI Data"** button in the Info Card, then:
1. Enter a KPI ID from your database
2. All 3 charts (Line, Column, Gauge) will load with real data
3. Charts will display actual KPI values, targets, and averages

---

## How It Works

### Test Data vs Real Data

**Test Data (Default)**:
- Loaded from `TestData.js` file
- Sample data for demonstration
- No database connection needed
- Good for UI testing

**Real Data (Production)**:
- Loaded from database via `GetKPIChartDataV2` API
- Actual KPI entries, targets, and metrics
- Supports drill-down, comparisons, etc.
- Production-ready

---

## Using Real KPI Data

### Method 1: Load via Button

**File**: `_GetDashboardV2.cshtml`

1. Click **"Load Real KPI Data"** button
2. Enter KPI ID (e.g., `1`, `5`, `10`)
3. System calls:
```javascript
loadRealKPIData(kpiId, 'line');    // Line chart
loadRealKPIData(kpiId, 'column');  // Column chart
loadRealKPIData(kpiId, 'gauge');   // Gauge chart
```

### Method 2: Configure Individual Charts

Click the gear icon (⚙️) on any chart widget:
- **Line Chart**: Configure button → Enter KPI ID
- **Column Chart**: Configure button → Enter KPI ID
- **Gauge**: Configure button → Enter KPI ID

### Method 3: JavaScript Console

Open browser console and run:
```javascript
// Load specific KPI
loadRealKPIData(1, 'line');

// Load with custom dates
loadRealKPIData(5, 'column', '2024-01-01', '2024-12-31');
```

---

## loadRealKPIData() Function

### Signature
```javascript
window.loadRealKPIData = function(kpiId, chartType, startDate, endDate)
```

### Parameters
- `kpiId` (required): Database KPI ID
- `chartType` (required): `'line'`, `'column'`, or `'gauge'`
- `startDate` (optional): Start date (YYYY-MM-DD), defaults to 6 months ago
- `endDate` (optional): End date (YYYY-MM-DD), defaults to today

### Example Calls
```javascript
// Simple call - loads last 6 months
loadRealKPIData(1, 'line');

// With custom date range
loadRealKPIData(5, 'column', '2024-01-01', '2024-06-30');

// Gauge with defaults
loadRealKPIData(10, 'gauge');
```

---

## Backend API

### Endpoint
```
POST /api/services/app/KPIs/GetKPIChartDataV2
```

### Input DTO
```csharp
public class GetKPIChartDataV2Input
{
    public int KPIId { get; set; }
    public string ChartType { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Frequency { get; set; }
    public string DrilldownLevel { get; set; }
    public bool ShowTarget { get; set; }
    public bool ShowAverage { get; set; }
    public bool ShowCumulative { get; set; }
    public bool ShowDataLabels { get; set; }
}
```

### JavaScript Call
```javascript
abp.services.app.kPIs.getKPIChartDataV2({
    kpiId: 1,
    chartType: 'line',
    startDate: '2024-01-01',
    endDate: '2024-12-31',
    frequency: 'Monthly',
    drilldownLevel: 'Month',
    showTarget: true,
    showAverage: true,
    showCumulative: false,
    showDataLabels: false
}).done(function(result) {
    console.log(result);
    // result.kpiName
    // result.metric
    // result.series[]
    // result.targetValue
    // result.averageValue
});
```

---

## Response Format

### Line/Column Chart Response
```json
{
  "kpiId": 1,
  "kpiName": "Sales Revenue",
  "metric": "$",
  "chartType": "line",
  "categories": ["Jan 2024", "Feb 2024", "Mar 2024"],
  "series": [
    {
      "name": "Actual",
      "data": [[1704067200000, 15000], [1706745600000, 18000], [1709251200000, 22000]],
      "color": "#3B82F6",
      "type": "line"
    }
  ],
  "targetValue": 20000,
  "averageValue": 18333,
  "showTarget": true,
  "showAverage": true,
  "yAxisMin": 0,
  "yAxisMax": 26400,
  "enableDrilldown": true,
  "drilldownSeries": [...]
}
```

### Gauge Transformation
For gauge charts, the response is transformed:
```javascript
// Backend returns series data
result.series[0].data = [[timestamp1, value1], [timestamp2, value2], ...]

// Frontend transforms to gauge format
gaugeData = {
    kpiName: result.kpiName,
    currentValue: result.series[0].data[last][1],  // Latest value
    targetValue: result.targetValue,
    maxValue: result.yAxisMax,
    metric: result.metric
};
```

---

## Configuration Details

### Default Settings (in loadRealKPIData)
```javascript
{
    frequency: 'Monthly',          // Can be: Daily, Weekly, Monthly, Quarterly, Yearly
    drilldownLevel: 'Month',      // Can be: Year, Quarter, Month, Week, Day
    showTarget: true,              // Show green target line
    showAverage: true,             // Show blue average line
    showCumulative: false,         // Show cumulative data
    showDataLabels: false          // Show data labels on chart
}
```

### Customization
You can modify these defaults in the `loadRealKPIData` function (lines 407-418):
```javascript
var input = {
    kpiId: kpiId,
    chartType: chartType || 'line',
    startDate: startDate || moment().subtract(6, 'months').format('YYYY-MM-DD'),
    endDate: endDate || moment().format('YYYY-MM-DD'),
    frequency: 'Monthly',      // ← Change here
    drilldownLevel: 'Month',   // ← Change here
    showTarget: true,
    showAverage: true,
    showCumulative: false,     // ← Change here
    showDataLabels: false      // ← Change here
};
```

---

## Testing Guide

### Test with Sample KPI IDs

Assuming you have KPIs in your database:

1. **Find KPI IDs**:
```sql
SELECT Id, Name, Metric, TargetValue FROM KPIs
WHERE TenantId = @YourTenantId
ORDER BY Id;
```

2. **Load First KPI**:
```javascript
loadRealKPIData(1, 'line');
```

3. **Verify Response**:
- Open browser console (F12)
- Look for successful API response
- Check chart renders

4. **Test Different Chart Types**:
```javascript
loadRealKPIData(1, 'line');    // Should show trend over time
loadRealKPIData(1, 'column');  // Same data as bars
loadRealKPIData(1, 'gauge');   // Shows latest value
```

---

## Common Scenarios

### Scenario 1: Load Sales KPI
```javascript
// KPI ID 5 = "Monthly Sales Revenue"
loadRealKPIData(5, 'line', '2024-01-01', '2024-12-31');
```

### Scenario 2: Load Customer Satisfaction
```javascript
// KPI ID 10 = "Customer Satisfaction %"
loadRealKPIData(10, 'column');  // Last 6 months
```

### Scenario 3: Load Project Completion Gauge
```javascript
// KPI ID 15 = "Project Completion %"
loadRealKPIData(15, 'gauge');
```

### Scenario 4: Load Multiple KPIs
```javascript
// Load 3 different KPIs into 3 charts
loadRealKPIData(5, 'line');     // Sales in line chart
loadRealKPIData(10, 'column');  // Satisfaction in column chart
loadRealKPIData(15, 'gauge');   // Completion in gauge
```

---

## Troubleshooting

### Issue 1: "Failed to load KPI data"
**Cause**: KPI doesn't exist or no permission
**Solution**:
- Verify KPI ID exists in database
- Check user has permission to view KPI
- Check console for detailed error

### Issue 2: "No data points"
**Cause**: No KPI entries in date range
**Solution**:
- Check KPI has entries: `SELECT * FROM KPIEntries WHERE KPIId = X`
- Extend date range
- Load sample data instead

### Issue 3: Chart shows but no target line
**Cause**: KPI has no target value set
**Solution**:
- Set `TargetValue` in KPI table
- Or set `showTarget: false` in input

### Issue 4: Gauge shows 0
**Cause**: No recent KPI entries
**Solution**:
- Add KPI entries with DataValue
- Or use line/column chart instead

---

## File Reference

### Files Modified
1. `_GetDashboardV2.cshtml` (Lines 33, 305-307, 404-466, 488-559)
   - Added TestData.js include
   - Added "Load Real KPI Data" button
   - Added `loadRealKPIData()` function
   - Added `promptLoadRealData()` function
   - Updated configure functions

2. `TestData.js` (New file - 410 lines)
   - Sample data for all chart types
   - Helper functions for data generation

### Backend Files (No Changes)
Backend API (`GetKPIChartDataV2`) was already implemented in Phase 2:
- `KPIsAppService.cs` (Lines 2597-2952)
- `IKPIsAppService.cs` (Lines 47-50)
- `GetKPIChartDataV2Input.cs`
- `KPIHighchartsDataDto.cs`
- `HighchartsSeriesDto.cs`

---

## Advanced Usage

### Custom Frequency
```javascript
// Modify frequency in dashboard JavaScript
var input = {
    ...
    frequency: 'Weekly',  // Daily, Weekly, Monthly, Quarterly, Yearly
    ...
};
```

### Drill-Down Support
```javascript
// Backend automatically includes drill-down data
result.enableDrilldown = true;
result.drilldownSeries = [...];  // Click charts to drill down
```

### Comparison Charts
```javascript
// Compare 2 KPIs (requires backend modification)
abp.services.app.kPIs.getKPIChartDataV2({
    kpiId: 5,
    compareKPIId: 10,  // Add second KPI
    chartType: 'line',
    ...
}).done(function(result) {
    // result.series will have 2 series
});
```

### Cumulative View
```javascript
var input = {
    ...
    showCumulative: true,  // Show year-to-date cumulative
    ...
};
```

---

## Production Checklist

Before deploying to production:

- [ ] Test with real KPI IDs from your database
- [ ] Verify permissions work correctly
- [ ] Test all chart types (line, column, gauge)
- [ ] Test drill-down functionality
- [ ] Test export functionality (PNG/PDF/Excel)
- [ ] Test on mobile devices
- [ ] Performance test with large datasets
- [ ] Set appropriate default date ranges
- [ ] Configure default frequency for your use case
- [ ] Add user documentation/training
- [ ] Remove or disable sample data button

---

## Next Steps

1. **Replace Prompts with Modals** (Optional)
   - Create proper configuration modals
   - Add date range pickers
   - Add frequency selectors

2. **Save User Preferences** (Optional)
   - Remember last KPI selections
   - Save chart configurations
   - Persist between sessions

3. **Widget Persistence** (Optional)
   - Integrate with ABP dashboard customization
   - Save configured widgets to database
   - Load saved dashboards on page load

---

## Summary

✅ **Test Data**: Uses `TestData.js` for demonstration
✅ **Real Data**: Uses `loadRealKPIData(kpiId, chartType)` function
✅ **Backend API**: `GetKPIChartDataV2` implemented in Phase 2
✅ **User Interface**: "Load Real KPI Data" button + configure buttons
✅ **Production Ready**: Just enter real KPI IDs

**To Use**:
1. Click "Load Real KPI Data"
2. Enter KPI ID from your database
3. Charts load with real data automatically
4. Click configure buttons for individual charts

**Easy!** 🚀
