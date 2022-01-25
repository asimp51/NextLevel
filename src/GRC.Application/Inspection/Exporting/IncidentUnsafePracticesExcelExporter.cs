using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentUnsafePracticesExcelExporter : NpoiExcelExporterBase, IIncidentUnsafePracticesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentUnsafePracticesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentUnsafePracticeForViewDto> incidentUnsafePractices)
        {
            return CreateExcelPackage(
                "IncidentUnsafePractices.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentUnsafePractices"));

                    AddHeader(
                        sheet,
                        (L("Incident")) + L("IncidentName"),
                        (L("IncidentUnsafePeople")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, incidentUnsafePractices,
                        _ => _.IncidentIncidentName,
                        _ => _.IncidentUnsafePeopleName
                        );

					
					
                });
        }
    }
}
