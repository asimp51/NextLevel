using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class InternalIssueNegativeImpactsExcelExporter : NpoiExcelExporterBase, IInternalIssueNegativeImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalIssueNegativeImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalIssueNegativeImpactForViewDto> internalIssueNegativeImpacts)
        {
            return CreateExcelPackage(
                "InternalIssueNegativeImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalIssueNegativeImpacts"));

                    AddHeader(
                        sheet,
                        L("InternalIssueId"),
                        L("NegativeImpact")
                        );

                    AddObjects(
                        sheet, 2, internalIssueNegativeImpacts,
                        _ => _.InternalIssueNegativeImpact.InternalIssueId,
                        _ => _.InternalIssueNegativeImpact.NegativeImpact
                        );

					
					
                });
        }
    }
}
