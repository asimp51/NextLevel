using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditActivityAuditorsExcelExporter : NpoiExcelExporterBase, IInternalAuditActivityAuditorsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditActivityAuditorsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditActivityAuditorForViewDto> internalAuditActivityAuditors)
        {
            return CreateExcelPackage(
                "InternalAuditActivityAuditors.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditActivityAuditors"));

                    AddHeader(
                        sheet,
                        L("InternalAuditActivityId"),
                        L("AuditorId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditActivityAuditors,
                        _ => _.InternalAuditActivityAuditor.InternalAuditActivityId,
                        _ => _.InternalAuditActivityAuditor.AuditorId
                        );

					
					
                });
        }
    }
}
