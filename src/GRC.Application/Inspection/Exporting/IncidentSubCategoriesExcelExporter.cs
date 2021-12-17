using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentSubCategoriesExcelExporter : NpoiExcelExporterBase, IIncidentSubCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentSubCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentSubCategoryForViewDto> incidentSubCategories)
        {
            return CreateExcelPackage(
                "IncidentSubCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentSubCategories"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Fonticon"),
                        (L("IncidentCategory")) + L("CategoryName")
                        );

                    AddObjects(
                        sheet, 2, incidentSubCategories,
                        _ => _.IncidentSubCategory.Name,
                        _ => _.IncidentSubCategory.Fonticon,
                        _ => _.IncidentCategoryCategoryName
                        );

					
					
                });
        }
    }
}
