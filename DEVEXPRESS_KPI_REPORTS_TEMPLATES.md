# 📄 DevExpress KPI Report Templates

**Project:** GRC Enterprise Application - NextLevel
**Date:** October 19, 2025
**DevExpress Version:** v22.1

---

## Report Views Implementation

### 2.4 Create Report View - KPI Summary Report

**File:** `src/GRC.Web.Mvc/Areas/App/Views/KPIReports/SummaryReport.cshtml`

```html
@using DevExpress.AspNetCore
@using DevExpress.AspNetCore.Reporting
@using GRC.Web.Areas.App.Startup

@{
    ViewBag.CurrentPageName = AppPageNames.Common.KPIs;
}

@section Styles {
    <link href="~/SmartAdmin1/css/dx-reporting-skeleton-screen.css" rel="stylesheet" />
    <style>
        .report-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px;
            border-radius: 8px 8px 0 0;
            margin-bottom: 0;
        }
        .report-filters {
            background: #f8f9fa;
            padding: 15px;
            border: 1px solid #dee2e6;
            margin-bottom: 20px;
        }
    </style>
}

@section HeaderScripts {
    <script src="~/SmartAdmin1/js/vendors.bundle.js" asp-append-version="true"></script>
    <script>
        function CustomizeMenuActions(s, e) {
            var itemDisabled = ko.observable(true);
            var reportPreview = s.GetReportPreview();

            if (reportPreview) {
                reportPreview.exportDisabled.subscribe(function (newValue) {
                    itemDisabled(newValue);
                });

                itemDisabled(reportPreview.exportDisabled());

                // Add custom "Send via Email" button
                var sendViaEmailItem = {
                    id: 'sendEmail',
                    imageClassName: 'dxrd-image-mail',
                    text: 'Send via Email',
                    visible: true,
                    disabled: itemDisabled,
                    clickAction: function () {
                        // Trigger email modal
                        $('#emailReportModal').modal('show');
                    }
                };
                e.Actions.push(sendViaEmailItem);

                // Add custom "Schedule" button
                var scheduleItem = {
                    id: 'scheduleReport',
                    imageClassName: 'dxrd-image-clock',
                    text: 'Schedule Report',
                    visible: true,
                    disabled: false,
                    clickAction: function () {
                        $('#scheduleReportModal').modal('show');
                    }
                };
                e.Actions.push(scheduleItem);
            }
        }
    </script>
}

<div class="content d-flex flex-column flex-column-fluid">
    <div class="@(await GetContainerClass())">
        <div class="card card-custom gutter-b">
            <!-- Report Header -->
            <div class="report-header">
                <h3><i class="fa fa-file-alt"></i> KPI Summary Report</h3>
                <p class="mb-0">Comprehensive overview of KPI performance across all categories</p>
            </div>

            <!-- Filter Panel -->
            <div class="report-filters">
                <form method="get" id="reportFilterForm">
                    <div class="row">
                        <div class="col-md-3">
                            <label>From Date:</label>
                            <input type="date" name="fromDate" class="form-control"
                                   value="@ViewBag.FromDate?.ToString("yyyy-MM-dd")" />
                        </div>
                        <div class="col-md-3">
                            <label>To Date:</label>
                            <input type="date" name="toDate" class="form-control"
                                   value="@ViewBag.ToDate?.ToString("yyyy-MM-dd")" />
                        </div>
                        <div class="col-md-3">
                            <label>Category:</label>
                            <select name="categoryId" class="form-control">
                                <option value="">All Categories</option>
                                <!-- Populate from backend -->
                            </select>
                        </div>
                        <div class="col-md-3" style="display: flex; align-items: flex-end;">
                            <button type="submit" class="btn btn-primary btn-block">
                                <i class="fa fa-filter"></i> Apply Filters
                            </button>
                        </div>
                    </div>
                </form>
            </div>

            <!-- DevExpress Report Viewer -->
            <div class="card-body">
                @{
                    var documentViewer = Html.DevExpress().WebDocumentViewer("KPISummaryReportViewer")
                        .Height("1000px")
                        .Bind("KPISummaryReport")  // Report name registered in backend
                        .ClientSideEvents(configure => {
                            configure.CustomizeMenuActions("CustomizeMenuActions");
                        });
                }
                @documentViewer
            </div>
        </div>
    </div>
</div>

<!-- Email Report Modal -->
<div class="modal fade" id="emailReportModal" tabindex="-1">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">Send Report via Email</h5>
                <button type="button" class="close" data-dismiss="modal">&times;</button>
            </div>
            <div class="modal-body">
                <div class="form-group">
                    <label>Recipients (comma-separated):</label>
                    <input type="text" id="emailRecipients" class="form-control"
                           placeholder="user1@example.com, user2@example.com" />
                </div>
                <div class="form-group">
                    <label>Subject:</label>
                    <input type="text" id="emailSubject" class="form-control"
                           value="KPI Summary Report - @DateTime.Now.ToString("MMM dd, yyyy")" />
                </div>
                <div class="form-group">
                    <label>Message:</label>
                    <textarea id="emailMessage" class="form-control" rows="3"
                              placeholder="Please find the attached KPI summary report..."></textarea>
                </div>
                <div class="form-group">
                    <label>Format:</label>
                    <select id="emailFormat" class="form-control">
                        <option value="pdf">PDF</option>
                        <option value="xlsx">Excel</option>
                        <option value="docx">Word</option>
                    </select>
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
                <button type="button" class="btn btn-primary" id="sendEmailBtn">
                    <i class="fa fa-paper-plane"></i> Send Email
                </button>
            </div>
        </div>
    </div>
</div>

<!-- Schedule Report Modal -->
<div class="modal fade" id="scheduleReportModal" tabindex="-1">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <h5 class="modal-title">Schedule Report</h5>
                <button type="button" class="close" data-dismiss="modal">&times;</button>
            </div>
            <div class="modal-body">
                <div class="form-group">
                    <label>Frequency:</label>
                    <select id="scheduleFrequency" class="form-control">
                        <option value="daily">Daily</option>
                        <option value="weekly">Weekly</option>
                        <option value="monthly" selected>Monthly</option>
                        <option value="quarterly">Quarterly</option>
                    </select>
                </div>
                <div class="form-group">
                    <label>Recipients:</label>
                    <input type="text" id="scheduleRecipients" class="form-control" />
                </div>
                <div class="form-group">
                    <label>Start Date:</label>
                    <input type="date" id="scheduleStartDate" class="form-control" />
                </div>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
                <button type="button" class="btn btn-success" id="saveScheduleBtn">
                    <i class="fa fa-save"></i> Save Schedule
                </button>
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        $(function () {
            // Send email functionality
            $('#sendEmailBtn').click(function () {
                var recipients = $('#emailRecipients').val();
                var subject = $('#emailSubject').val();
                var message = $('#emailMessage').val();
                var format = $('#emailFormat').val();

                if (!recipients) {
                    abp.message.error('Please enter at least one recipient');
                    return;
                }

                abp.ui.setBusy();
                $.ajax({
                    url: '/App/KPIReports/SendReportEmail',
                    type: 'POST',
                    data: {
                        recipients: recipients,
                        subject: subject,
                        message: message,
                        format: format
                    },
                    success: function () {
                        abp.notify.success('Report sent successfully');
                        $('#emailReportModal').modal('hide');
                    },
                    error: function () {
                        abp.message.error('Failed to send report');
                    },
                    complete: function () {
                        abp.ui.clearBusy();
                    }
                });
            });

            // Save schedule functionality
            $('#saveScheduleBtn').click(function () {
                var frequency = $('#scheduleFrequency').val();
                var recipients = $('#scheduleRecipients').val();
                var startDate = $('#scheduleStartDate').val();

                abp.ui.setBusy();
                $.ajax({
                    url: '/App/KPIReports/ScheduleReport',
                    type: 'POST',
                    data: {
                        frequency: frequency,
                        recipients: recipients,
                        startDate: startDate
                    },
                    success: function () {
                        abp.notify.success('Report scheduled successfully');
                        $('#scheduleReportModal').modal('hide');
                    },
                    complete: function () {
                        abp.ui.clearBusy();
                    }
                });
            });
        });
    </script>
}
```

---

### 2.5 Create Report View - KPI Trend Report

**File:** `src/GRC.Web.Mvc/Areas/App/Views/KPIReports/TrendReport.cshtml`

```html
@using DevExpress.AspNetCore
@using DevExpress.AspNetCore.Reporting
@using GRC.Web.Areas.App.Startup

@{
    ViewBag.CurrentPageName = AppPageNames.Common.KPIs;
}

@section Styles {
    <link href="~/SmartAdmin1/css/dx-reporting-skeleton-screen.css" rel="stylesheet" />
    <style>
        .kpi-selector {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            margin-bottom: 20px;
        }
        .trend-chart-preview {
            height: 300px;
            margin-bottom: 20px;
        }
    </style>
}

<div class="content d-flex flex-column flex-column-fluid">
    <div class="@(await GetContainerClass())">
        <!-- KPI Selector -->
        <div class="kpi-selector">
            <h4><i class="fa fa-chart-line"></i> Select KPI for Trend Analysis</h4>
            <div class="row mt-3">
                <div class="col-md-4">
                    <label>KPI:</label>
                    <select id="kpiSelector" class="form-control">
                        <option value="">Select KPI...</option>
                        <!-- Populated dynamically -->
                    </select>
                </div>
                <div class="col-md-3">
                    <label>From Date:</label>
                    <input type="date" id="trendFromDate" class="form-control" />
                </div>
                <div class="col-md-3">
                    <label>To Date:</label>
                    <input type="date" id="trendToDate" class="form-control" />
                </div>
                <div class="col-md-2" style="display: flex; align-items: flex-end;">
                    <button id="generateTrendReport" class="btn btn-primary btn-block">
                        <i class="fa fa-chart-bar"></i> Generate
                    </button>
                </div>
            </div>
        </div>

        <!-- Report Card -->
        <div class="card card-custom gutter-b">
            <div class="card-header">
                <h3 class="card-title">
                    <i class="fa fa-chart-area"></i> KPI Trend Analysis Report
                </h3>
                <div class="card-toolbar">
                    <button class="btn btn-sm btn-success" id="exportTrendReport">
                        <i class="fa fa-download"></i> Export
                    </button>
                </div>
            </div>
            <div class="card-body">
                @{
                    var trendViewer = Html.DevExpress().WebDocumentViewer("KPITrendReportViewer")
                        .Height("900px")
                        .Bind("KPITrendReport");
                }
                @trendViewer
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        $(function () {
            // Load KPIs for dropdown
            loadKPIList();

            // Generate report
            $('#generateTrendReport').click(function () {
                var kpiId = $('#kpiSelector').val();
                var fromDate = $('#trendFromDate').val();
                var toDate = $('#trendToDate').val();

                if (!kpiId) {
                    abp.message.error('Please select a KPI');
                    return;
                }

                window.location.href = '/App/KPIReports/TrendReport?kpiId=' + kpiId +
                    '&fromDate=' + fromDate + '&toDate=' + toDate;
            });

            function loadKPIList() {
                $.ajax({
                    url: '/api/services/app/KPIs/GetAll',
                    type: 'GET',
                    success: function (result) {
                        var $select = $('#kpiSelector');
                        $select.empty();
                        $select.append('<option value="">Select KPI...</option>');

                        result.items.forEach(function (kpi) {
                            $select.append('<option value="' + kpi.id + '">' +
                                kpi.kpiName + ' (' + kpi.unit + ')</option>');
                        });
                    }
                });
            }
        });
    </script>
}
```

---

### 2.6 Create Report View - Department Comparison Report

**File:** `src/GRC.Web.Mvc/Areas/App/Views/KPIReports/DepartmentComparisonReport.cshtml`

```html
@using DevExpress.AspNetCore
@using DevExpress.AspNetCore.Reporting
@using GRC.Web.Areas.App.Startup

@{
    ViewBag.CurrentPageName = AppPageNames.Common.KPIs;
}

@section Styles {
    <link href="~/SmartAdmin1/css/dx-reporting-skeleton-screen.css" rel="stylesheet" />
    <style>
        .comparison-summary {
            display: flex;
            justify-content: space-around;
            margin-bottom: 20px;
        }
        .summary-card {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
            text-align: center;
            flex: 1;
            margin: 0 10px;
        }
        .summary-card h3 {
            font-size: 2rem;
            margin: 10px 0;
            color: #3498db;
        }
        .summary-card p {
            color: #7f8c8d;
            margin: 0;
        }
    </style>
}

<div class="content d-flex flex-column flex-column-fluid">
    <div class="@(await GetContainerClass())">
        <!-- Summary Cards -->
        <div class="comparison-summary">
            <div class="summary-card">
                <p>Total Departments</p>
                <h3 id="totalDepartments">-</h3>
                <small>Being tracked</small>
            </div>
            <div class="summary-card">
                <p>Top Performer</p>
                <h3 id="topDepartment" style="font-size: 1.2rem; color: #2ecc71;">-</h3>
                <small id="topScore">-</small>
            </div>
            <div class="summary-card">
                <p>Needs Attention</p>
                <h3 id="bottomDepartment" style="font-size: 1.2rem; color: #e74c3c;">-</h3>
                <small id="bottomScore">-</small>
            </div>
            <div class="summary-card">
                <p>Average Achievement</p>
                <h3 id="avgAchievement">-</h3>
                <small>Across all departments</small>
            </div>
        </div>

        <!-- Report Card -->
        <div class="card card-custom gutter-b">
            <div class="card-header">
                <h3 class="card-title">
                    <i class="fa fa-building"></i> Department KPI Comparison Report
                </h3>
                <div class="card-toolbar">
                    <div class="btn-group">
                        <button class="btn btn-sm btn-light-primary" data-view="chart">
                            <i class="fa fa-chart-bar"></i> Chart View
                        </button>
                        <button class="btn btn-sm btn-light-primary active" data-view="table">
                            <i class="fa fa-table"></i> Table View
                        </button>
                    </div>
                </div>
            </div>
            <div class="card-body">
                @{
                    var comparisonViewer = Html.DevExpress().WebDocumentViewer("DepartmentComparisonViewer")
                        .Height("900px")
                        .Bind("DepartmentComparisonReport");
                }
                @comparisonViewer
            </div>
        </div>
    </div>
</div>

@section Scripts {
    <script>
        $(function () {
            // Load summary statistics
            loadDepartmentSummary();

            function loadDepartmentSummary() {
                $.ajax({
                    url: '/App/KPIReports/GetDepartmentSummary',
                    type: 'GET',
                    success: function (result) {
                        $('#totalDepartments').text(result.totalDepartments);
                        $('#topDepartment').text(result.topDepartment);
                        $('#topScore').text(result.topScore + '% achievement');
                        $('#bottomDepartment').text(result.bottomDepartment);
                        $('#bottomScore').text(result.bottomScore + '% achievement');
                        $('#avgAchievement').text(result.avgAchievement + '%');
                    }
                });
            }

            // View toggle
            $('[data-view]').click(function () {
                $('[data-view]').removeClass('active');
                $(this).addClass('active');
                // Implement view switching logic
            });
        });
    </script>
}
```

---

## Part 3: Implementation Steps

### Step 1: Install Required Packages

```bash
# Open Package Manager Console in Visual Studio
# Target: GRC.Web.Mvc project

Install-Package DevExpress.AspNetCore.Dashboard -Version 22.1.3
Install-Package DevExpress.DashboardCommon -Version 22.1.3
```

### Step 2: Register Dashboard Services

**File:** `src/GRC.Web.Mvc/Startup/Startup.cs`

Add to `ConfigureServices` method:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    // ... existing code ...

    // DevExpress Dashboard
    services.AddDevExpressControls();
    services.AddScoped<DashboardConfigurator>((serviceProvider) => {
        var configurator = new DashboardConfigurator();
        configurator.SetDashboardStorage(serviceProvider.GetService<IDashboardStorage>());
        configurator.SetConnectionStringsProvider(serviceProvider.GetService<IDashboardConnectionStringsProvider>());
        return configurator;
    });

    // Register KPI Dashboard Data Source
    services.AddScoped<KPIDashboardDataSource>();
}
```

Add to `Configure` method:

```csharp
public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
{
    // ... existing code ...

    app.UseDevExpressControls();

    // ... rest of code ...
}
```

---

### Step 3: Create Dashboard Definition File

**File:** `src/GRC.Web.Mvc/App_Data/Dashboards/KPIPerformanceDashboard.xml`

```xml
<?xml version="1.0" encoding="utf-8"?>
<Dashboard>
  <Title Text="KPI Performance Dashboard" />
  <DataSources>
    <SqlDataSource Name="KPIData">
      <Connection Name="Default" />
      <Query Name="KPIPerformance">
        SELECT * FROM KPIEntries
        INNER JOIN KPIs ON KPIEntries.KPIId = KPIs.Id
        WHERE KPIEntries.EntryDate >= DATEADD(YEAR, -1, GETDATE())
      </Query>
    </SqlDataSource>
  </DataSources>

  <Items>
    <!-- KPI Scorecard -->
    <Card Name="KPIScorecard" DataSource="KPIData" DataMember="KPIPerformance">
      <Series>
        <Measure DataMember="Achievement" />
      </Series>
      <LayoutOptions>
        <GridLayoutOptions Row="0" Column="0" ColumnSpan="2" />
      </LayoutOptions>
    </Card>

    <!-- Trend Chart -->
    <Chart Name="TrendChart" DataSource="KPIData" DataMember="KPIPerformance">
      <SeriesDimensions>
        <Dimension DataMember="KPIName" />
      </SeriesDimensions>
      <Arguments>
        <Dimension DataMember="EntryDate" DateTimeGroupInterval="MonthYear" />
      </Arguments>
      <Panes>
        <ChartPane Name="MainPane">
          <Series>
            <SimpleSeries SeriesType="Line">
              <Value>
                <Measure DataMember="ActualValue" />
              </Value>
            </SimpleSeries>
          </Series>
        </ChartPane>
      </Panes>
      <LayoutOptions>
        <GridLayoutOptions Row="1" Column="0" ColumnSpan="4" />
      </LayoutOptions>
    </Chart>

    <!-- Performance Grid -->
    <Grid Name="PerformanceGrid" DataSource="KPIData" DataMember="KPIPerformance">
      <Columns>
        <GridDimensionColumn>
          <Dimension DataMember="KPIName" />
        </GridDimensionColumn>
        <GridDimensionColumn>
          <Dimension DataMember="Category" />
        </GridDimensionColumn>
        <GridMeasureColumn>
          <Measure DataMember="ActualValue" />
        </GridMeasureColumn>
        <GridMeasureColumn>
          <Measure DataMember="TargetValue" />
        </GridMeasureColumn>
        <GridMeasureColumn>
          <Measure DataMember="Achievement" />
        </GridMeasureColumn>
      </Columns>
      <LayoutOptions>
        <GridLayoutOptions Row="2" Column="0" ColumnSpan="4" />
      </LayoutOptions>
    </Grid>

    <!-- RAG Status Pie Chart -->
    <Pies Name="RAGPieChart" DataSource="KPIData" DataMember="KPIPerformance">
      <Arguments>
        <Dimension DataMember="RAGStatus" />
      </Arguments>
      <Panes>
        <PiePane>
          <Series>
            <SimpleSeries>
              <Value>
                <Measure SummaryType="Count" />
              </Value>
            </SimpleSeries>
          </Series>
        </PiePane>
      </Panes>
      <LayoutOptions>
        <GridLayoutOptions Row="0" Column="2" ColumnSpan="2" />
      </LayoutOptions>
    </Pies>
  </Items>

  <LayoutOptions>
    <LayoutGroup Weight="100">
      <GridLayoutOptions RowCount="3" ColumnCount="4" />
    </LayoutGroup>
  </LayoutOptions>
</Dashboard>
```

---

### Step 4: Add Navigation Menu Items

**File:** `src/GRC.Core/Localization/GRC/GRC.xml`

Add entries:

```xml
<text name="KPIDashboard">KPI Dashboard</text>
<text name="KPIReports">KPI Reports</text>
<text name="KPISummaryReport">Summary Report</text>
<text name="KPITrendReport">Trend Analysis</text>
<text name="DepartmentComparisonReport">Department Comparison</text>
```

**File:** `src/GRC.Web.Mvc/Areas/App/Startup/AppPageNames.cs`

```csharp
public class AppPageNames
{
    public const string KPIDashboard = "KPIDashboard";
    public const string KPIReports = "KPIReports";
    public const string KPISummaryReport = "KPISummaryReport";
    public const string KPITrendReport = "KPITrendReport";
    public const string DepartmentComparisonReport = "DepartmentComparisonReport";
}
```

**File:** `src/GRC.Web.Mvc/Areas/App/Startup/AppNavigationProvider.cs`

```csharp
.AddItem(new MenuItemDefinition(
    AppPageNames.KPIDashboard,
    L("KPIDashboard"),
    url: "App/KPIDashboard",
    icon: "flaticon-analytics",
    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPIs)
))
.AddItem(new MenuItemDefinition(
    AppPageNames.KPIReports,
    L("KPIReports"),
    icon: "flaticon-file-2",
    permissionDependency: new SimplePermissionDependency(AppPermissions.Pages_KPIs)
)
    .AddItem(new MenuItemDefinition(
        AppPageNames.KPISummaryReport,
        L("KPISummaryReport"),
        url: "App/KPIReports/SummaryReport"
    ))
    .AddItem(new MenuItemDefinition(
        AppPageNames.KPITrendReport,
        L("KPITrendReport"),
        url: "App/KPIReports/TrendReport"
    ))
    .AddItem(new MenuItemDefinition(
        AppPageNames.DepartmentComparisonReport,
        L("DepartmentComparisonReport"),
        url: "App/KPIReports/DepartmentComparisonReport"
    ))
)
```

---

## Part 4: Testing Guide

### Test Scenario 1: Dashboard Functionality

**Steps:**
1. Navigate to **KPI Dashboard** from menu
2. Verify dashboard loads with data
3. Test date range filter
4. Verify real-time data updates
5. Test export to PDF functionality

**Expected Results:**
- ✅ Dashboard displays KPI scorecards
- ✅ Charts show trend data
- ✅ Filters work correctly
- ✅ Export generates PDF file

---

### Test Scenario 2: Summary Report

**Steps:**
1. Navigate to **KPI Reports > Summary Report**
2. Select date range
3. Apply filters
4. View report
5. Test email functionality
6. Test schedule functionality

**Expected Results:**
- ✅ Report displays all KPIs in selected period
- ✅ Filters apply correctly
- ✅ Email sends successfully
- ✅ Schedule saves successfully

---

### Test Scenario 3: Trend Report

**Steps:**
1. Navigate to **KPI Reports > Trend Analysis**
2. Select a KPI from dropdown
3. Select date range
4. Generate report
5. Verify trend line chart
6. Export to Excel

**Expected Results:**
- ✅ KPI dropdown populates
- ✅ Trend chart displays historical data
- ✅ Export generates Excel file

---

### Test Scenario 4: Department Comparison

**Steps:**
1. Navigate to **KPI Reports > Department Comparison**
2. View summary statistics
3. Toggle between chart and table view
4. Export report

**Expected Results:**
- ✅ Summary cards show correct data
- ✅ View toggle works
- ✅ Export successful

---

## Continue to next file...

Should I continue with:
- Part 5: Troubleshooting Guide
- Part 6: Advanced Features (Custom Dashboard Widgets)
- Create the actual report definition files (.repx)
- Create sample dashboard configurations

