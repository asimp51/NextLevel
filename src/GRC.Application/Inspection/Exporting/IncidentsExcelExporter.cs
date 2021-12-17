using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentsExcelExporter : NpoiExcelExporterBase, IIncidentsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentForViewDto> incidents)
        {
            return CreateExcelPackage(
                "Incidents.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("Incidents"));

                    AddHeader(
                        sheet,
                        L("Priority"),
                        L("Status"),
                        L("DueDate"),
                        L("IncidentName"),
                        L("IncidentDescription"),
                        L("NameReportedby"),
                        L("Location"),
                        L("Latitude"),
                        L("Longitude"),
                        L("IncidentDate"),
                        L("Shift"),
                        L("IsEmployee"),
                        L("EmployeeName"),
                        L("DetailInformation"),
                        (L("User")) + L("Name"),
                        (L("IncidentCategory")) + L("CategoryName"),
                        (L("IncidentSubCategory")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("IncidentAnalysis")) + L("Name"),
                        (L("IncidentTreatment")) + L("Name")
                        );

                    AddObjects(
                        sheet, 2, incidents,
                        _ => _.Incident.Priority,
                        _ => _.Incident.Status,
                        _ => _timeZoneConverter.Convert(_.Incident.DueDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.Incident.IncidentName,
                        _ => _.Incident.IncidentDescription,
                        _ => _.Incident.NameReportedby,
                        _ => _.Incident.Location,
                        _ => _.Incident.Latitude,
                        _ => _.Incident.Longitude,
                        _ => _timeZoneConverter.Convert(_.Incident.IncidentDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.Incident.Shift,
                        _ => _.Incident.IsEmployee,
                        _ => _.Incident.EmployeeName,
                        _ => _.Incident.DetailInformation,
                        _ => _.UserName,
                        _ => _.IncidentCategoryCategoryName,
                        _ => _.IncidentSubCategoryName,
                        _ => _.UserName2,
                        _ => _.UserName3,
                        _ => _.IncidentAnalysisName,
                        _ => _.IncidentTreatmentName
                        );

					
					for (var i = 1; i <= incidents.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[3], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(3);for (var i = 1; i <= incidents.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[10], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(10);
                });
        }
    }
}
