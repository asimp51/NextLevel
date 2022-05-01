using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentCostsExcelExporter : NpoiExcelExporterBase, IIncidentCostsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentCostsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentCostForViewDto> incidentCosts)
        {
            return CreateExcelPackage(
                "IncidentCosts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentCosts"));

                    AddHeader(
                        sheet,
                        L("WorkerRate"),
                        L("SupervisorRate"),
                        L("ManagerRate"),
                        L("ExecutiveManagement"),
                        L("IsActive"),
                        (L("Country")) + L("currency_name")
                        );

                    AddObjects(
                        sheet, 2, incidentCosts,
                        _ => _.IncidentCost.WorkerRate,
                        _ => _.IncidentCost.SupervisorRate,
                        _ => _.IncidentCost.ManagerRate,
                        _ => _.IncidentCost.ExecutiveManagement,
                        _ => _.IncidentCost.IsActive,
                        _ => _.Countrycurrency_name
                        );

					
					
                });
        }
    }
}
