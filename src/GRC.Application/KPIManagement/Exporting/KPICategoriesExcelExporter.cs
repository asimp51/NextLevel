using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.KPIManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.KPIManagement.Exporting
{
    public class KPICategoriesExcelExporter : NpoiExcelExporterBase, IKPICategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public KPICategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetKPICategoryForViewDto> kpiCategories)
        {
            return CreateExcelPackage(
                "KPICategories.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("KPICategories"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, kpiCategories,
                        _ => _.KPICategory.Name,
                        _ => _.KPICategory.Description
                        );

                });
        }
    }
}