# KPI Report Builder - End User Guide

## How to Access
Navigate to **KPIs** page > click the **Report** tab (4th tab).

---

## Step 1: Choose Report Type

Five report types available as toggle buttons at the top:

| Report Type | What It Shows |
|-------------|---------------|
| **Summary Report** | Summary cards with current vs target values + achievement % + charts + data tables |
| **Trend Analysis** | Individual line charts per KPI showing value trends over time |
| **KPI Comparison** | Single multi-series chart overlaying selected KPIs for side-by-side comparison |
| **Performance Report** | Summary cards + charts (same as Summary but focused on performance metrics) |
| **Detailed Data** | Charts + full data tables with period-by-period breakdown |

---

## Step 2: Select KPIs (Required)

- **Multiselect dropdown** - pick one or more KPIs
- Has **search/filter** built in (type to find KPIs)
- **Select All** option available
- Shows count like "3 KPIs selected"

---

## Step 3: Choose Date Range (Required)

Two ways to set dates:

### Option A - Quick Date Range dropdown:
| Preset | Period |
|--------|--------|
| Today / Yesterday | Single day |
| This Week / Last Week | 7-day periods |
| **This Month** (default) | Current month |
| Last Month | Previous month |
| This Quarter / Last Quarter | 3-month periods |
| This Year / Last Year | Full year |
| Last 7 / 30 / 90 Days | Rolling periods |
| Last 12 Months | Rolling year |

### Option B - Custom Date Picker:
Click the date range input > pick start and end dates manually.

---

## Step 4: Set Group By Frequency

Controls how data is aggregated in charts/tables:

| Option | Meaning |
|--------|---------|
| Daily | One data point per day |
| Weekly | One data point per week |
| **Monthly** (default) | One data point per month |
| Quarterly | One data point per quarter |
| Yearly | One data point per year |

---

## Step 5: Optional Filters

| Filter | Description |
|--------|-------------|
| **Department** | Filter KPIs by organization unit (defaults to "All Departments") |
| **Category** | Filter KPIs by category (defaults to "All Categories") |

---

## Step 6: Visualization Options (Checkboxes)

| Option | Default | What It Controls |
|--------|---------|-----------------|
| **Charts and Graphs** | ON | Highcharts line/comparison charts |
| **Data Tables** | ON | Period-by-period data tables with Actual, Target, Achievement %, Status |
| **Target Lines** | ON | Target reference line on charts |
| **RAG Status** | OFF | Red/Amber/Green color coding |

---

## Step 7: Generate & Export

Four action buttons:

| Button | Action |
|--------|--------|
| **Generate Report** | Renders report preview on-page (loading spinner while processing) |
| **Export to PDF** | Captures charts as images > sends to backend > downloads PDF file |
| **Export to Excel** | Downloads Excel file with KPI data |
| **Email Report** | Prompts for email address (placeholder - not yet implemented) |

---

## What the Generated Report Shows

### Report Header
- Report title (based on type selected)
- Generation timestamp
- Date period + frequency badge

### Summary Cards (Summary/Performance types)
Card per KPI showing:
- Current value vs Target value
- Achievement percentage
- Status indicator: Green (>=100%), Yellow (>=80%), Red (<80%)

### Charts
- **Single KPI / Trend / Performance / Detailed** - Individual Highcharts line chart per KPI (400px height)
- **Comparison** - One combined multi-series line chart (500px height) overlaying all selected KPIs

### Data Tables (when enabled)
| Column | Content |
|--------|---------|
| Period | Date/period label |
| Actual Value | Formatted with metric unit |
| Target Value | Formatted with metric unit |
| Achievement % | (Actual/Target) x 100 |
| Status | "Achieved" / "Near Target" / "Below Target" |

---

## Saved Templates

- **Save Template** button - prompts for template name, saves to browser localStorage
- **Load Template** - restores all filter selections and regenerates
- **Delete Template** - removes from localStorage
- Templates persist across browser sessions but are local to the browser

---

## Notes for End Users

1. You **must** select at least one KPI and a date range before generating
2. Default is **This Month** + **Monthly** grouping
3. For comparing KPIs, select **KPI Comparison** type + pick multiple KPIs
4. **Export to PDF** requires generating the report first - it captures the on-screen charts
5. Print-friendly CSS is built in - browser print will hide filters and show only the report content

---

## Technical Reference

### Files
- **View**: `src/GRC.Web.Mvc/Areas/App/Views/KPIs/_KPIReports.cshtml`
- **JavaScript**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIs/KPIReports.js`
- **Backend**: `src/GRC.Application/KPIManagement/KPIsAppService.cs`
  - `GetKPIChartDataV2()` - Chart data with Highcharts format
  - `GetKPIsToExcel()` - Excel export
  - `ExportKPIReportToPDF()` - PDF report generation

### Data Flow
```
Configure Report Options (_KPIReports.cshtml)
  > Select KPIs, Date Range, Report Type, Frequency, etc.
  > Click "Generate Report" (KPIReports.js)
  > getReportConfiguration() builds config object
  > Calls getKPIChartDataV2() for each selected KPI
  > Receives KPIHighchartsDataDto for each KPI
  > renderReport() creates:
     - Summary Cards (if report type is summary/performance)
     - Highcharts visualizations (if includeCharts)
     - Data tables (if includeTables)
  > Displays in #ReportContentContainer
```

### PDF Export Flow
```
Click "Export to PDF"
  > captureChartImages() converts Highcharts to base64 PNG
  > Calls exportKPIReportToPDF(config + chartImages)
  > Backend fetches KPI data for each selected KPI
  > _kpiReportPdfExporter.ExportToPdf()
  > Downloads PDF file
```

### Excel Export Flow
```
Click "Export to Excel"
  > Uses report config (kpiIds, dateRange)
  > Calls getKPIsToExcel(filters)
  > Backend generates Excel with filtered KPIs
  > Downloads Excel file
```
