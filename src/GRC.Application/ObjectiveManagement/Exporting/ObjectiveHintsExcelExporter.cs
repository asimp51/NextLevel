using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class ObjectiveHintsExcelExporter : NpoiExcelExporterBase, IObjectiveHintsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ObjectiveHintsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetObjectiveHintForViewDto> objectiveHints)
        {
            return CreateExcelPackage(
                "ObjectiveHints.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ObjectiveHints"));

                    AddHeader(
                        sheet,
                        L("Hint")
                        );

                    AddObjects(
                        sheet, 2, objectiveHints,
                        _ => _.ObjectiveHint.Hint
                        );

					
					
                });
        }
    }
}
