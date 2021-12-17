using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentTreatmentsExcelExporter : NpoiExcelExporterBase, IIncidentTreatmentsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentTreatmentsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentTreatmentForViewDto> incidentTreatments)
        {
            return CreateExcelPackage(
                "IncidentTreatments.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentTreatments"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description"),
                        L("FontIcon")
                        );

                    AddObjects(
                        sheet, 2, incidentTreatments,
                        _ => _.IncidentTreatment.Name,
                        _ => _.IncidentTreatment.Description,
                        _ => _.IncidentTreatment.FontIcon
                        );

					
					
                });
        }
    }
}
