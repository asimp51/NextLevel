using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditScheduleAuditCriteriasesExcelExporter : NpoiExcelExporterBase, IInternalAuditScheduleAuditCriteriasesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditScheduleAuditCriteriasesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditScheduleAuditCriteriasForViewDto> internalAuditScheduleAuditCriteriases)
        {
            return CreateExcelPackage(
                "InternalAuditScheduleAuditCriteriases.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditScheduleAuditCriteriases"));

                    AddHeader(
                        sheet,
                        L("LTAuditCriteriaId"),
                        L("InternalAuditScheduleId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditScheduleAuditCriteriases,
                        _ => _.InternalAuditScheduleAuditCriterias.LTAuditCriteriaId,
                        _ => _.InternalAuditScheduleAuditCriterias.InternalAuditScheduleId
                        );

					
					
                });
        }
    }
}
