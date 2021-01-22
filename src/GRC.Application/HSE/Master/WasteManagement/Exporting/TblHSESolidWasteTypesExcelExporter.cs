using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.WasteManagement.Exporting
{
    public class TblHSESolidWasteTypesExcelExporter : NpoiExcelExporterBase, ITblHSESolidWasteTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSESolidWasteTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSESolidWasteTypeForViewDto> tblHSESolidWasteTypes)
        {
            return CreateExcelPackage(
                "TblHSESolidWasteTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSESolidWasteTypes"));

                    AddHeader(
                        sheet,
                        L("SolidWasteTypeName")
                        );

                    AddObjects(
                        sheet, 2, tblHSESolidWasteTypes,
                        _ => _.TblHSESolidWasteType.SolidWasteTypeName
                        );

					
					
                });
        }
    }
}
