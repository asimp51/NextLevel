using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Master.Operations.Exporting
{
    public class TblHSEWorkPermitStatusesExcelExporter : NpoiExcelExporterBase, ITblHSEWorkPermitStatusesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblHSEWorkPermitStatusesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblHSEWorkPermitStatusForViewDto> tblHSEWorkPermitStatuses)
        {
            return CreateExcelPackage(
                "TblHSEWorkPermitStatuses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblHSEWorkPermitStatuses"));

                    AddHeader(
                        sheet,
                        L("WorkPermitStatusName")
                        );

                    AddObjects(
                        sheet, 2, tblHSEWorkPermitStatuses,
                        _ => _.TblHSEWorkPermitStatus.WorkPermitStatusName
                        );

					
					
                });
        }
    }
}
