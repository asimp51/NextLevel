using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskAppetitesExcelExporter : NpoiExcelExporterBase, IRiskAppetitesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskAppetitesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskAppetiteForViewDto> riskAppetites)
        {
            return CreateExcelPackage(
                "RiskAppetites.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskAppetites"));

                    AddHeader(
                        sheet,
                        L("AppetiteId"),
                        L("Qualitative"),
                        L("Quantitative"),
                        L("Custom"),
                        L("SelectedId"),
                        L("SliderValue"),
                        (L("RiskType")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, riskAppetites,
                        _ => _.RiskAppetite.AppetiteId,
                        _ => _.RiskAppetite.Qualitative,
                        _ => _.RiskAppetite.Quantitative,
                        _ => _.RiskAppetite.Custom,
                        _ => _.RiskAppetite.SelectedId,
                        _ => _.RiskAppetite.SliderValue,
                        _ => _.RiskTypeTitle
                        );

                });
        }
    }
}