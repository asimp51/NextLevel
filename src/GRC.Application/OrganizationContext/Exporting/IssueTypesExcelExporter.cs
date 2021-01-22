using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class IssueTypesExcelExporter : NpoiExcelExporterBase, IIssueTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IssueTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIssueTypeForViewDto> issueTypes)
        {
            return CreateExcelPackage(
                "IssueTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IssueTypes"));

                    AddHeader(
                        sheet,
                        L("IssueTypeName")
                        );

                    AddObjects(
                        sheet, 2, issueTypes,
                        _ => _.IssueType.IssueTypeName
                        );

					
					
                });
        }
    }
}
