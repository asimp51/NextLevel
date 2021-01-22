using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ExternalIssueImpactsExcelExporter : NpoiExcelExporterBase, IExternalIssueImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ExternalIssueImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetExternalIssueImpactForViewDto> externalIssueImpacts)
        {
            return CreateExcelPackage(
                "ExternalIssueImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ExternalIssueImpacts"));

                    AddHeader(
                        sheet,
                        L("ExternalIssueId"),
                        L("PositiveImpact"),
                        L("NegativeImpact")
                        );

                    AddObjects(
                        sheet, 2, externalIssueImpacts,
                        _ => _.ExternalIssueImpact.ExternalIssueId,
                        _ => _.ExternalIssueImpact.PositiveImpact,
                        _ => _.ExternalIssueImpact.NegativeImpact
                        );

					
					
                });
        }
    }
}
