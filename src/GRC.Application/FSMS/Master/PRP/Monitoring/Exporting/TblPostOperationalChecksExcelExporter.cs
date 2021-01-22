using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.PRP.Monitoring.Exporting
{
    public class TblPostOperationalChecksExcelExporter : NpoiExcelExporterBase, ITblPostOperationalChecksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblPostOperationalChecksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblPostOperationalCheckForViewDto> tblPostOperationalChecks)
        {
            return CreateExcelPackage(
                "TblPostOperationalChecks.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblPostOperationalChecks"));

                    AddHeader(
                        sheet,
                        L("ItemName")
                        );

                    AddObjects(
                        sheet, 2, tblPostOperationalChecks,
                        _ => _.TblPostOperationalCheck.ItemName
                        );

					
					
                });
        }
    }
}
