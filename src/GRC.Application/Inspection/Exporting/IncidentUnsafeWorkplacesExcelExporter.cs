using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentUnsafeWorkplacesExcelExporter : NpoiExcelExporterBase, IIncidentUnsafeWorkplacesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentUnsafeWorkplacesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentUnsafeWorkplaceForViewDto> incidentUnsafeWorkplaces)
        {
            return CreateExcelPackage(
                "IncidentUnsafeWorkplaces.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentUnsafeWorkplaces"));

                    AddHeader(
                        sheet,
                        (L("Incident")) + L("IncidentName"),
                        (L("IncidentUnsafeCondition")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, incidentUnsafeWorkplaces,
                        _ => _.IncidentIncidentName,
                        _ => _.IncidentUnsafeConditionName
                        );

					
					
                });
        }
    }
}
