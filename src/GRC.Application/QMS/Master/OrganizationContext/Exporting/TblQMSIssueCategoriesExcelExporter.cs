using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.OrganizationContext.Exporting
{
    public class TblQMSIssueCategoriesExcelExporter : NpoiExcelExporterBase, ITblQMSIssueCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSIssueCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSIssueCategoryForViewDto> tblQMSIssueCategories)
        {
            return CreateExcelPackage(
                "TblQMSIssueCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSIssueCategories"));

                    AddHeader(
                        sheet,
                        L("IssueCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSIssueCategories,
                        _ => _.TblQMSIssueCategory.IssueCategoryName
                        );

					
					
                });
        }
    }
}
