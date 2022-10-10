using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class ProjectAssigneesExcelExporter : NpoiExcelExporterBase, IProjectAssigneesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectAssigneesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectAssigneeForViewDto> projectAssignees)
        {
            return CreateExcelPackage(
                "ProjectAssignees.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectAssignees"));

                    AddHeader(
                        sheet,
                        (L("Project")) + L("Name"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, projectAssignees,
                        _ => _.ProjectName,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
