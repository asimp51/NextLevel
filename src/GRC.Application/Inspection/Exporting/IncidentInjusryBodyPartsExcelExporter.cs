using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentInjusryBodyPartsExcelExporter : NpoiExcelExporterBase, IIncidentInjusryBodyPartsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentInjusryBodyPartsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentInjusryBodyPartForViewDto> incidentInjusryBodyParts)
        {
            return CreateExcelPackage(
                "IncidentInjusryBodyParts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentInjusryBodyParts"));

                    AddHeader(
                        sheet,
                        (L("IncidentInjury")) + L("Description"),
                        (L("BodyPart")) + L("BodyName")
                        );

                    AddObjects(
                        sheet, 2, incidentInjusryBodyParts,
                        _ => _.IncidentInjuryDescription,
                        _ => _.BodyPartBodyName
                        );

					
					
                });
        }
    }
}
