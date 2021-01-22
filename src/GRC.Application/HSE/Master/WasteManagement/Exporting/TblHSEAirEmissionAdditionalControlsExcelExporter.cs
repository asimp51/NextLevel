using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSEAirEmissionAdditionalControlsExcelExporter : NpoiExcelExporterBase, ITblHSEAirEmissionAdditionalControlsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEAirEmissionAdditionalControlsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEAirEmissionAdditionalControlForViewDto> tblHSEAirEmissionAdditionalControls)
        {
            return CreateExcelPackage(
                "TblHSEAirEmissionAdditionalControls.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEAirEmissionAdditionalControls"));

                    AddHeader(
                        sheet,
                        L("AirEmissionAdditionalControlName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEAirEmissionAdditionalControls,
                        _ => _.TblHSEAirEmissionAdditionalControl.AirEmissionAdditionalControlName
                        );

					
					
                });
        }
    }
}
