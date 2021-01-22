using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSEWaterWasteUnitsExcelExporter : NpoiExcelExporterBase, ITblHSEWaterWasteUnitsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEWaterWasteUnitsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEWaterWasteUnitForViewDto> tblHSEWaterWasteUnits)
        {
            return CreateExcelPackage(
                "TblHSEWaterWasteUnits.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEWaterWasteUnits"));

                    AddHeader(
                        sheet,
                        L("WaterWasteUnitName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEWaterWasteUnits,
                        _ => _.TblHSEWaterWasteUnit.WaterWasteUnitName
                        );

					
					
                });
        }
    }
}
