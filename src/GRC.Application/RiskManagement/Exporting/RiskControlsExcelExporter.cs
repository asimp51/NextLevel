using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskControlsExcelExporter : NpoiExcelExporterBase, IRiskControlsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskControlsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskControlForViewDto> riskControls)
        {
            return CreateExcelPackage(
                "RiskControls.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskControls"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("Color"),
                        L("ControlLimit"),
                        (L("RiskHazard")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskControls,
                        _ => _.RiskControl.Description,
                        _ => _.RiskControl.Color,
                        _ => _.RiskControl.ControlLimit,
                        _ => _.RiskHazardDescription
                        );

					
					
                });
        }
    }
}
