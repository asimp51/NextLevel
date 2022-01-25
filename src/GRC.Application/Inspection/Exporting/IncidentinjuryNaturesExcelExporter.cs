using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentinjuryNaturesExcelExporter : NpoiExcelExporterBase, IIncidentinjuryNaturesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentinjuryNaturesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentinjuryNatureForViewDto> incidentinjuryNatures)
        {
            return CreateExcelPackage(
                "IncidentinjuryNatures.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentinjuryNatures"));

                    AddHeader(
                        sheet,
                        (L("InjuryNature")) + L("InjuryNatureName"),
                        (L("IncidentInjury")) + L("EmployeeName")
                        );

                    AddObjects(
                        sheet, 2, incidentinjuryNatures,
                        _ => _.InjuryNatureInjuryNatureName,
                        _ => _.IncidentInjuryEmployeeName
                        );

					
					
                });
        }
    }
}
