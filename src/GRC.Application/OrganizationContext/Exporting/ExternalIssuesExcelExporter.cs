using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ExternalIssuesExcelExporter : NpoiExcelExporterBase, IExternalIssuesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ExternalIssuesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetExternalIssueForViewDto> externalIssues)
        {
            return CreateExcelPackage(
                "ExternalIssues.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ExternalIssues"));

                    AddHeader(
                        sheet,
                        L("IssueTypeId"),
                        (L("IssueCategory")) + L("IssueCategoryName")
                        );

                    AddObjects(
                        sheet, 2, externalIssues,
                        _ => _.ExternalIssue.IssueTypeId,
                        _ => _.IssueCategoryIssueCategoryName
                        );

					
					
                });
        }
    }
}
