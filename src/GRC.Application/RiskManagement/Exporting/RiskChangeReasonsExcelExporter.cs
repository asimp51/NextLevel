using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskChangeReasonsExcelExporter : NpoiExcelExporterBase, IRiskChangeReasonsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskChangeReasonsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskChangeReasonForViewDto> riskChangeReasons)
        {
            return CreateExcelPackage(
                "RiskChangeReasons.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskChangeReasons"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskChangeReasons,
                        _ => _.RiskChangeReason.Title,
                        _ => _.RiskChangeReason.Description
                        );



                });
        }
    }
}
