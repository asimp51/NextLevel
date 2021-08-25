using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskHazardResponsibiltiesExcelExporter : NpoiExcelExporterBase, IRiskHazardResponsibiltiesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskHazardResponsibiltiesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskHazardResponsibiltyForViewDto> riskHazardResponsibilties)
        {
            return CreateExcelPackage(
                "RiskHazardResponsibilties.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskHazardResponsibilties"));

                    AddHeader(
                        sheet,
                        (L("RiskHazard")) + L("Description"),
                        (L("User")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, riskHazardResponsibilties,
                        _ => _.RiskHazardDescription,
                        _ => _.UserName
                        );

					
					
                });
        }
    }
}
