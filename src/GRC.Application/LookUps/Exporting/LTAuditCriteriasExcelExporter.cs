using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class LTAuditCriteriasExcelExporter : NpoiExcelExporterBase, ILTAuditCriteriasExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LTAuditCriteriasExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLTAuditCriteriaForViewDto> ltAuditCriterias)
        {
            return CreateExcelPackage(
                "LTAuditCriterias.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LTAuditCriterias"));

                    AddHeader(
                        sheet,
                        L("AuditCriteriaName"),
                        L("LTAuditTypeId"),
                        (L("LTAuditType")) + L("AuditTypeName")
                        );

                    AddObjects(
                        sheet, 2, ltAuditCriterias,
                        _ => _.LTAuditCriteria.AuditCriteriaName,
                        _ => _.LTAuditCriteria.LTAuditTypeId,
                        _ => _.LTAuditTypeAuditTypeName
                        );

					
					
                });
        }
    }
}
