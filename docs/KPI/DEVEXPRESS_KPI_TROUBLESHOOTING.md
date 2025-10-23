# 🔧 DevExpress KPI Integration - Troubleshooting & Advanced Guide

**Project:** GRC Enterprise Application - NextLevel
**Date:** October 19, 2025

---

## Part 5: Troubleshooting Guide

### Common Issues and Solutions

#### Issue 1: Dashboard Not Loading

**Symptoms:**
- Blank screen when navigating to KPI Dashboard
- Error: "Dashboard not found"

**Solutions:**

1. **Check Dashboard Registration:**
```csharp
// In Startup.cs ConfigureServices
services.AddDevExpressControls();
services.AddScoped<DashboardConfigurator>();
```

2. **Verify Dashboard File Location:**
```
src/GRC.Web.Mvc/App_Data/Dashboards/KPIPerformanceDashboard.xml
```

3. **Check Permissions:**
```csharp
[AbpMvcAuthorize(AppPermissions.Pages_KPIs)]
```

4. **Browser Console Check:**
```javascript
// Look for JavaScript errors
F12 > Console
// Common errors:
// - DevExpress scripts not loaded
// - SignalR connection failed
```

---

#### Issue 2: Report Data Not Displaying

**Symptoms:**
- Report viewer loads but shows no data
- "No data to display" message

**Solutions:**

1. **Verify Data Source Connection:**
```csharp
// In KPIsAppService.cs
var data = await GetKPIReportData(fromDate, toDate);
// Add logging
Logger.Info($"Report data count: {data.Count}");
```

2. **Check SQL Query:**
```sql
-- Test query directly in SSMS
SELECT * FROM KPIEntries
INNER JOIN KPIs ON KPIEntries.KPIId = KPIs.Id
WHERE KPIEntries.EntryDate >= DATEADD(YEAR, -1, GETDATE())
```

3. **Verify Tenant Filtering:**
```csharp
where kpi.TenantId == AbpSession.TenantId  // Must match current user's tenant
```

4. **Date Range Issues:**
```csharp
// Ensure dates are not null
fromDate = fromDate ?? DateTime.Now.AddYears(-1);
toDate = toDate ?? DateTime.Now;
```

---

#### Issue 3: Performance Issues (Slow Loading)

**Symptoms:**
- Dashboard/Report takes >10 seconds to load
- Browser becomes unresponsive

**Solutions:**

1. **Apply Database Indexes (CRITICAL):**
```bash
# Run the fixed SQL index script
sqlcmd -S YourServer -d YourDB -i AddKPIPerformanceIndexes.sql
```

2. **Limit Date Range:**
```csharp
// Don't load more than 2 years of data at once
var maxDate = toDate ?? DateTime.Now;
var minDate = fromDate ?? maxDate.AddYears(-2);
```

3. **Add Pagination to Large Datasets:**
```csharp
var query = _kpiEntryRepository.GetAll()
    .Where(/* filters */)
    .OrderByDescending(e => e.EntryDate)
    .Take(1000);  // Limit to 1000 records
```

4. **Enable Caching:**
```csharp
[OutputCache(Duration = 300)] // 5 minutes
public async Task<IActionResult> SummaryReport(...)
```

---

#### Issue 4: Export to PDF Fails

**Symptoms:**
- Export button doesn't work
- Error: "Failed to export document"

**Solutions:**

1. **Check DevExpress License:**
```csharp
// In Startup.cs
DevExpress.XtraReports.Configuration.Settings.Default.UserDesignerOptions.DataBindingMode =
    DevExpress.XtraReports.UI.DataBindingMode.Expressions;
```

2. **Verify Export Permissions:**
```javascript
// In view
reportPreview.exportDisabled.subscribe(function(newValue) {
    itemDisabled(newValue);  // Should be false
});
```

3. **Memory Issues (Large Reports):**
```csharp
// In appsettings.json
"Kestrel": {
  "Limits": {
    "MaxRequestBodySize": 52428800  // 50 MB
  }
}
```

---

#### Issue 5: Email Functionality Not Working

**Symptoms:**
- Email button visible but nothing happens
- Emails not received

**Solutions:**

1. **Configure SMTP Settings:**
```json
// In appsettings.json
"Email": {
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "EnableSsl": true,
    "UseDefaultCredentials": false,
    "Domain": "",
    "UserName": "your-email@gmail.com",
    "Password": "your-app-password"
  },
  "DefaultFromAddress": "noreply@yourdomain.com",
  "DefaultFromDisplayName": "GRC KPI Reports"
}
```

2. **Implement Email Sending:**
```csharp
// In KPIReportsController.cs
[HttpPost]
public async Task<IActionResult> SendReportEmail(string recipients, string subject, string message, string format)
{
    try
    {
        var reportData = await _kpisAppService.GetKPIReportData(null, null);

        // Generate report
        var report = new XtraReport();
        report.DataSource = reportData;

        // Export to byte array
        byte[] pdfBytes;
        using (var ms = new MemoryStream())
        {
            report.ExportToPdf(ms);
            pdfBytes = ms.ToArray();
        }

        // Send email
        await _emailSender.SendAsync(
            recipients,
            subject,
            message,
            isBodyHtml: true,
            new[] { new EmailAttachment("KPI_Report.pdf", pdfBytes) }
        );

        return Json(new { success = true });
    }
    catch (Exception ex)
    {
        Logger.Error("Failed to send report email", ex);
        return Json(new { success = false, error = ex.Message });
    }
}
```

3. **Test Email Configuration:**
```csharp
// Create test endpoint
[HttpGet]
public async Task<IActionResult> TestEmail()
{
    await _emailSender.SendAsync(
        "test@example.com",
        "Test Email",
        "This is a test email from KPI module"
    );
    return Content("Email sent - check inbox");
}
```

---

## Part 6: Advanced Features

### Custom Dashboard Widgets

#### 6.1 Create KPI Gauge Widget

**File:** `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIDashboard/KPIGaugeWidget.js`

```javascript
/**
 * Custom KPI Gauge Widget for DevExpress Dashboard
 */

(function() {
    var KPIGaugeWidget = function(element, options) {
        this.element = element;
        this.options = options;
        this.init();
    };

    KPIGaugeWidget.prototype = {
        init: function() {
            this.createGauge();
            this.loadData();
        },

        createGauge: function() {
            var self = this;

            this.gauge = $(this.element).dxCircularGauge({
                scale: {
                    startValue: 0,
                    endValue: 100,
                    tickInterval: 10,
                    label: {
                        customizeText: function(arg) {
                            return arg.valueText + '%';
                        }
                    }
                },
                rangeContainer: {
                    palette: 'pastel',
                    ranges: [
                        { startValue: 0, endValue: 60, color: '#e74c3c' },      // Red
                        { startValue: 60, endValue: 80, color: '#f39c12' },     // Orange
                        { startValue: 80, endValue: 100, color: '#2ecc71' }     // Green
                    ]
                },
                value: 0,
                valueIndicator: {
                    type: 'rectangleNeedle',
                    color: '#2c3e50'
                },
                title: {
                    text: this.options.kpiName,
                    font: { size: 18 }
                },
                subvalues: [this.options.targetValue],
                subtitle: {
                    text: 'Target: ' + this.options.targetValue + '%',
                    font: { size: 12, color: '#7f8c8d' }
                }
            }).dxCircularGauge('instance');
        },

        loadData: function() {
            var self = this;

            $.ajax({
                url: '/api/services/app/KPIs/GetKPIValue',
                type: 'GET',
                data: {
                    kpiId: this.options.kpiId,
                    calculationDate: new Date()
                },
                success: function(result) {
                    var achievement = (result / self.options.targetValue) * 100;
                    self.gauge.value(achievement);

                    // Animate gauge
                    self.animateValue(0, achievement, 1000);
                }
            });
        },

        animateValue: function(start, end, duration) {
            var self = this;
            var range = end - start;
            var current = start;
            var increment = end > start ? 1 : -1;
            var stepTime = Math.abs(Math.floor(duration / range));

            var timer = setInterval(function() {
                current += increment;
                self.gauge.value(current);
                if (current == end) {
                    clearInterval(timer);
                }
            }, stepTime);
        },

        refresh: function() {
            this.loadData();
        }
    };

    // Register as jQuery plugin
    $.fn.kpiGaugeWidget = function(options) {
        return this.each(function() {
            var $this = $(this);
            var widget = $this.data('kpiGaugeWidget');

            if (!widget) {
                widget = new KPIGaugeWidget(this, options);
                $this.data('kpiGaugeWidget', widget);
            }

            return widget;
        });
    };
})();
```

**Usage:**
```html
<div id="kpiGauge1"></div>

<script>
    $('#kpiGauge1').kpiGaugeWidget({
        kpiId: 123,
        kpiName: 'Customer Satisfaction',
        targetValue: 85
    });
</script>
```

---

#### 6.2 Create KPI Sparkline Widget

**File:** `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIDashboard/KPISparklineWidget.js`

```javascript
/**
 * KPI Sparkline Widget - Mini trend chart
 */

(function() {
    var KPISparklineWidget = function(element, options) {
        this.element = element;
        this.options = options;
        this.init();
    };

    KPISparklineWidget.prototype = {
        init: function() {
            this.createSparkline();
            this.loadData();
        },

        createSparkline: function() {
            var container = $(this.element);
            container.html(`
                <div class="kpi-sparkline-container">
                    <div class="kpi-sparkline-header">
                        <h5>${this.options.kpiName}</h5>
                        <span class="kpi-value">-</span>
                    </div>
                    <div class="kpi-sparkline-chart"></div>
                    <div class="kpi-sparkline-footer">
                        <small>Last 30 days</small>
                        <small class="trend-indicator"></small>
                    </div>
                </div>
            `);

            this.chart = container.find('.kpi-sparkline-chart').dxSparkline({
                dataSource: [],
                argumentField: 'date',
                valueField: 'value',
                type: 'area',
                lineColor: '#3498db',
                lineWidth: 2,
                showMinMax: true,
                tooltip: {
                    enabled: true,
                    customizeTooltip: function(arg) {
                        return {
                            text: arg.valueText + ' on ' + arg.argumentText
                        };
                    }
                }
            }).dxSparkline('instance');
        },

        loadData: function() {
            var self = this;

            $.ajax({
                url: '/api/services/app/KPIs/GetKPITrendData',
                type: 'GET',
                data: {
                    kpiId: this.options.kpiId,
                    level: 'Day',
                    fromDate: new Date(Date.now() - 30 * 24 * 60 * 60 * 1000),
                    toDate: new Date()
                },
                success: function(result) {
                    var data = result.actualValues.map(function(item) {
                        return {
                            date: new Date(item[0]),
                            value: item[1]
                        };
                    });

                    self.chart.option('dataSource', data);

                    // Update current value
                    var latestValue = data[data.length - 1].value;
                    $(self.element).find('.kpi-value').text(latestValue.toFixed(2));

                    // Calculate trend
                    var firstValue = data[0].value;
                    var trend = ((latestValue - firstValue) / firstValue * 100).toFixed(1);
                    var trendIndicator = $(self.element).find('.trend-indicator');

                    if (trend > 0) {
                        trendIndicator.html('<i class="fa fa-arrow-up text-success"></i> +' + trend + '%');
                    } else if (trend < 0) {
                        trendIndicator.html('<i class="fa fa-arrow-down text-danger"></i> ' + trend + '%');
                    } else {
                        trendIndicator.html('<i class="fa fa-minus text-muted"></i> 0%');
                    }
                }
            });
        }
    };

    $.fn.kpiSparklineWidget = function(options) {
        return this.each(function() {
            var widget = new KPISparklineWidget(this, options);
            $(this).data('kpiSparklineWidget', widget);
        });
    };
})();
```

**CSS:**
```css
.kpi-sparkline-container {
    background: white;
    padding: 15px;
    border-radius: 8px;
    box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    margin-bottom: 15px;
}

.kpi-sparkline-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 10px;
}

.kpi-sparkline-header h5 {
    margin: 0;
    font-size: 14px;
    color: #2c3e50;
}

.kpi-value {
    font-size: 24px;
    font-weight: bold;
    color: #3498db;
}

.kpi-sparkline-chart {
    height: 60px;
    margin: 10px 0;
}

.kpi-sparkline-footer {
    display: flex;
    justify-content: space-between;
    font-size: 12px;
    color: #7f8c8d;
}
```

---

#### 6.3 Create Real-Time KPI Dashboard with SignalR

**File:** `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIDashboard/RealTimeDashboard.js`

```javascript
/**
 * Real-Time KPI Dashboard with SignalR Updates
 */

var RealTimeKPIDashboard = (function() {
    var connection;
    var widgets = [];

    function init() {
        initializeSignalR();
        createWidgets();
        startDataRefresh();
    }

    function initializeSignalR() {
        connection = new signalR.HubConnectionBuilder()
            .withUrl('/signalr-kpihub')
            .withAutomaticReconnect()
            .build();

        connection.on('DashboardUpdate', function(data) {
            handleDashboardUpdate(data);
        });

        connection.on('KPIValueUpdate', function(kpiId, newValue) {
            updateKPIWidget(kpiId, newValue);
        });

        connection.start()
            .then(function() {
                console.log('SignalR connected - Real-time dashboard active');
                connection.invoke('JoinDashboardGroup');
            })
            .catch(function(err) {
                console.error('SignalR connection error:', err);
            });
    }

    function createWidgets() {
        // Get KPIs to monitor
        $.ajax({
            url: '/api/services/app/KPIs/GetAll',
            type: 'GET',
            data: { MaxResultCount: 10 },
            success: function(result) {
                var container = $('#realTimeDashboard');
                container.empty();

                result.items.forEach(function(kpi, index) {
                    var widgetHtml = `
                        <div class="col-md-4">
                            <div class="kpi-widget" id="kpi-widget-${kpi.id}">
                                <div class="kpi-header">
                                    <h5>${kpi.kpiName}</h5>
                                    <span class="badge badge-${getRAGBadgeClass(kpi.ragStatus)}">
                                        ${kpi.ragStatus || 'N/A'}
                                    </span>
                                </div>
                                <div class="kpi-body">
                                    <div class="kpi-value-display">
                                        <span class="current-value">-</span>
                                        <span class="target-value">/ ${kpi.targetValue || '-'}</span>
                                    </div>
                                    <div class="kpi-mini-chart" id="mini-chart-${kpi.id}"></div>
                                </div>
                                <div class="kpi-footer">
                                    <small>Last updated: <span class="last-update">-</span></small>
                                </div>
                            </div>
                        </div>
                    `;

                    container.append(widgetHtml);

                    // Create mini chart
                    $(`#mini-chart-${kpi.id}`).kpiSparklineWidget({
                        kpiId: kpi.id,
                        kpiName: kpi.kpiName
                    });

                    widgets.push({
                        id: kpi.id,
                        element: $(`#kpi-widget-${kpi.id}`)
                    });
                });
            }
        });
    }

    function handleDashboardUpdate(data) {
        if (data.Type === 'KPICalculationProgress') {
            updateProgressIndicator(data.Data);
        } else if (data.Type === 'KPIValueChanged') {
            updateKPIWidget(data.Data.KPIId, data.Data.NewValue);
        }
    }

    function updateKPIWidget(kpiId, newValue) {
        var widget = widgets.find(w => w.id === kpiId);
        if (widget) {
            widget.element.find('.current-value')
                .text(newValue)
                .addClass('highlight-update');

            setTimeout(function() {
                widget.element.find('.current-value').removeClass('highlight-update');
            }, 2000);

            widget.element.find('.last-update').text(moment().format('HH:mm:ss'));

            // Refresh sparkline
            var sparklineWidget = widget.element.find('.kpi-mini-chart').data('kpiSparklineWidget');
            if (sparklineWidget) {
                sparklineWidget.loadData();
            }
        }
    }

    function startDataRefresh() {
        // Refresh all widgets every 5 minutes
        setInterval(function() {
            widgets.forEach(function(widget) {
                var sparklineWidget = widget.element.find('.kpi-mini-chart').data('kpiSparklineWidget');
                if (sparklineWidget) {
                    sparklineWidget.loadData();
                }
            });
        }, 5 * 60 * 1000);
    }

    function getRAGBadgeClass(status) {
        switch(status) {
            case 'Green': return 'success';
            case 'Amber': return 'warning';
            case 'Red': return 'danger';
            default: return 'secondary';
        }
    }

    return {
        init: init
    };
})();

// Initialize on page load
$(document).ready(function() {
    RealTimeKPIDashboard.init();
});
```

**CSS:**
```css
.kpi-widget {
    background: white;
    border-radius: 8px;
    padding: 20px;
    box-shadow: 0 2px 8px rgba(0,0,0,0.1);
    margin-bottom: 20px;
    transition: all 0.3s ease;
}

.kpi-widget:hover {
    box-shadow: 0 4px 16px rgba(0,0,0,0.15);
    transform: translateY(-2px);
}

.kpi-header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 15px;
    border-bottom: 2px solid #ecf0f1;
    padding-bottom: 10px;
}

.kpi-value-display {
    text-align: center;
    margin: 20px 0;
}

.current-value {
    font-size: 36px;
    font-weight: bold;
    color: #2c3e50;
}

.target-value {
    font-size: 18px;
    color: #7f8c8d;
    margin-left: 5px;
}

.highlight-update {
    animation: pulse 0.5s ease-in-out;
}

@keyframes pulse {
    0%, 100% {
        transform: scale(1);
        color: #2c3e50;
    }
    50% {
        transform: scale(1.1);
        color: #3498db;
    }
}

.kpi-mini-chart {
    height: 80px;
    margin: 15px 0;
}

.kpi-footer {
    text-align: center;
    color: #95a5a6;
    font-size: 12px;
    margin-top: 10px;
}
```

---

## Part 7: Quick Start Summary

### Minimum Steps to Get Running

1. **Fix SQL Index (DONE)** ✅
```bash
sqlcmd -S YourServer -d YourDB -i AddKPIPerformanceIndexes.sql
```

2. **Install Packages**
```bash
Install-Package DevExpress.AspNetCore.Dashboard -Version 22.1.3
```

3. **Register Services in Startup.cs**
```csharp
services.AddDevExpressControls();
services.AddScoped<KPIDashboardDataSource>();
```

4. **Create Controllers**
- `KPIDashboardController.cs`
- `KPIReportsController.cs`

5. **Create Views**
- `KPIDashboard/Index.cshtml`
- `KPIReports/SummaryReport.cshtml`

6. **Add to Navigation Menu**
- Update `AppNavigationProvider.cs`

7. **Test**
- Navigate to `/App/KPIDashboard`
- Generate reports

---

## 📞 Support

If you encounter issues:

1. Check this troubleshooting guide
2. Review DevExpress documentation: https://docs.devexpress.com/Dashboard/
3. Check application logs in `/Logs` folder
4. Test with sample data first

---

**End of Troubleshooting & Advanced Guide**
