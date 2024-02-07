using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class SkillSetResultsExcelExporter : NpoiExcelExporterBase, ISkillSetResultsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SkillSetResultsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSkillSetResultForViewDto> skillSetResults)
        {
            return CreateExcelPackage(
                "SkillSetResults.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("SkillSetResults"));

                    AddHeader(
                        sheet,
                        L("SelfNotes"),
                        L("ManagerNotes"),
                        L("SelfAssessmentId"),
                        L("ManagerAssessmentId")
                        );

                    AddObjects(
                        sheet, 2, skillSetResults,
                        _ => _.SkillSetResult.SelfNotes,
                        _ => _.SkillSetResult.ManagerNotes,
                        _ => _.SkillSetResult.SelfAssessmentId,
                        _ => _.SkillSetResult.ManagerAssessmentId
                        );

                });
        }
    }
}