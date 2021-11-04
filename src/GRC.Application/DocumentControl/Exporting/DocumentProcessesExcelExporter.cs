using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DocumentProcessesExcelExporter : NpoiExcelExporterBase, IDocumentProcessesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DocumentProcessesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDocumentProcessForViewDto> documentProcesses)
        {
            return CreateExcelPackage(
                "DocumentProcesses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DocumentProcesses"));

                    AddHeader(
                        sheet,
                        L("ProcessName"),
                        L("SectionNo"),
                        (L("DocumentManagement")) + L("DocumentName")
                        );

                    AddObjects(
                        sheet, 2, documentProcesses,
                        _ => _.DocumentProcess.ProcessName,
                        _ => _.DocumentProcess.SectionNo,
                        _ => _.DocumentManagementDocumentName
                        );

					
					
                });
        }
    }
}
