using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class LinkedCorporateObjectivesExcelExporter : NpoiExcelExporterBase, ILinkedCorporateObjectivesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LinkedCorporateObjectivesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLinkedCorporateObjectiveForViewDto> linkedCorporateObjectives)
        {
            return CreateExcelPackage(
                "LinkedCorporateObjectives.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LinkedCorporateObjectives"));

                    AddHeader(
                        sheet,
                        (L("Objective")) + L("Description"),
                        (L("CorporateObjective")) + L("Objective")
                        );

                    AddObjects(
                        sheet, 2, linkedCorporateObjectives,
                        _ => _.ObjectiveDescription,
                        _ => _.CorporateObjectiveObjective
                        );

					
					
                });
        }
    }
}
