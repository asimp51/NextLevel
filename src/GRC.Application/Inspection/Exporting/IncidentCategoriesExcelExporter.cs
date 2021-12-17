using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class IncidentCategoriesExcelExporter : NpoiExcelExporterBase, IIncidentCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public IncidentCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetIncidentCategoryForViewDto> incidentCategories)
        {
            return CreateExcelPackage(
                "IncidentCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("IncidentCategories"));

                    AddHeader(
                        sheet,
                        L("CategoryName"),
                        L("Fonticon"),
                        L("IsShow"),
                        L("Favorite"),
                        L("LinkedImage")
                        );

                    AddObjects(
                        sheet, 2, incidentCategories,
                        _ => _.IncidentCategory.CategoryName,
                        _ => _.IncidentCategory.Fonticon,
                        _ => _.IncidentCategory.IsShow,
                        _ => _.IncidentCategory.Favorite,
                        _ => _.IncidentCategory.LinkedImage
                        );

					
					
                });
        }
    }
}
