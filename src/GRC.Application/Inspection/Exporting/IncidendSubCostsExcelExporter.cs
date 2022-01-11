using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidendSubCostsExcelExporter : NpoiExcelExporterBase, IIncidendSubCostsExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidendSubCostsExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidendSubCostForViewDto> incidendSubCosts)
        {
            return CreateExcelPackage(
                "IncidendSubCosts.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidendSubCosts"));

                    AddHeader(
                        sheet,
                        L("Who"),
                        L("HowMany"),
                        L("HowLong"),
                        (L("IncidentCostHead")) + L("HeadName")
                        );

                    AddObjects(
                        sheet, 2, incidendSubCosts,
                        _ => _.IncidendSubCost.Who,
                        _ => _.IncidendSubCost.HowMany,
                        _ => _.IncidendSubCost.HowLong,
                        _ => _.IncidentCostHeadHeadName
                        );

					
					
                });
        }
    }
}
