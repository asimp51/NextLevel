using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class TblTeamsExcelExporter : NpoiExcelExporterBase, ITblTeamsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblTeamsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblTeamForViewDto> tblTeams)
        {
            return CreateExcelPackage(
                "TblTeams.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblTeams"));

                    AddHeader(
                        sheet,
                        L("TeamName")
                        );

                    AddObjects(
                        sheet, 2, tblTeams,
                        _ => _.TblTeam.TeamName
                        );

					
					
                });
        }
    }
}
