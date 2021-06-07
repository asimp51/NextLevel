using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class ObjectivesExcelExporter : NpoiExcelExporterBase, IObjectivesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ObjectivesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetObjectiveForViewDto> objectives)
        {
            return CreateExcelPackage(
                "Objectives.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Objectives"));

                    AddHeader(
                        sheet,
                        L("Description"),
                        L("IsArchieve"),
                        L("Score"),
                        L("ObjectivePeriod"),
                        L("FromDate"),
                        L("ToDate"),
                        L("IsQuarterly"),
                        L("Progress"),
                        L("IsTeam"),
                        (L("ObjectiveLevel")) + L("LevelName"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("User")) + L("Name"),
                        (L("TblTeam")) + L("TeamName")
                        );

                    AddObjects(
                        sheet, 2, objectives,
                        _ => _.Objective.Description,
                        _ => _.Objective.IsArchieve,
                        _ => _.Objective.Score,
                        _ => _.Objective.ObjectivePeriod,
                        _ => _timeZoneConverter.Convert(_.Objective.FromDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.Objective.ToDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.Objective.IsQuarterly,
                        _ => _.Objective.Progress,
                        _ => _.Objective.IsTeam,
                        _ => _.ObjectiveLevelLevelName,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.UserName,
                        _ => _.TblTeamTeamName
                        );

					
					for (var i = 1; i <= objectives.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[5], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(5);for (var i = 1; i <= objectives.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[6], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(6);
                });
        }
    }
}
