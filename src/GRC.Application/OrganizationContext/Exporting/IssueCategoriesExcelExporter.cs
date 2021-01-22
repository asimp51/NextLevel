using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class IssueCategoriesExcelExporter : NpoiExcelExporterBase, IIssueCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IssueCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIssueCategoryForViewDto> issueCategories)
        {
            return CreateExcelPackage(
                "IssueCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IssueCategories"));

                    AddHeader(
                        sheet,
                        L("IssueCategoryName")
                        );

                    AddObjects(
                        sheet, 2, issueCategories,
                        _ => _.IssueCategory.IssueCategoryName
                        );

					
					
                });
        }
    }
}
