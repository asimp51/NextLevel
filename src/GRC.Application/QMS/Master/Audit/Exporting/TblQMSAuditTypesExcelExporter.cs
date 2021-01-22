using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.Audit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.Audit.Exporting
{
    public class TblQMSAuditTypesExcelExporter : NpoiExcelExporterBase, ITblQMSAuditTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSAuditTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSAuditTypeForViewDto> tblQMSAuditTypes)
        {
            return CreateExcelPackage(
                "TblQMSAuditTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSAuditTypes"));

                    AddHeader(
                        sheet,
                        L("AuditTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSAuditTypes,
                        _ => _.TblQMSAuditType.AuditTypeName
                        );

					
					
                });
        }
    }
}
