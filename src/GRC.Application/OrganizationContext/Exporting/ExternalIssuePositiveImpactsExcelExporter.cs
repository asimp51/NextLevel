using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ExternalIssuePositiveImpactsExcelExporter : NpoiExcelExporterBase, IExternalIssuePositiveImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ExternalIssuePositiveImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetExternalIssuePositiveImpactForViewDto> externalIssuePositiveImpacts)
        {
            return CreateExcelPackage(
                "ExternalIssuePositiveImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ExternalIssuePositiveImpacts"));

                    AddHeader(
                        sheet,
                        L("ExternalIssueId"),
                        L("PositiveImpact")
                        );

                    AddObjects(
                        sheet, 2, externalIssuePositiveImpacts,
                        _ => _.ExternalIssuePositiveImpact.ExternalIssueId,
                        _ => _.ExternalIssuePositiveImpact.PositiveImpact
                        );

					
					
                });
        }
    }
}
