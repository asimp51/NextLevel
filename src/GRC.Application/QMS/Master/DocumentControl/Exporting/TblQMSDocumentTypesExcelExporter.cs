using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.DocumentControl.Exporting
{
    public class TblQMSDocumentTypesExcelExporter : NpoiExcelExporterBase, ITblQMSDocumentTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSDocumentTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSDocumentTypeForViewDto> tblQMSDocumentTypes)
        {
            return CreateExcelPackage(
                "TblQMSDocumentTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSDocumentTypes"));

                    AddHeader(
                        sheet,
                        L("DocumentTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSDocumentTypes,
                        _ => _.TblQMSDocumentType.DocumentTypeName
                        );

					
					
                });
        }
    }
}
