using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ExternalIssueNegativeImpactsExcelExporter : NpoiExcelExporterBase, IExternalIssueNegativeImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ExternalIssueNegativeImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetExternalIssueNegativeImpactForViewDto> externalIssueNegativeImpacts)
        {
            return CreateExcelPackage(
                "ExternalIssueNegativeImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ExternalIssueNegativeImpacts"));

                    AddHeader(
                        sheet,
                        L("ExternalIssueId"),
                        L("NegativeImpact")
                        );

                    AddObjects(
                        sheet, 2, externalIssueNegativeImpacts,
                        _ => _.ExternalIssueNegativeImpact.ExternalIssueId,
                        _ => _.ExternalIssueNegativeImpact.NegativeImpact
                        );

					
					
                });
        }
    }
}
