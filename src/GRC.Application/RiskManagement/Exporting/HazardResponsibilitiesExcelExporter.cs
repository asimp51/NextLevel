using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class HazardResponsibilitiesExcelExporter : NpoiExcelExporterBase, IHazardResponsibilitiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public HazardResponsibilitiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetHazardResponsibilityForViewDto> hazardResponsibilities)
        {
            return CreateExcelPackage(
                "HazardResponsibilities.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("HazardResponsibilities"));

                    AddHeader(
                        sheet,
                        (L("RiskHazard")) + L("Description"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, hazardResponsibilities,
                        _ => _.RiskHazardDescription,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
