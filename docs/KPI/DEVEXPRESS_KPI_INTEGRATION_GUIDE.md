# 📊 DevExpress Integration Guide for KPI Module

**Project:** GRC Enterprise Application - NextLevel
**Date:** October 19, 2025
**DevExpress Version:** v22.1
**Status:** Implementation Guide

---

## 📑 Table of Contents

1. [Overview](#overview)
2. [Prerequisites](#prerequisites)
3. [Part 1: DevExpress Dashboard Integration](#part-1-devexpress-dashboard-integration)
4. [Part 2: DevExpress Reporting Integration](#part-2-devexpress-reporting-integration)
5. [Implementation Steps](#implementation-steps)
6. [Testing Guide](#testing-guide)
7. [Troubleshooting](#troubleshooting)

---

## Overview

This guide explains how to integrate the KPI Module with:
- **DevExpress Dashboard** - Interactive, real-time KPI dashboards
- **DevExpress Reporting** - Professional KPI reports

### What You'll Build

1. **KPI Dashboard** with:
   - KPI scorecards
   - Trend charts
   - Performance gauges
   - Heat maps
   - Filterable data

2. **KPI Reports** including:
   - KPI Summary Report
   - KPI Trend Analysis Report
   - KPI Performance Report
   - Department KPI Comparison Report

---

## Prerequisites

### Already Installed (Verified in Project)
✅ DevExpress.AspNetCore v22.1
✅ DevExpress.Printing.v22.1.Core
✅ DevExpress.XtraReports.v22.1

### Additional Packages Needed
```bash
# Run these in Package Manager Console or .csproj
Install-Package DevExpress.AspNetCore.Dashboard -Version 22.1.3
Install-Package DevExpress.DashboardCommon -Version 22.1.3
```

---

## Part 1: DevExpress Dashboard Integration

### Architecture

```
User Browser
    ↓
Dashboard Controller (MVC)
    ↓
Dashboard Data Source (KPI Data)
    ↓
KPIsAppService (Business Logic)
    ↓
Database (KPI Entries, KPI Definitions)
```

### Files to Create

1. **Backend:**
   - `KPIDashboardDataSource.cs` - Data source provider
   - `KPIDashboardController.cs` - Dashboard controller
   - `GetKPIDashboardDataDto.cs` - DTO for dashboard data

2. **Frontend:**
   - `KPIDashboard.cshtml` - Dashboard view
   - `KPIDashboard.js` - Dashboard interactions

3. **Configuration:**
   - Dashboard definition file (JSON)

---

### Implementation Details

#### 1.1 Create Data Source (Backend)

**File:** `src/GRC.Application/KPIManagement/KPIDashboardDataSource.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using DevExpress.DashboardCommon;
using GRC.KPIManagement;

namespace GRC.Application.KPIManagement
{
    /// <summary>
    /// Data source provider for KPI DevExpress Dashboard
    /// </summary>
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

        /// <summary>
        /// Get KPI Performance Data for Dashboard
        /// </summary>
        public async Task<DataTable> GetKPIPerformanceData(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var tenantId = _abpSession.TenantId;
            fromDate = fromDate ?? DateTime.Now.AddYears(-1);
            toDate = toDate ?? DateTime.Now;

            var query = from kpi in _kpiRepository.GetAll()
                        join entry in _kpiEntryRepository.GetAll()
                        on kpi.Id equals entry.KPIId
                        where kpi.TenantId == tenantId
                            && entry.EntryDate >= fromDate
                            && entry.EntryDate <= toDate
                        select new
                        {
                            KPIId = kpi.Id,
                            KPIName = kpi.KPIName,
                            Category = kpi.KPICategoryFk.KPICategoryName ?? "Uncategorized",
                            Department = kpi.OrganizationUnitFk.DisplayName ?? "Not Assigned",
                            AssignedTo = kpi.AssignedToFk.Name + " " + kpi.AssignedToFk.Surname,
                            EntryDate = entry.EntryDate,
                            ActualValue = entry.DataValue ?? 0,
                            TargetValue = entry.TargetValue ?? 0,
                            Achievement = entry.DataValue != null && entry.TargetValue != null && entry.TargetValue != 0
                                ? (decimal)((entry.DataValue / entry.TargetValue) * 100)
                                : 0,
                            Frequency = entry.Frequency ?? "Manual",
                            Year = entry.EntryDate.Year,
                            Quarter = (entry.EntryDate.Month - 1) / 3 + 1,
                            Month = entry.EntryDate.Month,
                            MonthName = entry.EntryDate.ToString("MMMM"),
                            Week = System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(
                                entry.EntryDate,
                                System.Globalization.CalendarWeekRule.FirstFourDayWeek,
                                DayOfWeek.Monday)
                        };

            var data = query.ToList();

            // Convert to DataTable for DevExpress
            var table = new DataTable("KPIPerformance");
            table.Columns.Add("KPIId", typeof(int));
            table.Columns.Add("KPIName", typeof(string));
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("Department", typeof(string));
            table.Columns.Add("AssignedTo", typeof(string));
            table.Columns.Add("EntryDate", typeof(DateTime));
            table.Columns.Add("ActualValue", typeof(decimal));
            table.Columns.Add("TargetValue", typeof(decimal));
            table.Columns.Add("Achievement", typeof(decimal));
            table.Columns.Add("Frequency", typeof(string));
            table.Columns.Add("Year", typeof(int));
            table.Columns.Add("Quarter", typeof(int));
            table.Columns.Add("Month", typeof(int));
            table.Columns.Add("MonthName", typeof(string));
            table.Columns.Add("Week", typeof(int));
            table.Columns.Add("RAGStatus", typeof(string));

            foreach (var item in data)
            {
                var row = table.NewRow();
                row["KPIId"] = item.KPIId;
                row["KPIName"] = item.KPIName;
                row["Category"] = item.Category;
                row["Department"] = item.Department;
                row["AssignedTo"] = item.AssignedTo;
                row["EntryDate"] = item.EntryDate;
                row["ActualValue"] = item.ActualValue;
                row["TargetValue"] = item.TargetValue;
                row["Achievement"] = item.Achievement;
                row["Frequency"] = item.Frequency;
                row["Year"] = item.Year;
                row["Quarter"] = item.Quarter;
                row["Month"] = item.Month;
                row["MonthName"] = item.MonthName;
                row["Week"] = item.Week;

                // RAG Status calculation
                if (item.Achievement >= 100)
                    row["RAGStatus"] = "Green";
                else if (item.Achievement >= 80)
                    row["RAGStatus"] = "Amber";
                else
                    row["RAGStatus"] = "Red";

                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// Get KPI Summary Statistics
        /// </summary>
        public async Task<DataTable> GetKPISummaryData()
        {
            var tenantId = _abpSession.TenantId;
            var currentMonth = DateTime.Now;

            var kpis = _kpiRepository.GetAll()
                .Where(k => k.TenantId == tenantId)
                .ToList();

            var latestEntries = _kpiEntryRepository.GetAll()
                .Where(e => e.EntryDate.Year == currentMonth.Year && e.EntryDate.Month == currentMonth.Month)
                .GroupBy(e => e.KPIId)
                .Select(g => g.OrderByDescending(e => e.EntryDate).FirstOrDefault())
                .ToList();

            var table = new DataTable("KPISummary");
            table.Columns.Add("Category", typeof(string));
            table.Columns.Add("TotalKPIs", typeof(int));
            table.Columns.Add("OnTarget", typeof(int));
            table.Columns.Add("NearTarget", typeof(int));
            table.Columns.Add("BelowTarget", typeof(int));
            table.Columns.Add("AvgAchievement", typeof(decimal));

            var grouped = from kpi in kpis
                          join entry in latestEntries on kpi.Id equals entry.KPIId into entryGroup
                          from entry in entryGroup.DefaultIfEmpty()
                          group new { kpi, entry } by kpi.KPICategoryFk.KPICategoryName ?? "Uncategorized" into categoryGroup
                          select new
                          {
                              Category = categoryGroup.Key,
                              TotalKPIs = categoryGroup.Count(),
                              OnTarget = categoryGroup.Count(g => g.entry != null &&
                                  g.entry.DataValue >= g.entry.TargetValue),
                              NearTarget = categoryGroup.Count(g => g.entry != null &&
                                  g.entry.DataValue < g.entry.TargetValue &&
                                  g.entry.DataValue >= g.entry.TargetValue * 0.8m),
                              BelowTarget = categoryGroup.Count(g => g.entry != null &&
                                  g.entry.DataValue < g.entry.TargetValue * 0.8m),
                              AvgAchievement = categoryGroup.Average(g =>
                                  g.entry != null && g.entry.TargetValue > 0
                                  ? (g.entry.DataValue / g.entry.TargetValue * 100)
                                  : 0)
                          };

            foreach (var item in grouped)
            {
                var row = table.NewRow();
                row["Category"] = item.Category;
                row["TotalKPIs"] = item.TotalKPIs;
                row["OnTarget"] = item.OnTarget;
                row["NearTarget"] = item.NearTarget;
                row["BelowTarget"] = item.BelowTarget;
                row["AvgAchievement"] = item.AvgAchievement;
                table.Rows.Add(row);
            }

            return table;
        }
    }
}
```

---

#### 1.2 Create Dashboard Controller

**File:** `src/GRC.Web.Mvc/Areas/App/Controllers/KPIDashboardController.cs`

```csharp
using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using DevExpress.DashboardAspNetCore;
using DevExpress.DashboardCommon;
using DevExpress.DashboardWeb;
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

        /// <summary>
        /// Main KPI Dashboard View
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Get Dashboard Data (AJAX endpoint)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboardData(DateTime? fromDate, DateTime? toDate)
        {
            var performanceData = await _dataSource.GetKPIPerformanceData(fromDate, toDate);
            var summaryData = await _dataSource.GetKPISummaryData();

            return Json(new
            {
                performanceData = performanceData,
                summaryData = summaryData
            });
        }
    }
}
```

---

#### 1.3 Create Dashboard View

**File:** `src/GRC.Web.Mvc/Areas/App/Views/KPIDashboard/Index.cshtml`

```html
@using DevExpress.DashboardAspNetCore
@using DevExpress.DashboardWeb
@using GRC.Web.Areas.App.Startup

@{
    ViewBag.CurrentPageName = AppPageNames.Common.KPIs;
    var dashboardControl = Html.DevExpress().Dashboard("KPIDashboard")
        .Width("100%")
        .Height("1000px")
        .WorkingMode(DashboardWorkingMode.Viewer)
        .InitialDashboardId("KPIPerformanceDashboard");
}

@section Styles {
    <link rel="stylesheet" href="~/lib/devextreme/css/dx.common.css" />
    <link rel="stylesheet" href="~/lib/devextreme/css/dx.light.css" />
    <style>
        .dashboard-container {
            padding: 20px;
            background: #f8f9fa;
        }
        .dashboard-header {
            margin-bottom: 20px;
        }
        .filter-panel {
            background: white;
            padding: 15px;
            border-radius: 8px;
            margin-bottom: 20px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
    </style>
}

<div class="content d-flex flex-column flex-column-fluid">
    <div class="@(await GetContainerClass())">
        <div class="card card-custom gutter-b">
            <div class="card-header">
                <div class="card-title">
                    <h3 class="card-label">
                        <i class="fa fa-chart-line"></i> KPI Performance Dashboard
                    </h3>
                </div>
                <div class="card-toolbar">
                    <button class="btn btn-sm btn-primary" id="refreshDashboard">
                        <i class="fa fa-sync"></i> Refresh
                    </button>
                    <button class="btn btn-sm btn-success" id="exportDashboard">
                        <i class="fa fa-download"></i> Export
                    </button>
                </div>
            </div>
            <div class="card-body">
                <!-- Date Filter Panel -->
                <div class="filter-panel">
                    <div class="row">
                        <div class="col-md-4">
                            <label>From Date:</label>
                            <input type="date" id="fromDate" class="form-control" />
                        </div>
                        <div class="col-md-4">
                            <label>To Date:</label>
                            <input type="date" id="toDate" class="form-control" />
                        </div>
                        <div class="col-md-4" style="display: flex; align-items: flex-end;">
                            <button class="btn btn-primary" id="applyFilter">
                                <i class="fa fa-filter"></i> Apply Filter
                            </button>
                        </div>
                    </div>
                </div>

                <!-- DevExpress Dashboard -->
                <div id="dashboardContainer">
                    @dashboardControl
                </div>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script src="~/lib/devextreme/js/dx.all.js"></script>
    <script>
        $(function () {
            // Initialize date range (last 12 months)
            var toDate = new Date();
            var fromDate = new Date();
            fromDate.setFullYear(fromDate.getFullYear() - 1);

            $('#fromDate').val(fromDate.toISOString().split('T')[0]);
            $('#toDate').val(toDate.toISOString().split('T')[0]);

            // Refresh dashboard
            $('#refreshDashboard').click(function () {
                location.reload();
            });

            // Apply date filter
            $('#applyFilter').click(function () {
                var from = $('#fromDate').val();
                var to = $('#toDate').val();

                abp.ui.setBusy();
                $.ajax({
                    url: '/App/KPIDashboard/GetDashboardData',
                    type: 'GET',
                    data: { fromDate: from, toDate: to },
                    success: function (result) {
                        abp.notify.success('Dashboard data refreshed');
                        // Reload dashboard with new data
                        location.reload();
                    },
                    complete: function () {
                        abp.ui.clearBusy();
                    }
                });
            });

            // Export dashboard
            $('#exportDashboard').click(function () {
                var dashboard = $('#KPIDashboard').data('DashboardControl');
                if (dashboard) {
                    dashboard.exportToPdf();
                }
            });
        });
    </script>
}
```

---

## Part 2: DevExpress Reporting Integration

### Reports to Create

1. **KPI Summary Report** - Overview of all KPIs
2. **KPI Trend Report** - Historical trends
3. **KPI Performance Report** - Detailed performance analysis
4. **Department Comparison Report** - Cross-department comparison

---

### Implementation Details

#### 2.1 Create Report Data Source

**File:** `src/GRC.Application/KPIManagement/Dto/KPIReportDto.cs`

```csharp
using System;

namespace GRC.KPIManagement.Dtos
{
    /// <summary>
    /// DTO for KPI DevExpress Reports
    /// </summary>
    public class KPIReportDto
    {
        public int KPIId { get; set; }
        public string KPIName { get; set; }
        public string Category { get; set; }
        public string Department { get; set; }
        public string AssignedTo { get; set; }
        public string Unit { get; set; }
        public string Frequency { get; set; }
        public decimal? TargetValue { get; set; }
        public decimal? ActualValue { get; set; }
        public decimal Achievement { get; set; }
        public string RAGStatus { get; set; }
        public DateTime EntryDate { get; set; }
        public string Quarter { get; set; }
        public string Month { get; set; }
    }
}
```

---

#### 2.2 Add Report Method to App Service

**File:** `src/GRC.Application/KPIManagement/KPIsAppService.cs` (Add method)

```csharp
/// <summary>
/// Get KPI data for DevExpress Report
/// </summary>
public async Task<List<KPIReportDto>> GetKPIReportData(DateTime? fromDate, DateTime? toDate)
{
    fromDate = fromDate ?? DateTime.Now.AddYears(-1);
    toDate = toDate ?? DateTime.Now;

    var query = from kpi in _kpiRepository.GetAll()
                join entry in _kpiEntryRepository.GetAll()
                on kpi.Id equals entry.KPIId into entryGroup
                from entry in entryGroup.DefaultIfEmpty()
                where kpi.TenantId == AbpSession.TenantId
                    && (entry == null || (entry.EntryDate >= fromDate && entry.EntryDate <= toDate))
                select new KPIReportDto
                {
                    KPIId = kpi.Id,
                    KPIName = kpi.KPIName,
                    Category = kpi.KPICategoryFk.KPICategoryName ?? "Uncategorized",
                    Department = kpi.OrganizationUnitFk.DisplayName ?? "Not Assigned",
                    AssignedTo = kpi.AssignedToFk != null
                        ? kpi.AssignedToFk.Name + " " + kpi.AssignedToFk.Surname
                        : "Unassigned",
                    Unit = kpi.Unit,
                    Frequency = kpi.Frequency,
                    TargetValue = entry != null ? entry.TargetValue : null,
                    ActualValue = entry != null ? entry.DataValue : null,
                    Achievement = entry != null && entry.TargetValue != null && entry.TargetValue != 0
                        ? (decimal)((entry.DataValue / entry.TargetValue) * 100)
                        : 0,
                    RAGStatus = entry != null && entry.TargetValue != null && entry.TargetValue != 0
                        ? ((entry.DataValue / entry.TargetValue) * 100) >= 100 ? "Green"
                        : ((entry.DataValue / entry.TargetValue) * 100) >= 80 ? "Amber"
                        : "Red"
                        : "N/A",
                    EntryDate = entry != null ? entry.EntryDate : DateTime.MinValue,
                    Quarter = entry != null ? $"Q{((entry.EntryDate.Month - 1) / 3 + 1)} {entry.EntryDate.Year}" : "",
                    Month = entry != null ? entry.EntryDate.ToString("MMMM yyyy") : ""
                };

    return await Task.FromResult(query.ToList());
}
```

---

#### 2.3 Create Report Controller

**File:** `src/GRC.Web.Mvc/Areas/App/Controllers/KPIReportsController.cs`

```csharp
using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using DevExpress.XtraReports.UI;
using GRC.Application.KPIManagement;
using GRC.Authorization;
using GRC.KPIManagement;
using Microsoft.AspNetCore.Mvc;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_KPIs)]
    public class KPIReportsController : GRCControllerBase
    {
        private readonly IKPIsAppService _kpisAppService;

        public KPIReportsController(IKPIsAppService kpisAppService)
        {
            _kpisAppService = kpisAppService;
        }

        /// <summary>
        /// KPI Summary Report View
        /// </summary>
        public async Task<IActionResult> SummaryReport(DateTime? fromDate, DateTime? toDate)
        {
            var reportData = await _kpisAppService.GetKPIReportData(fromDate, toDate);

            // Create report instance (you'll design this in DevExpress Report Designer)
            var report = new XtraReport();
            // report.DataSource = reportData; // Set in view

            ViewBag.ReportData = reportData;
            ViewBag.FromDate = fromDate ?? DateTime.Now.AddYears(-1);
            ViewBag.ToDate = toDate ?? DateTime.Now;

            return View();
        }

        /// <summary>
        /// KPI Trend Report View
        /// </summary>
        public async Task<IActionResult> TrendReport(int? kpiId, DateTime? fromDate, DateTime? toDate)
        {
            var trendData = await _kpisAppService.GetKPITrendData(new GetKPITrendDataInput
            {
                KPIId = kpiId ?? 0,
                FromDate = fromDate ?? DateTime.Now.AddYears(-1),
                ToDate = toDate ?? DateTime.Now,
                Level = "Month"
            });

            ViewBag.TrendData = trendData;
            return View();
        }

        /// <summary>
        /// Department Comparison Report
        /// </summary>
        public async Task<IActionResult> DepartmentComparisonReport()
        {
            var reportData = await _kpisAppService.GetKPIReportData(null, null);
            ViewBag.ReportData = reportData;
            return View();
        }
    }
}
```

---

## Continue in next message...

This is getting long. Should I continue with:
- Part 2.4: Report View Files
- Part 3: Implementation Steps
- Part 4: Testing Guide
- Create dashboard JSON configuration

Or would you like me to proceed differently?
