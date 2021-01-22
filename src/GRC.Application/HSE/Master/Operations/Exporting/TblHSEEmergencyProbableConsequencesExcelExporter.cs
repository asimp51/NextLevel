using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyProbableConsequencesExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyProbableConsequencesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyProbableConsequencesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyProbableConsequenceForViewDto> tblHSEEmergencyProbableConsequences)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyProbableConsequences.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyProbableConsequences"));

                    AddHeader(
                        sheet,
                        L("EmergencyProbableConsequenceName"),
                        L("IsActive")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyProbableConsequences,
                        _ => _.TblHSEEmergencyProbableConsequence.EmergencyProbableConsequenceName,
                        _ => _.TblHSEEmergencyProbableConsequence.IsActive
                        );

					
					
                });
        }
    }
}
