using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Improvement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Improvement.Exporting
{
    public class ImprovementProjectsExcelExporter : NpoiExcelExporterBase, IImprovementProjectsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ImprovementProjectsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetImprovementProjectForViewDto> improvementProjects)
        {
            return CreateExcelPackage(
                "ImprovementProjects.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("ImprovementProjects"));

                    AddHeader(
                        sheet,
                        L("Title"),
                        L("FilePath"),
                        L("Description"),
                        L("Status"),
                        L("Priority"),
                        L("Budget"),
                        L("StartDate"),
                        L("EndDate"),
                        L("Progress"),
                        L("IsApproved"),
                        L("IsTeam"),
                        (L("TblTeam")) + L("TeamName"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("ProjectType")) + L("Name"),
                        (L("ProjectSubType")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, improvementProjects,
                        _ => _.ImprovementProject.Title,
                        _ => _.ImprovementProject.FilePath,
                        _ => _.ImprovementProject.Description,
                        _ => _.ImprovementProject.Status,
                        _ => _.ImprovementProject.Priority,
                        _ => _.ImprovementProject.Budget,
                        _ => _timeZoneConverter.Convert(_.ImprovementProject.StartDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.ImprovementProject.EndDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.ImprovementProject.Progress,
                        _ => _.ImprovementProject.IsApproved,
                        _ => _.ImprovementProject.IsTeam,
                        _ => _.TblTeamTeamName,
                        _ => _.UserName,
                        _ => _.UserName2,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.UserName3,
                        _ => _.ProjectTypeName,
                        _ => _.ProjectSubTypeName
                        );

					
					for (var i = 1; i <= improvementProjects.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[7], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(7);for (var i = 1; i <= improvementProjects.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[8], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(8);
                });
        }
    }
}
