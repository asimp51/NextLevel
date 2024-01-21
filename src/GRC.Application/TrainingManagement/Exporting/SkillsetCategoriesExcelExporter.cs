using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class SkillsetCategoriesExcelExporter : NpoiExcelExporterBase, ISkillsetCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SkillsetCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSkillsetCategoryForViewDto> skillsetCategories)
        {
            return CreateExcelPackage(
                "SkillsetCategories.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("SkillsetCategories"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, skillsetCategories,
                        _ => _.SkillsetCategory.Title,
                        _ => _.SkillsetCategory.Description
                        );

                });
        }
    }
}