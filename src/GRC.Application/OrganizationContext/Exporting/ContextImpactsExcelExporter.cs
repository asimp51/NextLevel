using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ContextImpactsExcelExporter : NpoiExcelExporterBase, IContextImpactsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ContextImpactsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetContextImpactForViewDto> contextImpacts)
        {
            return CreateExcelPackage(
                "ContextImpacts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ContextImpacts"));

                    AddHeader(
                        sheet,
                        L("ContextIssueId"),
                        L("PositiveImapct"),
                        L("NegativeImpact")
                        );

                    AddObjects(
                        sheet, 2, contextImpacts,
                        _ => _.ContextImpact.ContextIssueId,
                        _ => _.ContextImpact.PositiveImapct,
                        _ => _.ContextImpact.NegativeImpact
                        );

					
					
                });
        }
    }
}
