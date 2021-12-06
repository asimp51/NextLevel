using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.HSE.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.HSE.Exporting
{
    public class HSECategoriesExcelExporter : NpoiExcelExporterBase, IHSECategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public HSECategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetHSECategoryForViewDto> hseCategories)
        {
            return CreateExcelPackage(
                "HSECategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("HSECategories"));

                    AddHeader(
                        sheet,
                        L("Name"),
                        L("Type"),
                        L("Unit"),
                        L("Fonticon"),
                        L("IsShow")
                        );

                    AddObjects(
                        sheet, 2, hseCategories,
                        _ => _.HSECategory.Name,
                        _ => _.HSECategory.Type,
                        _ => _.HSECategory.Unit,
                        _ => _.HSECategory.Fonticon,
                        _ => _.HSECategory.IsShow
                        );

					
					
                });
        }
    }
}
