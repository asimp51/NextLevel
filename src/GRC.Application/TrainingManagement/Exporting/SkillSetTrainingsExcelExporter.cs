using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class SkillSetTrainingsExcelExporter : NpoiExcelExporterBase, ISkillSetTrainingsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SkillSetTrainingsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSkillSetTrainingForViewDto> skillSetTrainings)
        {
            return CreateExcelPackage(
                "SkillSetTrainings.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("SkillSetTrainings"));

                    AddHeader(
                        sheet,
                        L("IsRequired"),
                        L("ExpiryDate"),
                        (L("SkillSet")) + L("Title"),
                        (L("Training")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, skillSetTrainings,
                        _ => _.SkillSetTraining.IsRequired,
                        _ => _timeZoneConverter.Convert(_.SkillSetTraining.ExpiryDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.SkillSetTitle,
                        _ => _.TrainingTitle
                        );

                    for (var i = 1; i <= skillSetTrainings.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[2], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(2);
                });
        }
    }
}