using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentOtherCostsExcelExporter : NpoiExcelExporterBase, IIncidentOtherCostsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentOtherCostsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentOtherCostForViewDto> incidentOtherCosts)
        {
            return CreateExcelPackage(
                "IncidentOtherCosts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentOtherCosts"));

                    AddHeader(
                        sheet,
                        L("Cost"),
                        L("Description"),
                        (L("IncidentCostHead")) + L("HeadName")
                        );

                    AddObjects(
                        sheet, 2, incidentOtherCosts,
                        _ => _.IncidentOtherCost.Cost,
                        _ => _.IncidentOtherCost.Description,
                        _ => _.IncidentCostHeadHeadName
                        );

					
					
                });
        }
    }
}
