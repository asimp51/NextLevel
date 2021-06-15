using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Improvement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Improvement.Exporting
{
    public class ProjectResourcesExcelExporter : NpoiExcelExporterBase, IProjectResourcesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectResourcesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectResourceForViewDto> projectResources)
        {
            return CreateExcelPackage(
                "ProjectResources.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectResources"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, projectResources,
                        _ => _.ProjectResource.Title,
                        _ => _.ProjectResource.Description
                        );

					
					
                });
        }
    }
}
