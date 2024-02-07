using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.TrainingManagement.Exporting
{
    public class TrainingRequiredsExcelExporter : NpoiExcelExporterBase, ITrainingRequiredsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TrainingRequiredsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTrainingRequiredForViewDto> trainingRequireds)
        {
            return CreateExcelPackage(
                "TrainingRequireds.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("TrainingRequireds"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, trainingRequireds,
                        _ => _.TrainingRequired.Title,
                        _ => _.TrainingRequired.Description,
                        _ => _.UserName
                        );

                });
        }
    }
}