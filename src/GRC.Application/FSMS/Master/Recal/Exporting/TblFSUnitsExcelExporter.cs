using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.Recal.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.Recal.Exporting
{
    public class TblFSUnitsExcelExporter : NpoiExcelExporterBase, ITblFSUnitsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblFSUnitsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblFSUnitForViewDto> tblFSUnits)
        {
            return CreateExcelPackage(
                "TblFSUnits.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblFSUnits"));

                    AddHeader(
                        sheet,
                        L("Unit")
                        );

                    AddObjects(
                        sheet, 2, tblFSUnits,
                        _ => _.TblFSUnit.Unit
                        );

					
					
                });
        }
    }
}
