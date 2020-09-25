using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditPlanAuditorsExcelExporter : NpoiExcelExporterBase, IInternalAuditPlanAuditorsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditPlanAuditorsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditPlanAuditorForViewDto> internalAuditPlanAuditors)
        {
            return CreateExcelPackage(
                "InternalAuditPlanAuditors.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditPlanAuditors"));

                    AddHeader(
                        sheet,
                        L("InternalAuditPlanId"),
                        L("AuditorId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditPlanAuditors,
                        _ => _.InternalAuditPlanAuditor.InternalAuditPlanId,
                        _ => _.InternalAuditPlanAuditor.AuditorId
                        );

					
					
                });
        }
    }
}
