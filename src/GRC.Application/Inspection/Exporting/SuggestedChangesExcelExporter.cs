using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class SuggestedChangesExcelExporter : NpoiExcelExporterBase, ISuggestedChangesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public SuggestedChangesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetSuggestedChangeForViewDto> suggestedChanges)
        {
            return CreateExcelPackage(
                "SuggestedChanges.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("SuggestedChanges"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description"),
                        (L("Incident")) + L("IncidentName")
                        );

                    AddObjects(
                        sheet, 2, suggestedChanges,
                        _ => _.SuggestedChange.Name,
                        _ => _.SuggestedChange.Description,
                        _ => _.IncidentIncidentName
                        );

					
					
                });
        }
    }
}
