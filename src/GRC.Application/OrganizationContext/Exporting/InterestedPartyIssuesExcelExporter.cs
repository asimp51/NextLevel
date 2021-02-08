using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class InterestedPartyIssuesExcelExporter : NpoiExcelExporterBase, IInterestedPartyIssuesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InterestedPartyIssuesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInterestedPartyIssueForViewDto> interestedPartyIssues)
        {
            return CreateExcelPackage(
                "InterestedPartyIssues.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InterestedPartyIssues"));

                    AddHeader(
                        sheet,
                        L("Needs"),
                        L("Risk"),
                        L("Opportunity"),
                        (L("InterestedParty")) + L("InterestedPartyName")
                        );

                    AddObjects(
                        sheet, 2, interestedPartyIssues,
                        _ => _.InterestedPartyIssue.Needs,
                        _ => _.InterestedPartyIssue.Risk,
                        _ => _.InterestedPartyIssue.Opportunity,
                        _ => _.InterestedPartyInterestedPartyName
                        );

					
					
                });
        }
    }
}
