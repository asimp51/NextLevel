using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.Analytics.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.Analytics.Exporting
{
    public class AnayticsCategoriesExcelExporter : NpoiExcelExporterBase, IAnayticsCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public AnayticsCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetAnayticsCategoryForViewDto> anayticsCategories)
        {
            return CreateExcelPackage(
                "AnayticsCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("AnayticsCategories"));

                    AddHeader(
                        sheet,
                        L("DisplayName"),
                        L("Description")
                        );

                    AddObjects(
                        sheet, 2, anayticsCategories,
                        _ => _.AnayticsCategory.DisplayName,
                        _ => _.AnayticsCategory.Description
                        );

					
					
                });
        }
    }
}
