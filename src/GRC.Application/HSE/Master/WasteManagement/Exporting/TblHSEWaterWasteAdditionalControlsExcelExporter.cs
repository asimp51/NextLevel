using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSEWaterWasteAdditionalControlsExcelExporter : NpoiExcelExporterBase, ITblHSEWaterWasteAdditionalControlsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEWaterWasteAdditionalControlsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEWaterWasteAdditionalControlForViewDto> tblHSEWaterWasteAdditionalControls)
        {
            return CreateExcelPackage(
                "TblHSEWaterWasteAdditionalControls.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEWaterWasteAdditionalControls"));

                    AddHeader(
                        sheet,
                        L("WaterWasteAdditionalControlName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEWaterWasteAdditionalControls,
                        _ => _.TblHSEWaterWasteAdditionalControl.WaterWasteAdditionalControlName
                        );

					
					
                });
        }
    }
}
