using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class LegendKeysExcelExporter : NpoiExcelExporterBase, ILegendKeysExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public LegendKeysExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetLegendKeyForViewDto> legendKeys)
        {
            return CreateExcelPackage(
                "LegendKeys.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("LegendKeys"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description"),
                        L("Color"),
                        L("IsActive"),
                        L("Min"),
                        L("Max")
                        );

                    AddObjects(
                        sheet, 2, legendKeys,
                        _ => _.LegendKey.Name,
                        _ => _.LegendKey.Description,
                        _ => _.LegendKey.Color,
                        _ => _.LegendKey.IsActive,
                        _ => _.LegendKey.Min,
                        _ => _.LegendKey.Max
                        );

					
					
                });
        }
    }
}
