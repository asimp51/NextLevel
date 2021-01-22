using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSEAirEmissionCompositionsExcelExporter : NpoiExcelExporterBase, ITblHSEAirEmissionCompositionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEAirEmissionCompositionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEAirEmissionCompositionForViewDto> tblHSEAirEmissionCompositions)
        {
            return CreateExcelPackage(
                "TblHSEAirEmissionCompositions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEAirEmissionCompositions"));

                    AddHeader(
                        sheet,
                        L("AirEmissionCompositionName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEAirEmissionCompositions,
                        _ => _.TblHSEAirEmissionComposition.AirEmissionCompositionName
                        );

					
					
                });
        }
    }
}
