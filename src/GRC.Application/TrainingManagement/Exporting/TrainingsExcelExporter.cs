using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class TrainingsExcelExporter : NpoiExcelExporterBase, ITrainingsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TrainingsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTrainingForViewDto> trainings)
        {
            return CreateExcelPackage(
                "Trainings.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("Trainings"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, trainings,
                        _ => _.Training.Title,
                        _ => _.Training.Description
                        );

                });
        }
    }
}