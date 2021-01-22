using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyResponseTeamsExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyResponseTeamsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyResponseTeamsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyResponseTeamForViewDto> tblHSEEmergencyResponseTeams)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyResponseTeams.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyResponseTeams"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("ContactNumber"),
                        L("AssignedResponsibilities"),
                        (L("TblHSEEmergencyType")) + L("EmergencyTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyResponseTeams,
                        _ => _.TblHSEEmergencyResponseTeam.Name,
                        _ => _.TblHSEEmergencyResponseTeam.ContactNumber,
                        _ => _.TblHSEEmergencyResponseTeam.AssignedResponsibilities,
                        _ => _.TblHSEEmergencyTypeEmergencyTypeName
                        );

					
					
                });
        }
    }
}
