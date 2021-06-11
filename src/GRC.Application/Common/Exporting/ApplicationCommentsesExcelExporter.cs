using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Common.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Common.Exporting
{
    public class ApplicationCommentsesExcelExporter : NpoiExcelExporterBase, IApplicationCommentsesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ApplicationCommentsesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetApplicationCommentsForViewDto> applicationCommentses)
        {
            return CreateExcelPackage(
                "ApplicationCommentses.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ApplicationCommentses"));

                    AddHeader(
                        sheet,
                        L("Comment"),
                        L("MasterRecordId"),
                        L("ModuleName"),
                        L("ModuleId"),
                        L("Username"),
                        L("FilePath"),
                        L("ParentId"),
                        L("Latitude"),
                        L("Longitude"),
                        L("Coordinates")
                        );

                    AddObjects(
                        sheet, 2, applicationCommentses,
                        _ => _.ApplicationComments.Comment,
                        _ => _.ApplicationComments.MasterRecordId,
                        _ => _.ApplicationComments.ModuleName,
                        _ => _.ApplicationComments.ModuleId,
                        _ => _.ApplicationComments.Username,
                        _ => _.ApplicationComments.FilePath,
                        _ => _.ApplicationComments.ParentId,
                        _ => _.ApplicationComments.Latitude,
                        _ => _.ApplicationComments.Longitude,
                        _ => _.ApplicationComments.Coordinates
                        );

					
					
                });
        }
    }
}
