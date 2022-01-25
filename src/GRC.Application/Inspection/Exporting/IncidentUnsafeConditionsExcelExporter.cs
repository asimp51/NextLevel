using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentUnsafeConditionsExcelExporter : NpoiExcelExporterBase, IIncidentUnsafeConditionsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentUnsafeConditionsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentUnsafeConditionForViewDto> incidentUnsafeConditions)
        {
            return CreateExcelPackage(
                "IncidentUnsafeConditions.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentUnsafeConditions"));

                    AddHeader(
                        sheet,
                        L("Name")
                        );

                    AddObjects(
                        sheet, 2, incidentUnsafeConditions,
                        _ => _.IncidentUnsafeCondition.Name
                        );

					
					
                });
        }
    }
}
