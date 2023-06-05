using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.KPIManagement.Exporting
{
    public class KPIEntriesExcelExporter : NpoiExcelExporterBase, IKPIEntriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public KPIEntriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetKPIEntryForViewDto> kpiEntries)
        {
            return CreateExcelPackage(
                "KPIEntries.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("KPIEntries"));

                    AddHeader(
                        sheet,
                        L("DataValue"),
                        L("EntryDate"),
                        L("Frequency"),
                        (L("KPI")) + L("KPIName")
                        );

                    AddObjects(
                        sheet, 2, kpiEntries,
                        _ => _.KPIEntry.DataValue,
                        _ => _timeZoneConverter.Convert(_.KPIEntry.EntryDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.KPIEntry.Frequency,
                        _ => _.KPIKPIName
                        );

                    for (var i = 1; i <= kpiEntries.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[2], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(2);
                });
        }
    }
}