using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.RiskManagement.Exporting
{
    public class ProjectRisksExcelExporter : NpoiExcelExporterBase, IProjectRisksExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectRisksExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
            ITempFileCacheManager tempFileCacheManager) :
    base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectRiskForViewDto> projectRisks)
        {
            return CreateExcelPackage(
                "ProjectRisks.xlsx",
                excelPackage =>
                {

                    var sheet = excelPackage.CreateSheet(L("ProjectRisks"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("Description"),
                        (L("ProjectSubType")) + L("Title")
                        );

                    AddObjects(
                        sheet, 2, projectRisks,
                        _ => _.ProjectRisk.Title,
                        _ => _.ProjectRisk.Description,
                        _ => _.ProjectSubTypeTitle
                        );

                });
        }
    }
}