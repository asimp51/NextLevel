using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.OrganizationContext.Exporting
{
    public class ContextOfOrganizationsExcelExporter : NpoiExcelExporterBase, IContextOfOrganizationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ContextOfOrganizationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetContextOfOrganizationForViewDto> contextOfOrganizations)
        {
            return CreateExcelPackage(
                "ContextOfOrganizations.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ContextOfOrganizations"));

                    AddHeader(
                        sheet,
                        L("Question"),
                        L("Answer")
                        );

                    AddObjects(
                        sheet, 2, contextOfOrganizations,
                        _ => _.ContextOfOrganization.Question,
                        _ => _.ContextOfOrganization.Answer
                        );

					
					
                });
        }
    }
}
