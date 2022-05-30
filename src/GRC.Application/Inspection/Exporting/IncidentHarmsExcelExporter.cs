using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentHarmsExcelExporter : NpoiExcelExporterBase, IIncidentHarmsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentHarmsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentHarmForViewDto> incidentHarms)
        {
            return CreateExcelPackage(
                "IncidentHarms.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentHarms"));

                    AddHeader(
                        sheet,
                        L("HarmId"),
                        (L("Incident")) + L("IncidentName")
                        );

                    AddObjects(
                        sheet, 2, incidentHarms,
                        _ => _.IncidentHarm.HarmId,
                        _ => _.IncidentIncidentName
                        );

					
					
                });
        }
    }
}
