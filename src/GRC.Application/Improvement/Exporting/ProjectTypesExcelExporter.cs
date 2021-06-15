using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Improvement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Improvement.Exporting
{
    public class ProjectTypesExcelExporter : NpoiExcelExporterBase, IProjectTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectTypeForViewDto> projectTypes)
        {
            return CreateExcelPackage(
                "ProjectTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectTypes"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Icon")
                        );

                    AddObjects(
                        sheet, 2, projectTypes,
                        _ => _.ProjectType.Name,
                        _ => _.ProjectType.Icon
                        );

					
					
                });
        }
    }
}
