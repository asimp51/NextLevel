using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Lookups.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Lookups.Exporting
{
    public class TblTeamMembersExcelExporter : NpoiExcelExporterBase, ITblTeamMembersExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblTeamMembersExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblTeamMemberForViewDto> tblTeamMembers)
        {
            return CreateExcelPackage(
                "TblTeamMembers.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblTeamMembers"));

                    AddHeader(
                        sheet,
                        L("UserId"),
                        (L("TblTeam")) + L("TeamName")
                        );

                    AddObjects(
                        sheet, 2, tblTeamMembers,
                        _ => _.TblTeamMember.UserId,
                        _ => _.TblTeamTeamName
                        );

					
					
                });
        }
    }
}
