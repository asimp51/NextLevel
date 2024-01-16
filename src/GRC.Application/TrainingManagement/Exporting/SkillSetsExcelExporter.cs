using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class SkillSetsExcelExporter : NpoiExcelExporterBase, ISkillSetsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SkillSetsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSkillSetForViewDto> skillSets)
        {
            return CreateExcelPackage(
                "SkillSets.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("SkillSets"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Target"),
                        L("TrainTo")
                        );

                    AddObjects(
                        sheet, 2, skillSets,
                        _ => _.SkillSet.Title,
                        _ => _.SkillSet.Target,
                        _ => _.SkillSet.TrainTo
                        );

                });
        }
    }
}