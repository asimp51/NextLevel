using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Improvement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Improvement.Exporting
{
    public class ProjectSubTypesExcelExporter : NpoiExcelExporterBase, IProjectSubTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectSubTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectSubTypeForViewDto> projectSubTypes)
        {
            return CreateExcelPackage(
                "ProjectSubTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectSubTypes"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        (L("ProjectType")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, projectSubTypes,
                        _ => _.ProjectSubType.Name,
                        _ => _.ProjectTypeName
                        );

					
					
                });
        }
    }
}
