using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentCollaborationsExcelExporter : NpoiExcelExporterBase, IIncidentCollaborationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentCollaborationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentCollaborationForViewDto> incidentCollaborations)
        {
            return CreateExcelPackage(
                "IncidentCollaborations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentCollaborations"));

                    AddHeader(
                        sheet,
                        (L("Incident")) + L("IncidentName"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, incidentCollaborations,
                        _ => _.IncidentIncidentName,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
