using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inpection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inpection.Exporting
{
    public class IncidentAnalysisesExcelExporter : NpoiExcelExporterBase, IIncidentAnalysisesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentAnalysisesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentAnalysisForViewDto> incidentAnalysises)
        {
            return CreateExcelPackage(
                "IncidentAnalysises.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentAnalysises"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("FontIcon"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, incidentAnalysises,
                        _ => _.IncidentAnalysis.Name,
                        _ => _.IncidentAnalysis.FontIcon,
                        _ => _.IncidentAnalysis.Description
                        );

					
					
                });
        }
    }
}
