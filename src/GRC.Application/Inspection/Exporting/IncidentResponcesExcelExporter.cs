using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentResponcesExcelExporter : NpoiExcelExporterBase, IIncidentResponcesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentResponcesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentResponceForViewDto> incidentResponces)
        {
            return CreateExcelPackage(
                "IncidentResponces.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentResponces"));

                    AddHeader(
                        sheet,
                        L("Reportable"),
                        L("ExternalOrganization"),
                        L("WhoNoified"),
                        L("NotifiedDate"),
                        L("PriorIncident"),
                        L("IncidentCondition"),
                        L("IncidentRisk"),
                        L("DirectCause"),
                        L("RCA"),
                        L("RCADescription"),
                        L("LWD"),
                        L("IncidentCostId"),
                        L("InvestigationRequired"),
                        L("TargetDate"),
                        L("IncidentCalculatorId"),
                        (L("User")) + L("Name"),
                        (L("Incident")) + L("IncidentCode")
                        );

                    AddObjects(
                        sheet, 2, incidentResponces,
                        _ => _.IncidentResponce.Reportable,
                        _ => _.IncidentResponce.ExternalOrganization,
                        _ => _.IncidentResponce.WhoNoified,
                        _ => _timeZoneConverter.Convert(_.IncidentResponce.NotifiedDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.IncidentResponce.PriorIncident,
                        _ => _.IncidentResponce.IncidentCondition,
                        _ => _.IncidentResponce.IncidentRisk,
                        _ => _.IncidentResponce.DirectCause,
                        _ => _.IncidentResponce.RCA,
                        _ => _.IncidentResponce.RCADescription,
                        _ => _.IncidentResponce.LWD,
                        _ => _.IncidentResponce.IncidentCostId,
                        _ => _.IncidentResponce.InvestigationRequired,
                        _ => _timeZoneConverter.Convert(_.IncidentResponce.TargetDate, _abpSession.TenantId, _abpSession.GetUserId()),
                        _ => _.IncidentResponce.IncidentCalculatorId,
                        _ => _.UserName,
                        _ => _.IncidentIncidentCode
                        );

					
					for (var i = 1; i <= incidentResponces.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[4], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(4);for (var i = 1; i <= incidentResponces.Count; i++)
                    {
                        SetCellDataFormat(sheet.GetRow(i).Cells[14], "yyyy-mm-dd");
                    }
                    sheet.AutoSizeColumn(14);
                });
        }
    }
}
