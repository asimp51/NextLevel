using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Inspection.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Inspection.Exporting
{
    public class EventSubCategoriesExcelExporter : NpoiExcelExporterBase, IEventSubCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public EventSubCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetEventSubCategoryForViewDto> eventSubCategories)
        {
            return CreateExcelPackage(
                "EventSubCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("EventSubCategories"));

                    AddHeader(
                        sheet,
                        L("SubCategory"),
                        L("EventId")
                        );

                    AddObjects(
                        sheet, 2, eventSubCategories,
                        _ => _.EventSubCategory.SubCategory,
                        _ => _.EventSubCategory.EventId
                        );

					
					
                });
        }
    }
}
