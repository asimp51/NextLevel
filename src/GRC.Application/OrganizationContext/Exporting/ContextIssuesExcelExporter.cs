using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ContextIssuesExcelExporter : NpoiExcelExporterBase, IContextIssuesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ContextIssuesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetContextIssueForViewDto> contextIssues)
        {
            return CreateExcelPackage(
                "ContextIssues.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ContextIssues"));

                    AddHeader(
                        sheet,
                        (L("IssueType")) + L("IssueTypeName"),
                        (L("IssueCategory")) + L("IssueCategoryName")
                        );

                    AddObjects(
                        sheet, 2, contextIssues,
                        _ => _.IssueTypeIssueTypeName,
                        _ => _.IssueCategoryIssueCategoryName
                        );

					
					
                });
        }
    }
}
