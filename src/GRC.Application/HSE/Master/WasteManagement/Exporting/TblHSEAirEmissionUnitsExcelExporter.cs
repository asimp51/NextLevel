using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSEAirEmissionUnitsExcelExporter : NpoiExcelExporterBase, ITblHSEAirEmissionUnitsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEAirEmissionUnitsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEAirEmissionUnitForViewDto> tblHSEAirEmissionUnits)
        {
            return CreateExcelPackage(
                "TblHSEAirEmissionUnits.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEAirEmissionUnits"));

                    AddHeader(
                        sheet,
                        L("AirEmissionUnitName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEAirEmissionUnits,
                        _ => _.TblHSEAirEmissionUnit.AirEmissionUnitName
                        );

					
					
                });
        }
    }
}
