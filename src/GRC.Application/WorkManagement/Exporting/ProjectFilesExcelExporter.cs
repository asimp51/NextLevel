using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class ProjectFilesExcelExporter : NpoiExcelExporterBase, IProjectFilesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectFilesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectFileForViewDto> projectFiles)
        {
            return CreateExcelPackage(
                "ProjectFiles.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ProjectFiles"));

                    AddHeader(
                        sheet,
                        L("Bytes"),
                        L("FilePath"),
                        L("FileExtension"),
                        L("FileName"),
                        L("FileSize"),
                        (L("Project")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, projectFiles,
                        _ => _.ProjectFile.Bytes,
                        _ => _.ProjectFile.FilePath,
                        _ => _.ProjectFile.FileExtension,
                        _ => _.ProjectFile.FileName,
                        _ => _.ProjectFile.FileSize,
                        _ => _.ProjectName
                        );

					
					
                });
        }
    }
}
