using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentInjuriesExcelExporter : NpoiExcelExporterBase, IIncidentInjuriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentInjuriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentInjuryForViewDto> incidentInjuries)
        {
            return CreateExcelPackage(
                "IncidentInjuries.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentInjuries"));

                    AddHeader(
                        sheet,
                        L("EmployeeName"),
                        L("Sex"),
                        L("Age"),
                        L("Organizationname"),
                        L("Description"),
                        (L("User")) + L("Name"),
                        (L("OrganizationUnit")) + L("DisplayName"),
                        (L("LTDesignation")) + L("DesignationTitle"),
                        (L("BodyPart")) + L("BodyName"),
                        (L("InjuryNature")) + L("InjuryNatureName"),
                        (L("IncidentTreatment")) + L("Name"),
                        (L("InjuryClassification")) + L("Name"),
                        (L("Incident")) + L("IncidentName")
                        );

                    AddObjects(
                        sheet, 2, incidentInjuries,
                        _ => _.IncidentInjury.EmployeeName,
                        _ => _.IncidentInjury.Sex,
                        _ => _.IncidentInjury.Age,
                        _ => _.IncidentInjury.Organizationname,
                        _ => _.IncidentInjury.Description,
                        _ => _.UserName,
                        _ => _.OrganizationUnitDisplayName,
                        _ => _.LTDesignationDesignationTitle,
                        _ => _.BodyPartBodyName,
                        _ => _.InjuryNatureInjuryNatureName,
                        _ => _.IncidentTreatmentName,
                        _ => _.InjuryClassificationName,
                        _ => _.IncidentIncidentName
                        );

					
					
                });
        }
    }
}
