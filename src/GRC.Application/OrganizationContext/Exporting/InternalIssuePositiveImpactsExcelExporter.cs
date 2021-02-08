using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class InternalIssuePositiveImpactsExcelExporter : NpoiExcelExporterBase, IInternalIssuePositiveImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public InternalIssuePositiveImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetInternalIssuePositiveImpactForViewDto> internalIssuePositiveImpacts)
        {
            return CreateExcelPackage(
                "InternalIssuePositiveImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("InternalIssuePositiveImpacts"));

                    AddHeader(
                        sheet,
                        L("InternalIssueId"),
                        L("PositiveImpact")
                        );

                    AddObjects(
                        sheet, 2, internalIssuePositiveImpacts,
                        _ => _.InternalIssuePositiveImpact.InternalIssueId,
                        _ => _.InternalIssuePositiveImpact.PositiveImpact
                        );

					
					
                });
        }
    }
}
