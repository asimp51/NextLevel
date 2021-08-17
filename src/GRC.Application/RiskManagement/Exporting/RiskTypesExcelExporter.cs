using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskTypesExcelExporter : NpoiExcelExporterBase, IRiskTypesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskTypesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskTypeForViewDto> riskTypes)
        {
            return CreateExcelPackage(
                "RiskTypes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskTypes"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, riskTypes,
                        _ => _.RiskType.Title,
                        _ => _.RiskType.Description
                        );

					
					
                });
        }
    }
}
