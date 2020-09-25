using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.InternalAudit.Exporting
{
    public class InternalAuditActivityAuditTeamsExcelExporter : NpoiExcelExporterBase, IInternalAuditActivityAuditTeamsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalAuditActivityAuditTeamsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalAuditActivityAuditTeamForViewDto> internalAuditActivityAuditTeams)
        {
            return CreateExcelPackage(
                "InternalAuditActivityAuditTeams.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalAuditActivityAuditTeams"));

                    AddHeader(
                        sheet,
                        L("InternalAuditActivityId"),
                        L("AuditTeamId")
                        );

                    AddObjects(
                        sheet, 2, internalAuditActivityAuditTeams,
                        _ => _.InternalAuditActivityAuditTeam.InternalAuditActivityId,
                        _ => _.InternalAuditActivityAuditTeam.AuditTeamId
                        );

					
					
                });
        }
    }
}
