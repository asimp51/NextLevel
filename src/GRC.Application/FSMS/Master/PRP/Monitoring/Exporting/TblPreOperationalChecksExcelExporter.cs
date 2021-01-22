using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.PRP.Monitoring.Exporting
{
    public class TblPreOperationalChecksExcelExporter : NpoiExcelExporterBase, ITblPreOperationalChecksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblPreOperationalChecksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblPreOperationalCheckForViewDto> tblPreOperationalChecks)
        {
            return CreateExcelPackage(
                "TblPreOperationalChecks.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblPreOperationalChecks"));

                    AddHeader(
                        sheet,
                        L("Itemname")
                        );

                    AddObjects(
                        sheet, 2, tblPreOperationalChecks,
                        _ => _.TblPreOperationalCheck.Itemname
                        );

					
					
                });
        }
    }
}
