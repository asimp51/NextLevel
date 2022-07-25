using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskMatrixesExcelExporter : NpoiExcelExporterBase, IRiskMatrixesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskMatrixesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskMatrixForViewDto> riskMatrixes)
        {
            return CreateExcelPackage(
                "RiskMatrixes.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskMatrixes"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("IsDefault")
                        );

                    AddObjects(
                        sheet, 2, riskMatrixes,
                        _ => _.RiskMatrix.Name,
                        _ => _.RiskMatrix.IsDefault
                        );

					
					
                });
        }
    }
}
