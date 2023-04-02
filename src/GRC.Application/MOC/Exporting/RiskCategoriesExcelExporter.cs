using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MOC.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MOC.Exporting
{
    public class RiskCategoriesExcelExporter : NpoiExcelExporterBase, IRiskCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskCategoryForViewDto> riskCategories)
        {
            return CreateExcelPackage(
                "RiskCategories.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskCategories"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskCategories,
                        _ => _.RiskCategory.Title,
                        _ => _.RiskCategory.Description
                        );

                });
        }
    }
}