using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class LTMonitoringFrequenciesExcelExporter : NpoiExcelExporterBase, ILTMonitoringFrequenciesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LTMonitoringFrequenciesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLTMonitoringFrequencyForViewDto> ltMonitoringFrequencies)
        {
            return CreateExcelPackage(
                "LTMonitoringFrequencies.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LTMonitoringFrequencies"));

                    AddHeader(
                        sheet,
                        L("FrequencyName")
                        );

                    AddObjects(
                        sheet, 2, ltMonitoringFrequencies,
                        _ => _.LTMonitoringFrequency.FrequencyName
                        );

					
					
                });
        }
    }
}
