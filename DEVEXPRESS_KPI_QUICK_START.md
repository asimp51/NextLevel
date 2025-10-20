# 🚀 DevExpress KPI Integration - Quick Start Guide

**For:** GRC Enterprise Application - NextLevel
**DevExpress Version:** v22.1
**Estimated Setup Time:** 2-3 hours

---

## 📋 Overview

This quick start guide helps you integrate DevExpress Dashboard and Reporting with your KPI Module in **3 simple steps**.

### What You'll Get

✅ **Interactive KPI Dashboard** with real-time updates
✅ **Professional KPI Reports** (Summary, Trend, Department Comparison)
✅ **Export to PDF/Excel** functionality
✅ **Email & Schedule Reports** capability
✅ **Custom Widgets** (Gauges, Sparklines)

---

## ⚠️ Prerequisites Check

Before starting, ensure you have:

- [x] DevExpress v22.1 already installed (VERIFIED in your project)
- [x] SQL Server database running
- [x] Visual Studio 2019 or later
- [x] KPI Module working (data exists in KPIs and KPIEntries tables)

---

## 🎯 Step 1: Fix Database Indexes (5 minutes)

### 1.1 Run the Fixed SQL Script

The original script had an error with the `Frequency` column. Use the **FIXED** version:

```bash
# Open SQL Server Management Studio or use command line
sqlcmd -S YourServerName -d YourDatabaseName -i "C:\Users\Asim Khan\source\repos\asimp51\NextLevel\src\GRC.EntityFrameworkCore\Migrations\AddKPIPerformanceIndexes.sql"
```

**Or manually in SSMS:**

1. Open SQL Server Management Studio
2. Connect to your database
3. Open the file: `src\GRC.EntityFrameworkCore\Migrations\AddKPIPerformanceIndexes.sql`
4. Click **Execute**

### 1.2 Verify Indexes Created

```sql
-- Run this query to verify
SELECT
    i.name AS IndexName,
    t.name AS TableName
FROM sys.indexes i
JOIN sys.tables t ON i.object_id = t.object_id
WHERE t.name IN ('KPIEntries', 'KPIs', 'KPIFormulaDependencies')
  AND i.name LIKE 'IX_KPI%'
ORDER BY t.name, i.name;
```

**Expected Output:** You should see 6 indexes:
- IX_KPIEntries_KPIId_EntryDate
- IX_KPIEntries_KPIId_Frequency
- IX_KPIFormulaDependencies_ParentKPIId
- IX_KPIFormulaDependencies_DependentKPIId
- IX_KPIs_Formula
- IX_KPIs_TenantId

✅ **Step 1 Complete!**

---

## 🎯 Step 2: Install DevExpress Dashboard Package (10 minutes)

### 2.1 Install NuGet Package

**Option A: Package Manager Console**
```bash
# In Visual Studio > Tools > NuGet Package Manager > Package Manager Console
# Make sure "GRC.Web.Mvc" is selected in "Default project" dropdown

Install-Package DevExpress.AspNetCore.Dashboard -Version 22.1.3
```

**Option B: NuGet Package Manager UI**
1. Right-click `GRC.Web.Mvc` project
2. Select "Manage NuGet Packages"
3. Search for: `DevExpress.AspNetCore.Dashboard`
4. Select version **22.1.3**
5. Click Install

### 2.2 Register Services

**File:** `src\GRC.Web.Mvc\Startup\Startup.cs`

Find the `ConfigureServices` method and add:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    // ... existing code ...

    // ADD THIS - DevExpress Controls
    services.AddDevExpressControls();

    // ... rest of existing code ...
}
```

Find the `Configure` method and add:

```csharp
public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    // ... existing code ...

    // ADD THIS - Enable DevExpress middleware
    app.UseDevExpressControls();

    // ... rest of existing code (BEFORE app.UseEndpoints) ...
}
```

✅ **Step 2 Complete!**

---

## 🎯 Step 3: Create Basic Dashboard (1 hour)

### 3.1 Create Data Source Class

**File:** `src\GRC.Application\KPIManagement\KPIDashboardDataSource.cs`

Create this new file with the following content:

```csharp
using System;
using System.Data;
using System.Linq;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using GRC.KPIManagement;

namespace GRC.Application.KPIManagement
{
    public class KPIDashboardDataSource
    {
        private readonly IRepository<KPI> _kpiRepository;
        private readonly IRepository<KPIEntry> _kpiEntryRepository;
        private readonly IAbpSession _abpSession;

        public KPIDashboardDataSource(
            IRepository<KPI> kpiRepository,
            IRepository<KPIEntry> kpiEntryRepository,
            IAbpSession abpSession)
        {
            _kpiRepository = kpiRepository;
            _kpiEntryRepository = kpiEntryRepository;
            _abpSession = abpSession;
        }

        public DataTable GetKPIPerformanceData()
        {
            var fromDate = DateTime.Now.AddYears(-1);
            var toDate = DateTime.Now;

            var query = from kpi in _kpiRepository.GetAll()
                        join entry in _kpiEntryRepository.GetAll()
                        on kpi.Id equals entry.KPIId
                        where kpi.TenantId == _abpSession.TenantId
                            && entry.EntryDate >= fromDate
                            && entry.EntryDate <= toDate
                        select new
                        {
                            KPIName = kpi.KPIName,
                            Category = kpi.KPICategoryFk != null ? kpi.KPICategoryFk.KPICategoryName : "Uncategorized",
                            EntryDate = entry.EntryDate,
                            ActualValue = entry.DataValue ?? 0,
                            TargetValue = entry.TargetValue ?? 0,
                            Achievement = entry.DataValue != null && entry.TargetValue != null && entry.TargetValue != 0
                                ? (decimal)((entry.DataValue / entry.TargetValue) * 100)
                                : 0
                        };

            var data = query.ToList();

            // Convert to DataTable
            var table = new DataTable("KPIPerformance");
            table.Columns.Add("KPIName", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("EntryDate", typeof(DateTime));
            table.Columns.Add("ActualValue", typeof(decimal));
            table.Columns.Add("TargetValue", typeof(decimal));
            table.Columns.Add("Achievement", typeof(decimal));

            foreach (var item in data)
            {
                table.Rows.Add(
                    item.KPIName,
                    item.Category,
                    item.EntryDate,
                    item.ActualValue,
                    item.TargetValue,
                    item.Achievement
                );
            }

            return table;
        }
    }
}
```

### 3.2 Register Data Source in Startup

**File:** `src\GRC.Web.Mvc\Startup\Startup.cs`

Add to `ConfigureServices`:

```csharp
// ADD THIS - Register KPI Dashboard Data Source
services.AddScoped<KPIDashboardDataSource>();
```

### 3.3 Create Controller

**File:** `src\GRC.Web.Mvc\Areas\App\Controllers\KPIDashboardController.cs`

```csharp
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.Application.KPIManagement;
using GRC.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KPIs)]
    public class KPIDashboardController : GRCControllerBase
    {
        private readonly KPIDashboardDataSource _dataSource;

        public KPIDashboardController(KPIDashboardDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetDashboardData()
        {
            var data = _dataSource.GetKPIPerformanceData();
            return Json(data);
        }
    }
}
```

### 3.4 Create View

**File:** `src\GRC.Web.Mvc\Areas\App\Views\KPIDashboard\Index.cshtml`

```html
@using GRC.Web.Areas.App.Startup

@{
    ViewBag.CurrentPageName = AppPageNames.Common.KPIs;
}

@section Styles {
    <link rel="stylesheet" href="https://cdn3.devexpress.com/jslib/22.1.3/css/dx.common.css" />
    <link rel="stylesheet" href="https://cdn3.devexpress.com/jslib/22.1.3/css/dx.light.css" />
    <style>
        .dashboard-container {
            padding: 20px;
            min-height: 800px;
        }
        .kpi-card {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
    </style>
}

<div class="content d-flex flex-column flex-column-fluid">
    <div class="@(await GetContainerClass())">
        <div class="card card-custom gutter-b">
            <div class="card-header">
                <h3 class="card-title">
                    <i class="fa fa-chart-line"></i> KPI Performance Dashboard
                </h3>
                <div class="card-toolbar">
                    <button class="btn btn-sm btn-primary" id="refreshBtn">
                        <i class="fa fa-sync"></i> Refresh
                    </button>
                </div>
            </div>
            <div class="card-body">
                <div class="dashboard-container">
                    <!-- KPI Summary Cards -->
                    <div class="row">
                        <div class="col-md-3">
                            <div class="kpi-card">
                                <h6>Total KPIs</h6>
                                <h2 id="totalKPIs">-</h2>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="kpi-card">
                                <h6>On Target</h6>
                                <h2 id="onTarget" style="color: #2ecc71;">-</h2>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="kpi-card">
                                <h6>Near Target</h6>
                                <h2 id="nearTarget" style="color: #f39c12;">-</h2>
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="kpi-card">
                                <h6>Below Target</h6>
                                <h2 id="belowTarget" style="color: #e74c3c;">-</h2>
                            </div>
                        </div>
                    </div>

                    <!-- Chart Container -->
                    <div class="row mt-4">
                        <div class="col-md-12">
                            <div class="kpi-card">
                                <div id="kpiChart"></div>
                            </div>
                        </div>
                    </div>

                    <!-- Grid Container -->
                    <div class="row mt-4">
                        <div class="col-md-12">
                            <div class="kpi-card">
                                <div id="kpiGrid"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script src="https://cdn3.devexpress.com/jslib/22.1.3/js/dx.all.js"></script>
    <script>
        $(function () {
            loadDashboard();

            $('#refreshBtn').click(function () {
                loadDashboard();
            });

            function loadDashboard() {
                abp.ui.setBusy();

                $.ajax({
                    url: '/App/KPIDashboard/GetDashboardData',
                    type: 'GET',
                    success: function (result) {
                        renderDashboard(result);
                        abp.ui.clearBusy();
                    }
                });
            }

            function renderDashboard(data) {
                // Calculate statistics
                var totalKPIs = data.Rows.length;
                var onTarget = data.Rows.filter(r => r.Achievement >= 100).length;
                var nearTarget = data.Rows.filter(r => r.Achievement >= 80 && r.Achievement < 100).length;
                var belowTarget = data.Rows.filter(r => r.Achievement < 80).length;

                $('#totalKPIs').text(totalKPIs);
                $('#onTarget').text(onTarget);
                $('#nearTarget').text(nearTarget);
                $('#belowTarget').text(belowTarget);

                // Prepare chart data
                var chartData = data.Rows.map(function (row) {
                    return {
                        kpiName: row.KPIName,
                        date: new Date(row.EntryDate),
                        actual: row.ActualValue,
                        target: row.TargetValue,
                        achievement: row.Achievement
                    };
                });

                // Create chart
                $('#kpiChart').dxChart({
                    dataSource: chartData,
                    commonSeriesSettings: {
                        argumentField: 'date',
                        type: 'line'
                    },
                    series: [
                        { valueField: 'actual', name: 'Actual' },
                        { valueField: 'target', name: 'Target', dashStyle: 'dash' }
                    ],
                    title: 'KPI Trends - Last 12 Months',
                    legend: {
                        verticalAlignment: 'bottom',
                        horizontalAlignment: 'center'
                    },
                    tooltip: {
                        enabled: true,
                        customizeTooltip: function (arg) {
                            return {
                                text: arg.seriesName + ': ' + arg.valueText
                            };
                        }
                    }
                });

                // Create grid
                $('#kpiGrid').dxDataGrid({
                    dataSource: chartData,
                    showBorders: true,
                    columns: [
                        { dataField: 'kpiName', caption: 'KPI Name' },
                        { dataField: 'date', caption: 'Date', dataType: 'date' },
                        { dataField: 'actual', caption: 'Actual', format: '#,##0.00' },
                        { dataField: 'target', caption: 'Target', format: '#,##0.00' },
                        {
                            dataField: 'achievement',
                            caption: 'Achievement %',
                            format: '#,##0.00',
                            cellTemplate: function (container, options) {
                                var color = options.value >= 100 ? '#2ecc71' :
                                           options.value >= 80 ? '#f39c12' : '#e74c3c';
                                $('<span>').css('color', color)
                                    .text(options.value.toFixed(2) + '%')
                                    .appendTo(container);
                            }
                        }
                    ],
                    paging: {
                        pageSize: 10
                    },
                    pager: {
                        showPageSizeSelector: true,
                        allowedPageSizes: [10, 25, 50, 100]
                    },
                    export: {
                        enabled: true,
                        fileName: 'KPI_Dashboard_Data'
                    }
                });
            }
        });
    </script>
}
```

### 3.5 Add to Navigation Menu

**File:** `src\GRC.Core\Localization\GRC\GRC.xml`

Add this line inside `<texts>` section:

```xml
<text name="KPIDashboard">KPI Dashboard</text>
```

**File:** `src\GRC.Web.Mvc\Areas\App\Startup\AppPageNames.cs`

Add:

```csharp
public const string KPIDashboard = "KPIDashboard";
```

**File:** `src\GRC.Web.Mvc\Areas\App\Startup\AppNavigationProvider.cs`

Find the KPI section and add:

```csharp
.AddItem(new MenuItemDefinition(
    AppPageNames.KPIDashboard,
    L("KPIDashboard"),
    url: "App/KPIDashboard",
    icon: "flaticon-analytics",
    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPIs)
))
```

✅ **Step 3 Complete!**

---

## 🎉 Test Your Dashboard

### Build and Run

1. **Build Solution:**
```bash
# In Visual Studio
Build > Build Solution (Ctrl+Shift+B)
```

2. **Run Application:**
```bash
# Press F5 or click "IIS Express"
```

3. **Navigate to Dashboard:**
```
http://localhost:yourport/App/KPIDashboard
```

### Expected Results

You should see:
- ✅ 4 summary cards (Total, On Target, Near Target, Below Target)
- ✅ Line chart showing KPI trends
- ✅ Data grid with all KPI data
- ✅ Refresh button works
- ✅ Grid export to Excel works

---

## 📊 Sample Screenshots

### Dashboard Should Look Like:

```
┌─────────────────────────────────────────────────────────────────────┐
│  KPI Performance Dashboard                          [🔄 Refresh]    │
├─────────────────────────────────────────────────────────────────────┤
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐          │
│  │Total KPIs│  │On Target │  │Near      │  │Below     │          │
│  │   125    │  │   85     │  │Target 25 │  │Target 15 │          │
│  └──────────┘  └──────────┘  └──────────┘  └──────────┘          │
│                                                                     │
│  ┌───────────────────────────────────────────────────────────────┐ │
│  │                    KPI Trends - Last 12 Months                │ │
│  │                                                               │ │
│  │     [Line Chart showing Actual vs Target over time]          │ │
│  │                                                               │ │
│  └───────────────────────────────────────────────────────────────┘ │
│                                                                     │
│  ┌───────────────────────────────────────────────────────────────┐ │
│  │ KPI Name    │ Date      │ Actual │ Target │ Achievement %   │ │
│  ├──────────────┼──────────┼────────┼────────┼─────────────────┤ │
│  │ Sales       │ Jan 2025  │ 150K   │ 120K   │ 125% (Green)    │ │
│  │ Satisfaction│ Jan 2025  │ 85%    │ 90%    │ 94% (Amber)     │ │
│  └───────────────────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 🚨 Common Issues & Quick Fixes

### Issue 1: "Page Not Found" Error

**Fix:**
```bash
# Make sure you created the view folder and file
src/GRC.Web.Mvc/Areas/App/Views/KPIDashboard/Index.cshtml
```

### Issue 2: "No data to display"

**Fix:**
```sql
-- Check if you have KPI data
SELECT COUNT(*) FROM KPIEntries;

-- If zero, create some test data
INSERT INTO KPIEntries (KPIId, DataValue, TargetValue, EntryDate, TenantId)
VALUES (1, 100, 120, GETDATE(), 1);
```

### Issue 3: DevExpress Scripts Not Loading

**Fix:**
Check internet connection. DevExpress scripts load from CDN:
```
https://cdn3.devexpress.com/jslib/22.1.3/
```

Alternatively, download and host locally.

---

## 📚 Next Steps

Now that you have a basic dashboard, you can:

1. **Add More Widgets** - See `DEVEXPRESS_KPI_TROUBLESHOOTING.md` for custom widgets
2. **Create Reports** - See `DEVEXPRESS_KPI_REPORTS_TEMPLATES.md`
3. **Add Real-Time Updates** - Integrate with SignalR (already in your KPI module)
4. **Customize Charts** - DevExpress has 20+ chart types

---

## 📖 Documentation Files

- **Main Guide:** `DEVEXPRESS_KPI_INTEGRATION_GUIDE.md`
- **Report Templates:** `DEVEXPRESS_KPI_REPORTS_TEMPLATES.md`
- **Troubleshooting:** `DEVEXPRESS_KPI_TROUBLESHOOTING.md`
- **This Quick Start:** `DEVEXPRESS_KPI_QUICK_START.md`

---

## ✅ Completion Checklist

- [ ] SQL indexes created and verified
- [ ] DevExpress.AspNetCore.Dashboard package installed
- [ ] Services registered in Startup.cs
- [ ] KPIDashboardDataSource.cs created
- [ ] KPIDashboardController.cs created
- [ ] Index.cshtml view created
- [ ] Navigation menu updated
- [ ] Application builds successfully
- [ ] Dashboard loads and displays data
- [ ] All 4 summary cards show values
- [ ] Chart displays KPI trends
- [ ] Grid displays and exports data

---

**🎉 Congratulations! Your DevExpress KPI Dashboard is ready!**

For advanced features like custom reports, scheduled reports, and real-time updates, continue with the full integration guides.

---

*Generated: October 19, 2025*
*For: GRC Enterprise Application - NextLevel*
