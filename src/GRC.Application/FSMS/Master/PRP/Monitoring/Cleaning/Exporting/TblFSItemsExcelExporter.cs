using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Exporting
{
    public class TblFSItemsExcelExporter : NpoiExcelExporterBase, ITblFSItemsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblFSItemsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblFSItemForViewDto> tblFSItems)
        {
            return CreateExcelPackage(
                "TblFSItems.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblFSItems"));

                    AddHeader(
                        sheet,
                        L("Item")
                        );

                    AddObjects(
                        sheet, 2, tblFSItems,
                        _ => _.TblFSItem.Item
                        );

					
					
                });
        }
    }
}
