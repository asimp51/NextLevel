using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentEstimatorsExcelExporter : NpoiExcelExporterBase, IIncidentEstimatorsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentEstimatorsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentEstimatorForViewDto> incidentEstimators)
        {
            return CreateExcelPackage(
                "IncidentEstimators.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentEstimators"));

                    AddHeader(
                        sheet,
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, incidentEstimators,
                        _ => _.IncidentEstimator.Description
                        );

					
					
                });
        }
    }
}
