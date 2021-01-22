using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class InternalIssueImpactsExcelExporter : NpoiExcelExporterBase, IInternalIssueImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalIssueImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalIssueImpactForViewDto> internalIssueImpacts)
        {
            return CreateExcelPackage(
                "InternalIssueImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalIssueImpacts"));

                    AddHeader(
                        sheet,
                        L("InternalIssueId"),
                        L("PositiveImpact"),
                        L("NegativeImpact")
                        );

                    AddObjects(
                        sheet, 2, internalIssueImpacts,
                        _ => _.InternalIssueImpact.InternalIssueId,
                        _ => _.InternalIssueImpact.PositiveImpact,
                        _ => _.InternalIssueImpact.NegativeImpact
                        );

					
					
                });
        }
    }
}
