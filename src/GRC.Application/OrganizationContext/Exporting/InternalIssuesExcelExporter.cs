using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class InternalIssuesExcelExporter : NpoiExcelExporterBase, IInternalIssuesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalIssuesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalIssueForViewDto> internalIssues)
        {
            return CreateExcelPackage(
                "InternalIssues.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalIssues"));

                    AddHeader(
                        sheet,
                        L("IssueTypeId"),
                        (L("IssueCategory")) + L("IssueCategoryName")
                        );

                    AddObjects(
                        sheet, 2, internalIssues,
                        _ => _.InternalIssue.IssueTypeId,
                        _ => _.IssueCategoryIssueCategoryName
                        );

					
					
                });
        }
    }
}
