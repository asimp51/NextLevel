using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DocumentChangeRightsExcelExporter : NpoiExcelExporterBase, IDocumentChangeRightsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DocumentChangeRightsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDocumentChangeRightForViewDto> documentChangeRights)
        {
            return CreateExcelPackage(
                "DocumentChangeRights.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DocumentChangeRights"));

                    AddHeader(
                        sheet
                        );

                    AddObjects(
                        sheet, 2, documentChangeRights
                        );

					
					
                });
        }
    }
}
