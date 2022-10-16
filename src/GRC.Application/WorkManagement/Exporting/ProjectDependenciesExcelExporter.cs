using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class ProjectDependenciesExcelExporter : NpoiExcelExporterBase, IProjectDependenciesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectDependenciesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectDependencyForViewDto> projectDependencies)
        {
            return CreateExcelPackage(
                "ProjectDependencies.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectDependencies"));

                    AddHeader(
                        sheet,
                        L("Type"),
                        L("Dependency"),
                        (L("Project")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, projectDependencies,
                        _ => _.ProjectDependency.Type,
                        _ => _.ProjectDependency.Dependency,
                        _ => _.ProjectName
                        );

					
					
                });
        }
    }
}
