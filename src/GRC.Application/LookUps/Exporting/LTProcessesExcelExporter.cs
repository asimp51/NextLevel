using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class LTProcessesExcelExporter : NpoiExcelExporterBase, ILTProcessesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LTProcessesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLTProcessForViewDto> ltProcesses)
        {
            return CreateExcelPackage(
                "LTProcesses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LTProcesses"));

                    AddHeader(
                        sheet,
                        L("DeparmentId"),
                        L("ProcessName")
                        );

                    AddObjects(
                        sheet, 2, ltProcesses,
                        _ => _.LTProcess.DeparmentId,
                        _ => _.LTProcess.ProcessName
                        );

					
					
                });
        }
    }
}
