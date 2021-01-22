using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.Audit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.Audit.Exporting
{
    public class TblQMSAuditCriteriasExcelExporter : NpoiExcelExporterBase, ITblQMSAuditCriteriasExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSAuditCriteriasExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSAuditCriteriaForViewDto> tblQMSAuditCriterias)
        {
            return CreateExcelPackage(
                "TblQMSAuditCriterias.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSAuditCriterias"));

                    AddHeader(
                        sheet,
                        L("AuditCriteriaName"),
                        (L("LTAuditType")) + L("AuditTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSAuditCriterias,
                        _ => _.TblQMSAuditCriteria.AuditCriteriaName,
                        _ => _.LTAuditTypeAuditTypeName
                        );

					
					
                });
        }
    }
}
