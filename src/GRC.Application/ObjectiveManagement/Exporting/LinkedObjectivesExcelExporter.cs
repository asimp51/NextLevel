using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class LinkedObjectivesExcelExporter : NpoiExcelExporterBase, ILinkedObjectivesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LinkedObjectivesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLinkedObjectiveForViewDto> linkedObjectives)
        {
            return CreateExcelPackage(
                "LinkedObjectives.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LinkedObjectives"));

                    AddHeader(
                        sheet,
                        L("LinkedObjectiveId"),
                        (L("Objective")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, linkedObjectives,
                        _ => _.LinkedObjective.LinkedObjectiveId,
                        _ => _.ObjectiveDescription
                        );

					
					
                });
        }
    }
}
