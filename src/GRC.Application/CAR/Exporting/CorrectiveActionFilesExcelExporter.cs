using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.CAR.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.CAR.Exporting
{
    public class CorrectiveActionFilesExcelExporter : NpoiExcelExporterBase, ICorrectiveActionFilesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CorrectiveActionFilesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCorrectiveActionFileForViewDto> correctiveActionFiles)
        {
            return CreateExcelPackage(
                "CorrectiveActionFiles.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("CorrectiveActionFiles"));

                    AddHeader(
                        sheet,
                        L("FilePath"),
                        L("Status"),
                        (L("CorrectiveAction")) + L("NCSubject")
                        );

                    AddObjects(
                        sheet, 2, correctiveActionFiles,
                        _ => _.CorrectiveActionFile.FilePath,
                        _ => _.CorrectiveActionFile.Status,
                        _ => _.CorrectiveActionNCSubject
                        );

					
					
                });
        }
    }
}
