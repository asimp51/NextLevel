using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class RiskHazardsExcelExporter : NpoiExcelExporterBase, IRiskHazardsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public RiskHazardsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetRiskHazardForViewDto> riskHazards)
        {
            return CreateExcelPackage(
                "RiskHazards.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("RiskHazards"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("IsLegelConcern"),
                        L("ExistingControls"),
                        L("BaseRiskRatingName"),
                        L("BaseRiskRatingColor"),
                        L("BaseRiskMatrixToolId"),
                        L("IsBaseRiskAcceptable"),
                        L("IsContigencyPlan"),
                        L("FilePath"),
                        L("ContigencyPlan"),
                        L("ResidualRiskRatingName"),
                        L("ResidualRiskRatingColor"),
                        L("ResidualRiskMatrixToolId"),
                        L("IsResidualRiskAcceptable"),
                        (L("RiskImpact")) + L("Title"),
                        (L("RiskType")) + L("Title"),
                        (L("RiskActivity")) + L("Activity")
                        );

                    AddObjects(
                        sheet, 2, riskHazards,
                        _ => _.RiskHazard.Description,
                        _ => _.RiskHazard.IsLegelConcern,
                        _ => _.RiskHazard.ExistingControls,
                        _ => _.RiskHazard.BaseRiskRatingName,
                        _ => _.RiskHazard.BaseRiskRatingColor,
                        _ => _.RiskHazard.BaseRiskMatrixToolId,
                        _ => _.RiskHazard.IsBaseRiskAcceptable,
                        _ => _.RiskHazard.IsContigencyPlan,
                        _ => _.RiskHazard.FilePath,
                        _ => _.RiskHazard.ContigencyPlan,
                        _ => _.RiskHazard.ResidualRiskRatingName,
                        _ => _.RiskHazard.ResidualRiskRatingColor,
                        _ => _.RiskHazard.ResidualRiskMatrixToolId,
                        _ => _.RiskHazard.IsResidualRiskAcceptable,
                        _ => _.RiskImpactTitle,
                        _ => _.RiskTypeTitle,
                        _ => _.RiskActivityActivity
                        );

					
					
                });
        }
    }
}
