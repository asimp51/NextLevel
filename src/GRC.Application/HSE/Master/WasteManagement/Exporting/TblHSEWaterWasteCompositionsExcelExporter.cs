using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSEWaterWasteCompositionsExcelExporter : NpoiExcelExporterBase, ITblHSEWaterWasteCompositionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEWaterWasteCompositionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEWaterWasteCompositionForViewDto> tblHSEWaterWasteCompositions)
        {
            return CreateExcelPackage(
                "TblHSEWaterWasteCompositions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEWaterWasteCompositions"));

                    AddHeader(
                        sheet,
                        L("WaterWasteCompositionName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEWaterWasteCompositions,
                        _ => _.TblHSEWaterWasteComposition.WaterWasteCompositionName
                        );

					
					
                });
        }
    }
}
