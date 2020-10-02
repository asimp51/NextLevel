using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DocumentTypesExcelExporter : NpoiExcelExporterBase, IDocumentTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DocumentTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDocumentTypeForViewDto> documentTypes)
        {
            return CreateExcelPackage(
                "DocumentTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DocumentTypes"));

                    AddHeader(
                        sheet,
                        L("DocumentTypeName")
                        );

                    AddObjects(
                        sheet, 2, documentTypes,
                        _ => _.DocumentType.DocumentTypeName
                        );

					
					
                });
        }
    }
}
