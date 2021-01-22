using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.Planning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.Planning.Exporting
{
    public class TblFSCompositionUnitsExcelExporter : NpoiExcelExporterBase, ITblFSCompositionUnitsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblFSCompositionUnitsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblFSCompositionUnitForViewDto> tblFSCompositionUnits)
        {
            return CreateExcelPackage(
                "TblFSCompositionUnits.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblFSCompositionUnits"));

                    AddHeader(
                        sheet,
                        L("CompositionUnitName")
                        );

                    AddObjects(
                        sheet, 2, tblFSCompositionUnits,
                        _ => _.TblFSCompositionUnit.CompositionUnitName
                        );

					
					
                });
        }
    }
}
