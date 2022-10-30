using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class ProjectTagsExcelExporter : NpoiExcelExporterBase, IProjectTagsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectTagsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectTagForViewDto> projectTags)
        {
            return CreateExcelPackage(
                "ProjectTags.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectTags"));

                    AddHeader(
                        sheet,
                        L("Tag"),
                        (L("Project")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, projectTags,
                        _ => _.ProjectTag.Tag,
                        _ => _.ProjectName
                        );

					
					
                });
        }
    }
}
