using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ObjectiveManagement.Exporting
{
    public class CorporateObjectivesExcelExporter : NpoiExcelExporterBase, ICorporateObjectivesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public CorporateObjectivesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetCorporateObjectiveForViewDto> corporateObjectives)
        {
            return CreateExcelPackage(
                "CorporateObjectives.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("CorporateObjectives"));

                    AddHeader(
                        sheet,
                        L("Objective")
                        );

                    AddObjects(
                        sheet, 2, corporateObjectives,
                        _ => _.CorporateObjective.Objective
                        );

					
					
                });
        }
    }
}
