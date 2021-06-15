using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Improvement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Improvement.Exporting
{
    public class ProjectGoalsExcelExporter : NpoiExcelExporterBase, IProjectGoalsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectGoalsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectGoalForViewDto> projectGoals)
        {
            return CreateExcelPackage(
                "ProjectGoals.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectGoals"));

                    AddHeader(
                        sheet,
                        (L("ImprovementProject")) + L("Title"),
                        (L("Goal")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, projectGoals,
                        _ => _.ImprovementProjectTitle,
                        _ => _.GoalName
                        );

					
					
                });
        }
    }
}
