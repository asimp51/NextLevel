using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.MOC.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.MOC.Exporting
{
    public class RiskIdentificationsExcelExporter : NpoiExcelExporterBase, IRiskIdentificationsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskIdentificationsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskIdentificationForViewDto> riskIdentifications)
        {
            return CreateExcelPackage(
                "RiskIdentifications.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("RiskIdentifications"));

                    AddHeader(
                        sheet,
                        L("ControlLimit"),
                        L("Remarks"),
                        (L("RiskCategory")) + L("Title"),
                        (L("ManagementOfChange")) + L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskIdentifications,
                        _ => _.RiskIdentification.ControlLimit,
                        _ => _.RiskIdentification.Remarks,
                        _ => _.RiskCategoryTitle,
                        _ => _.ManagementOfChangeDescription
                        );

                });
        }
    }
}