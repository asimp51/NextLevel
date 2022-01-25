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
                        L("Site"),
                        L("Classification"),
                        L("IsSafe"),
                        L("ObservationSituation"),
                        L("ObservationInvolved"),
                        L("ObservationLocation"),
                        L("ObservationShift"),
                        L("ObservationWitness"),
                        L("ObservationWintnessName"),
                        L("ObservationNotification"),
                        L("Activities"),
                        L("Equipment"),
                        L("WhatHappend"),
                        L("EquipSpecified"),
                        L("EquipAvailable"),
                        L("EquipUsed"),
                        L("IncidentNotified"),
                        L("IncidentNotifiedName"),
                        L("IncidentAnyWitness"),
                        L("IncidentWitnessName"),
                        L("WeatherCondition"),
                        L("PoliceCalled"),
                        L("PoliceDescription"),
                        L("PossibleCause"),
                        L("PossibleAction"),
                        (L("User")) + L("Name"),
                        (L("IncidentCategory")) + L("CategoryName"),
                        (L("IncidentSubCategory")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("IncidentAnalysis")) + L("Name"),
                        (L("IncidentTreatment")) + L("Name"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("IncidentUnsafeCondition")) + L("Name"),
                        (L("IncidentUnsafePeople")) + L("Name"),
                        (L("IncidentPrevention")) + L("Name")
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
                        _ => _.Incident.Site,
                        _ => _.Incident.Classification,
                        _ => _.Incident.IsSafe,
                        _ => _.Incident.ObservationSituation,
                        _ => _.Incident.ObservationInvolved,
                        _ => _.Incident.ObservationLocation,
                        _ => _.Incident.ObservationShift,
                        _ => _.Incident.ObservationWitness,
                        _ => _.Incident.ObservationWintnessName,
                        _ => _.Incident.ObservationNotification,
                        _ => _.Incident.Activities,
                        _ => _.Incident.Equipment,
                        _ => _.Incident.WhatHappend,
                        _ => _.Incident.EquipSpecified,
                        _ => _.Incident.EquipAvailable,
                        _ => _.Incident.EquipUsed,
                        _ => _.Incident.IncidentNotified,
                        _ => _.Incident.IncidentNotifiedName,
                        _ => _.Incident.IncidentAnyWitness,
                        _ => _.Incident.IncidentWitnessName,
                        _ => _.Incident.WeatherCondition,
                        _ => _.Incident.PoliceCalled,
                        _ => _.Incident.PoliceDescription,
                        _ => _.Incident.PossibleCause,
                        _ => _.Incident.PossibleAction,
                        _ => _.UserName,
                        _ => _.IncidentCategoryCategoryName,
                        _ => _.IncidentSubCategoryName,
                        _ => _.UserName2,
                        _ => _.UserName3,
                        _ => _.IncidentAnalysisName,
                        _ => _.IncidentTreatmentName,
                        _ => _.UserName4,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.IncidentUnsafeConditionName,
                        _ => _.IncidentUnsafePeopleName,
                        _ => _.IncidentPreventionName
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
