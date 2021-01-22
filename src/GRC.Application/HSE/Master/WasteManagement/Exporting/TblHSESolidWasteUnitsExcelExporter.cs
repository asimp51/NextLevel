using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSESolidWasteUnitsExcelExporter : NpoiExcelExporterBase, ITblHSESolidWasteUnitsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSESolidWasteUnitsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSESolidWasteUnitForViewDto> tblHSESolidWasteUnits)
        {
            return CreateExcelPackage(
                "TblHSESolidWasteUnits.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSESolidWasteUnits"));

                    AddHeader(
                        sheet,
                        L("SolidWasteUnitName")
                        );

                    AddObjects(
                        sheet, 2, tblHSESolidWasteUnits,
                        _ => _.TblHSESolidWasteUnit.SolidWasteUnitName
                        );

					
					
                });
        }
    }
}
