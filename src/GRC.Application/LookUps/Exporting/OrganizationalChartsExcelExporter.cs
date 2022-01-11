using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.LookUps.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.LookUps.Exporting
{
    public class OrganizationalChartsExcelExporter : NpoiExcelExporterBase, IOrganizationalChartsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public OrganizationalChartsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetOrganizationalChartForViewDto> organizationalCharts)
        {
            return CreateExcelPackage(
                "OrganizationalCharts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("OrganizationalCharts"));

                    AddHeader(
                        sheet,
                        L("ParentId"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, organizationalCharts,
                        _ => _.OrganizationalChart.ParentId,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
