using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEEmergencyImpactMagnitudesExcelExporter : NpoiExcelExporterBase, ITblHSEEmergencyImpactMagnitudesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEEmergencyImpactMagnitudesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEEmergencyImpactMagnitudeForViewDto> tblHSEEmergencyImpactMagnitudes)
        {
            return CreateExcelPackage(
                "TblHSEEmergencyImpactMagnitudes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEEmergencyImpactMagnitudes"));

                    AddHeader(
                        sheet,
                        L("EmergencyImpactMagnitudeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEEmergencyImpactMagnitudes,
                        _ => _.TblHSEEmergencyImpactMagnitude.EmergencyImpactMagnitudeName
                        );

					
					
                });
        }
    }
}
