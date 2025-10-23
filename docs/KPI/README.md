# KPI Module - Documentation Index

## Overview
This folder contains all documentation related to the KPI (Key Performance Indicator) module, including Highcharts V2 implementation, DevExpress integration, performance optimizations, reporting features, and user training materials.

## Module Description
The KPI module provides comprehensive KPI management including:
- KPI definition and target setting
- 25 metric types (%, $, €, £, ¥, visitors, clients, etc.)
- Frequency-based data entry (Daily, Weekly, Monthly, Quarterly, Yearly)
- Formula-based calculated KPIs with dependency management
- Aggregation methods (Sum, Average, Last)
- Interactive dashboards with Highcharts V2
- DevExpress reporting and dashboards (planned)
- SQL performance optimizations (90% query improvement)
- Multi-select category filtering
- 7-day data entry grid with inline editing

---

## Quick Start

📘 **New to KPI Module?** Start here:
1. [USER_TRAINING_GUIDE_KPI_MODULE.md](#user-training-guide) - Learn how to use KPI features
2. [README_DEVEXPRESS_KPI.md](#devexpress-quick-start) - Quick DevExpress overview
3. [KPI_MODULE_FINAL_SUMMARY.md](#module-final-summary) - Feature overview

📗 **Developer?** Start here:
1. [HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md](#highcharts-v2-implementation) - Chart implementation
2. [KPI_WIDGET_IMPLEMENTATION_GUIDE.md](#kpi-widgets) - Dashboard widgets
3. [REAL_KPI_DATA_INTEGRATION_GUIDE.md](#real-data-integration) - Connect real data

---

## Documentation Categories

### 1. User Documentation

#### 📘 [USER_TRAINING_GUIDE_KPI_MODULE.md](./USER_TRAINING_GUIDE_KPI_MODULE.md)
**Complete user training guide for KPI module**

**Status**: ✅ Complete
**Last Updated**: October 19, 2025
**Topics Covered**:
- KPI creation and configuration
- Data entry methods (manual, import, API)
- Dashboard usage
- Report generation
- Best practices

**Audience**: End users, KPI owners, managers
**Use This For**:
- Training new users
- Understanding KPI features
- Data entry procedures
- Dashboard navigation

---

### 2. Highcharts V2 Implementation

#### 📗 [HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md](./HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md)
**Comprehensive guide for Highcharts V2 integration**

**Status**: ✅ Complete and Production-Ready
**Last Updated**: October 22, 2025
**Topics Covered**:
- Drilldown functionality (Year → Quarter → Month)
- Multiple chart types (column, line, area, pie)
- Real-time data updates
- Performance optimizations
- Mobile responsiveness
- Export functionality (PNG, JPG, PDF, SVG)

**Key Features**:
- Interactive drilldown charts
- Custom tooltips with formatted values
- Metric display (%, $, visitors, etc.)
- RAG (Red-Amber-Green) color coding
- Dynamic filtering by department, frequency, category

**Files Modified**:
- `KPIsAppService.cs` - Backend data methods
- `Index.js` - Frontend chart rendering
- `Index.cshtml` - Dashboard layout

**Use This For**:
- Implementing new chart types
- Understanding drilldown logic
- Debugging chart issues
- Performance tuning

---

#### 📗 [KPI_WIDGET_IMPLEMENTATION_GUIDE.md](./KPI_WIDGET_IMPLEMENTATION_GUIDE.md)
**Dashboard widget implementation**

**Status**: ✅ Complete
**Last Updated**: October 22, 2025
**Topics Covered**:
- Stacked KPI Chart widget
- Multiple KPI Series widget
- RAG Column Chart widget
- RAG Gauge widget
- Widget configuration
- Data binding

**Widget Types**:
1. **Stacked KPI Chart** - Multiple KPIs in one chart with drill-down
2. **Multiple KPI Series** - Compare KPIs side-by-side
3. **RAG Column Chart** - Red-Amber-Green status visualization
4. **RAG Gauge** - Circular gauge with RAG zones

**Use This For**:
- Adding new widgets to dashboard
- Customizing existing widgets
- Understanding widget architecture
- Widget performance optimization

---

#### 📗 [REAL_KPI_DATA_INTEGRATION_GUIDE.md](./REAL_KPI_DATA_INTEGRATION_GUIDE.md)
**Integrating real KPI data into charts**

**Status**: ✅ Complete
**Last Updated**: October 22, 2025
**Topics Covered**:
- Backend API methods
- Data transformation
- Frequency filtering
- Department filtering
- Date range selection
- Real-time updates

**Use This For**:
- Connecting charts to database
- Implementing new data sources
- Data filtering logic
- Real-time data updates

---

### 3. DevExpress Integration

#### 📙 [README_DEVEXPRESS_KPI.md](./README_DEVEXPRESS_KPI.md)
**DevExpress quick start guide**

**Status**: 🟡 Planned
**Last Updated**: October 19, 2025
**Topics Covered**:
- DevExpress overview
- Quick setup guide
- Key features
- Next steps

**Use This For**:
- Quick DevExpress introduction
- Understanding DevExpress capabilities
- Planning DevExpress integration

---

#### 📙 [DEVEXPRESS_KPI_QUICK_START.md](./DEVEXPRESS_KPI_QUICK_START.md)
**3-step DevExpress implementation (2-3 hours)**

**Status**: 🟡 Planned
**Last Updated**: October 19, 2025
**Topics Covered**:
- Step 1: Backend data source (30 min)
- Step 2: Dashboard implementation (60 min)
- Step 3: Reports setup (60 min)
- Testing and verification

**Estimated Time**: 2-3 hours

**Use This For**:
- Quick DevExpress implementation
- Time estimation
- Implementation roadmap

---

#### 📙 [DEVEXPRESS_KPI_INTEGRATION_GUIDE.md](./DEVEXPRESS_KPI_INTEGRATION_GUIDE.md)
**Complete DevExpress technical reference**

**Status**: 🟡 Planned
**Last Updated**: October 19, 2025
**Topics Covered**:
- Architecture overview
- Backend integration
- Frontend components
- Configuration
- Advanced features

**Use This For**:
- Detailed DevExpress implementation
- Technical architecture
- Advanced customization
- Integration patterns

---

#### 📙 [DEVEXPRESS_KPI_REPORTS_TEMPLATES.md](./DEVEXPRESS_KPI_REPORTS_TEMPLATES.md)
**3 professional report templates**

**Status**: 🟡 Planned
**Last Updated**: October 19, 2025
**Report Templates**:
1. **KPI Summary Report** - Overview of all KPIs with current status
2. **KPI Trend Report** - Historical trends with charts
3. **Department Comparison Report** - Cross-department KPI comparison

**Features**:
- PDF/Excel export
- Email scheduling
- Custom filters
- Professional formatting

**Use This For**:
- Report templates
- Report customization
- Export functionality
- Scheduling reports

---

#### 📙 [DEVEXPRESS_KPI_TROUBLESHOOTING.md](./DEVEXPRESS_KPI_TROUBLESHOOTING.md)
**Issues and advanced features**

**Status**: 🟡 Planned
**Last Updated**: October 19, 2025
**Topics Covered**:
- Common DevExpress issues
- Advanced features
- Performance optimization
- Licensing considerations

**Use This For**:
- Debugging DevExpress issues
- Advanced feature implementation
- Performance tuning
- Licensing questions

---

#### 📙 [DEVEXPRESS_KPI_IMPLEMENTATION_SUMMARY.md](./DEVEXPRESS_KPI_IMPLEMENTATION_SUMMARY.md)
**DevExpress project overview**

**Status**: 🟡 Planned
**Last Updated**: October 19, 2025
**Topics Covered**:
- Project overview
- Implementation status
- Files created
- Benefits

**Use This For**:
- Project planning
- Status tracking
- Management reporting

---

#### 📙 [KPI_DEVEXPRESS_FINAL_SUMMARY.md](./KPI_DEVEXPRESS_FINAL_SUMMARY.md)
**Quick DevExpress summary**

**Status**: 🟡 Planned
**Last Updated**: October 20, 2025
**Topics Covered**:
- Quick summary
- Key features
- Implementation checklist

---

### 4. KPI Module Summaries

#### 📕 [KPI_MODULE_FINAL_SUMMARY.md](./KPI_MODULE_FINAL_SUMMARY.md)
**Complete KPI module feature overview**

**Status**: ✅ Complete
**Last Updated**: October 19, 2025
**Topics Covered**:
- All KPI features
- Priority 1, 2, 3 features
- Implementation status
- Benefits and metrics

**Use This For**:
- Understanding all KPI capabilities
- Feature planning
- Status reporting
- Business case documentation

---

#### 📕 [KPI_MODULE_COMPLETE_ALL_PRIORITIES.md](./KPI_MODULE_COMPLETE_ALL_PRIORITIES.md)
**All priority features complete**

**Status**: ✅ Complete
**Last Updated**: October 19, 2025
**Topics Covered**:
- Priority 1: Core features (100%)
- Priority 2: Enhanced features (100%)
- Priority 3: Advanced features (100%)
- Testing checklist

**Priorities**:
- **Priority 1**: KPI CRUD, data entry, basic dashboard
- **Priority 2**: Formula KPIs, aggregation, filtering
- **Priority 3**: Advanced charts, widgets, reports

**Use This For**:
- Feature completion tracking
- Priority planning
- Release management

---

#### 📕 [KPI_MODULE_IMPROVEMENTS_COMPLETE.md](./KPI_MODULE_IMPROVEMENTS_COMPLETE.md)
**KPI module improvements summary**

**Status**: ✅ Complete
**Last Updated**: October 19, 2025
**Topics Covered**:
- Performance improvements (90% faster queries)
- UI/UX enhancements
- Bug fixes
- New features

**Key Improvements**:
- SQL indexes (150ms → 15ms query time)
- Dashboard load time (8-10s → 1-2s)
- Multi-select filter fix
- Metric display enhancement

**Use This For**:
- Understanding performance gains
- Before/after comparison
- Optimization techniques

---

#### 📕 [KPI_PRIORITY_3_FEATURES_SUMMARY.md](./KPI_PRIORITY_3_FEATURES_SUMMARY.md)
**Priority 3 advanced features**

**Status**: ✅ Complete
**Last Updated**: October 19, 2025
**Topics Covered**:
- Advanced widgets
- Custom reports
- API integrations
- Advanced analytics

**Use This For**:
- Advanced feature reference
- Future enhancements
- API development

---

#### 📕 [KPI_REPORTS_IMPLEMENTATION_SUMMARY.md](./KPI_REPORTS_IMPLEMENTATION_SUMMARY.md)
**KPI reports implementation**

**Status**: ✅ Complete
**Last Updated**: October 23, 2025
**Topics Covered**:
- Report types
- Implementation details
- SimpleKPI.com analysis
- Report widgets

**Use This For**:
- Report implementation
- Feature analysis
- Widget integration

---

## Architecture

### Backend Components

**Key Files**:
- **Entity**: `src/GRC.Core/KPIManagement/KPI.cs`
- **App Service**: `src/GRC.Application/KPIManagement/KPIsAppService.cs`
- **DTOs**: `src/GRC.Application.Shared/KPIManagement/Dtos/`
- **Controller**: `src/GRC.Web.Mvc/Areas/App/Controllers/KPIsController.cs`
- **ViewComponent**: `src/GRC.Web.Mvc/Areas/App/Views/KPIs/Components/KPIData/`

**Key Fields**:
- `Metric` (int?) - ID of predefined metric (1-25)
- `MetricName` (string) - Custom metric name when Metric = 25
- `Frequency` - How often KPI is measured
- `Formula` - Calculated KPI formula
- `TargetValue` - KPI target
- `Aggregated` - Aggregation method (Sum, Avg, Last)
- `CalculatedBy` - Auto-calculation flag

### Frontend Components

**Main Dashboard**:
- **View**: `src/GRC.Web.Mvc/Areas/App/Views/KPIs/Index.cshtml`
- **JavaScript**: `src/GRC.Web.Mvc/wwwroot/view-resources/Areas/App/Views/KPIs/Index.js`
- **CSS**: Bootstrap 4 + custom styles

**KPI Data ViewComponent**:
- **Component**: `KPIDataViewComponent.cs`
- **View**: `Default.cshtml`
- **Features**:
  - 7-day sliding window
  - Frequency-based filtering
  - Multiselect category filter (FIXED - Lines 386-414)
  - Inline editing

### Database Structure

**Main Tables**:
- `KPIs` - KPI definitions
- `KPIEntries` - KPI data entries
- `KPIFormulaDependencies` - Formula dependencies
- `KPICategories` - KPI categories
- `Departments` - Organizational units

**Performance Indexes** (AddKPIPerformanceIndexes.sql):
1. `IX_KPIEntries_KPIId_EntryDate` - Fast KPI entry lookups
2. `IX_KPIEntries_KPIId_Frequency` - Filtered index for frequency queries
3. `IX_KPIFormulaDependencies_ParentKPIId` - Dependency lookups
4. `IX_KPIFormulaDependencies_DependentKPIId` - Reverse dependencies
5. `IX_KPIs_Formula` - Filtered index for formula-based KPIs
6. `IX_KPIs_TenantId` - Tenant-specific queries

**Performance Impact**:
- Query time: 150ms → 15ms (90% improvement)
- Dashboard load: 8-10s → 1-2s (80% improvement)
- Database queries: 1000+ → ~50 (95% reduction)

---

## Metric System

### 25 Metric Types

**Percentage**:
- 1 = %

**Currency Symbols**:
- 2 = $
- 3 = €
- 4 = £
- 5 = ¥

**Currency Codes**:
- 6 = USD
- 7 = EUR
- 8 = GBP

**Currency Names**:
- 9 = dollars
- 10 = euros
- 11 = pounds

**Units**:
- 12 = answers
- 13 = articles
- 14 = clients
- 15 = items
- 16 = meetings
- 17 = NPS
- 18 = people
- 19 = persons
- 20 = posts
- 21 = projects
- 22 = signups
- 23 = trials
- 24 = visitors

**Other**:
- 25 = Custom (uses `MetricName` field)

### Helper Class (Planned)

**KPIMetricHelper**:
- `GetMetricDisplayValue()` - Maps metric ID to display text
- `FormatValueWithMetric()` - Formats values with proper metric placement
- `GetMetricGroup()` - Returns metric category

---

## Recent Fixes and Improvements

### October 20, 2025: Filter Fix
**Component**: KPIData ViewComponent
**Issue**: FilterBy dropdown (multiselect) showed only one KPI at a time
**File**: `Default.cshtml` Lines 386-414
**Fix**: Corrected element selector and multi-select logic
**Now Works**:
- ✅ Multiple KPI selections show all selected KPIs
- ✅ Deselecting one KPI keeps other selections visible
- ✅ Deselecting all shows all KPIs
- ✅ Correct element targeting (`#tbKPIEntries tr` instead of `<tbody>`)

### October 19, 2025: SQL Performance
**Issue**: Database index error with `Frequency` column
**Fix**: Moved `Frequency` from index key to INCLUDE clause
**Impact**:
- 90% query improvement (150ms → 15ms)
- 80% dashboard load improvement (8-10s → 1-2s)
- 95% fewer database queries (1000+ → ~50)

---

## Testing Checklist

When making KPI module changes, verify:
- ✅ SQL indexes are applied and working
- ✅ KPI data entry grid loads in < 2 seconds
- ✅ FilterBy dropdown shows/hides multiple selections correctly
- ✅ Metric display shows proper units (%, $, visitors, etc.)
- ✅ Date navigation (past/future arrows) works
- ✅ Frequency switching updates the view correctly
- ✅ Target and actual values save correctly
- ✅ Charts render with correct data
- ✅ Drilldown works (Year → Quarter → Month)
- ✅ Export functions work (PNG, PDF, Excel)

---

## Common Issues

### Issue 1: Filter Not Working
**Symptoms**: Selecting multiple KPIs only shows last selection
**Solution**: See fix in KPIData ViewComponent (Lines 386-414)
**Status**: ✅ Fixed October 20, 2025

### Issue 2: Slow Dashboard Load
**Symptoms**: Dashboard takes 8-10 seconds to load
**Solution**: Apply SQL performance indexes
**File**: `AddKPIPerformanceIndexes.sql`
**Status**: ✅ Fixed October 19, 2025

### Issue 3: Chart Not Rendering
**Symptoms**: Highcharts shows "No data to display"
**Checks**:
- Verify KPI has data entries
- Check frequency filter matches data frequency
- Verify date range includes data
- Check browser console for JavaScript errors

### Issue 4: Metric Not Displaying
**Symptoms**: KPI value shows without metric (%, $, etc.)
**Solution**: Ensure `Metric` field is set (1-25) or `MetricName` for custom
**Helper**: Use `KPIMetricHelper.FormatValueWithMetric()` (when implemented)

---

## Related Modules

### Dependencies
- **Departments** - Organizational structure for KPI ownership
- **Users** - KPI owners and data entry permissions
- **LookUps** - KPI categories, frequencies, aggregation methods

### Integration Points
- **Objectives** - Link KPIs to strategic objectives
- **Dashboard** - KPI widgets on main dashboard
- **Reporting** - KPI reports and analytics
- **Notifications** - KPI target alerts

---

## Feature Status

| Feature | Status | Documentation |
|---------|--------|---------------|
| KPI CRUD | ✅ Production | USER_TRAINING_GUIDE_KPI_MODULE.md |
| Data Entry | ✅ Production | USER_TRAINING_GUIDE_KPI_MODULE.md |
| Formula KPIs | ✅ Production | KPI_MODULE_FINAL_SUMMARY.md |
| Highcharts V2 | ✅ Production | HIGHCHARTS_V2_IMPLEMENTATION_GUIDE.md |
| Dashboard Widgets | ✅ Production | KPI_WIDGET_IMPLEMENTATION_GUIDE.md |
| Performance Indexes | ✅ Production | KPI_MODULE_IMPROVEMENTS_COMPLETE.md |
| DevExpress Integration | 🟡 Planned | DEVEXPRESS_KPI_*.md files |
| Mobile App | 🔴 Pending | (No documentation yet) |

**Legend**:
- ✅ Production - Fully implemented and documented
- 🟡 Planned - Documented but not implemented
- 🔴 Pending - Not yet planned or documented

---

## Future Enhancements

### Planned Features
- [ ] DevExpress dashboard implementation
- [ ] DevExpress reports (3 templates)
- [ ] Mobile KPI app
- [ ] KPI import/export (Excel)
- [ ] KPI benchmarking
- [ ] Predictive analytics
- [ ] KPI alerts and notifications
- [ ] KPI cascading (organizational alignment)

### Improvement Opportunities
- Implement `KPIMetricHelper` class
- Add KPI templates library
- Enhance formula editor UI
- Add KPI version history
- Implement KPI approval workflow
- Add collaborative KPI comments

---

## Support and Troubleshooting

### Common Issues
See **Common Issues** section above

### Performance Optimization
- Apply SQL indexes from `AddKPIPerformanceIndexes.sql`
- Use frequency filtering to reduce data volume
- Limit date ranges for better performance
- Consider data archival for old entries

### Contact
For questions about KPI module, refer to this documentation first, then consult the development team.

---

**Last Updated**: October 23, 2025
**Maintained By**: Development Team
