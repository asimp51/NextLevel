using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.KPIManagement.Exporting
{
    public class KPIDashboardFiltersExcelExporter : NpoiExcelExporterBase, IKPIDashboardFiltersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public KPIDashboardFiltersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetKPIDashboardFilterForViewDto> kpiDashboardFilters)
        {
            return CreateExcelPackage(
                "KPIDashboardFilters.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("KPIDashboardFilters"));

                    AddHeader(
                        sheet,
                        L("FirstStartDate"),
                        L("SecondStartDate"),
                        L("FirstEndDate"),
                        L("SecondEndDate"),
                        L("UserList"),
                        L("ChartType"),
                        L("Frequency"),
                        L("FirstKPIId"),
                        L("SecondKPIId"),
                        L("ShowTarget"),
                        L("ShowAverage"),
                        L("ShowValue"),
                        L("ShowComulative"),
                        L("Invert")
                        );

                    AddObjects(
                        sheet, 2, kpiDashboardFilters,
                        _ => _timeZoneConverter.Convert(_.KPIDashboardFilter.FirstStartDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.KPIDashboardFilter.SecondStartDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.KPIDashboardFilter.FirstEndDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.KPIDashboardFilter.SecondEndDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.KPIDashboardFilter.UserList,
                        _ => _.KPIDashboardFilter.ChartType,
                        _ => _.KPIDashboardFilter.Frequency,
                        _ => _.KPIDashboardFilter.FirstKPIId,
                        _ => _.KPIDashboardFilter.SecondKPIId,
                        _ => _.KPIDashboardFilter.ShowTarget,
                        _ => _.KPIDashboardFilter.ShowAverage,
                        _ => _.KPIDashboardFilter.ShowValue,
                        _ => _.KPIDashboardFilter.ShowCumulative,
                        _ => _.KPIDashboardFilter.Invert
                        );

                    for (var i = 1; i <= kpiDashboardFilters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[1], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(1); for (var i = 1; i <= kpiDashboardFilters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[2], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(2); for (var i = 1; i <= kpiDashboardFilters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3); for (var i = 1; i <= kpiDashboardFilters.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4);
                });
        }
    }
}