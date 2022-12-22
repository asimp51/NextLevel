using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class ProjectFileWorkflowsExcelExporter : NpoiExcelExporterBase, IProjectFileWorkflowsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectFileWorkflowsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectFileWorkflowForViewDto> projectFileWorkflows)
        {
            return CreateExcelPackage(
                "ProjectFileWorkflows.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectFileWorkflows"));

                    AddHeader(
                        sheet,
                        L("Comment"),
                        L("Status"),
                        (L("User")) + L("Name"),
                        (L("ProjectFile")) + L("FileName")
                        );

                    AddObjects(
                        sheet, 2, projectFileWorkflows,
                        _ => _.ProjectFileWorkflow.Comment,
                        _ => _.ProjectFileWorkflow.Status,
                        _ => _.UserName,
                        _ => _.ProjectFileFileName
                        );

					
					
                });
        }
    }
}
