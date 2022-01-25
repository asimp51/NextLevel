using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentInjuryTreatmentsExcelExporter : NpoiExcelExporterBase, IIncidentInjuryTreatmentsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentInjuryTreatmentsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentInjuryTreatmentForViewDto> incidentInjuryTreatments)
        {
            return CreateExcelPackage(
                "IncidentInjuryTreatments.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentInjuryTreatments"));

                    AddHeader(
                        sheet,
                        (L("IncidentInjury")) + L("EmployeeName"),
                        (L("IncidentTreatment")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, incidentInjuryTreatments,
                        _ => _.IncidentInjuryEmployeeName,
                        _ => _.IncidentTreatmentName
                        );

					
					
                });
        }
    }
}
