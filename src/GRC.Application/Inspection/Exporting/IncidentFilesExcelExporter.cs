using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentFilesExcelExporter : NpoiExcelExporterBase, IIncidentFilesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentFilesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentFileForViewDto> incidentFiles)
        {
            return CreateExcelPackage(
                "IncidentFiles.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentFiles"));

                    AddHeader(
                        sheet,
                        L("FilePath"),
                        L("Status"),
                        L("FileExtension"),
                        L("FileName"),
                        L("FileSize"),
                        (L("Incident")) + L("IncidentName")
                        );

                    AddObjects(
                        sheet, 2, incidentFiles,
                        _ => _.IncidentFile.FilePath,
                        _ => _.IncidentFile.Status,
                        _ => _.IncidentFile.FileExtension,
                        _ => _.IncidentFile.FileName,
                        _ => _.IncidentFile.FileSize,
                        _ => _.IncidentIncidentName
                        );

					
					
                });
        }
    }
}
