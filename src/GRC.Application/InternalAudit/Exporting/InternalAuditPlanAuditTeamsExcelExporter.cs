using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditPlanAuditTeamsExcelExporter : NpoiExcelExporterBase, IInternalAuditPlanAuditTeamsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditPlanAuditTeamsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditPlanAuditTeamForViewDto> internalAuditPlanAuditTeams)
        {
            return CreateExcelPackage(
                "InternalAuditPlanAuditTeams.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditPlanAuditTeams"));

                    AddHeader(
                        sheet,
                        L("InternalAuditPlanId"),
                        L("AuditTeamId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditPlanAuditTeams,
                        _ => _.InternalAuditPlanAuditTeam.InternalAuditPlanId,
                        _ => _.InternalAuditPlanAuditTeam.AuditTeamId
                        );

					
					
                });
        }
    }
}
