using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.WorkManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.WorkManagement.Exporting
{
    public class ProjectsExcelExporter : NpoiExcelExporterBase, IProjectsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public ProjectsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetProjectForViewDto> projects)
        {
            return CreateExcelPackage(
                "Projects.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Projects"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Description"),
                        L("AccessType"),
                        L("Icon"),
                        L("Color"),
                        L("Startdate"),
                        L("Enddate")
                        );

                    AddObjects(
                        sheet, 2, projects,
                        _ => _.Project.Name,
                        _ => _.Project.Description,
                        _ => _.Project.AccessType,
                        _ => _.Project.Icon,
                        _ => _.Project.Color,
                        _ => _timeZoneConverter.Convert(_.Project.Startdate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _timeZoneConverter.Convert(_.Project.Enddate, _abpSession.TenantId, _abpSession.GetUserId())
                        );

					
					for (var i = 1; i <= projects.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[6], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(6);for (var i = 1; i <= projects.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[7], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(7);
                });
        }
    }
}
