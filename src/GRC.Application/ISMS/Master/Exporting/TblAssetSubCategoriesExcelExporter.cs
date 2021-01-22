using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.Master.Exporting
{
    public class TblAssetSubCategoriesExcelExporter : NpoiExcelExporterBase, ITblAssetSubCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblAssetSubCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblAssetSubCategoryForViewDto> tblAssetSubCategories)
        {
            return CreateExcelPackage(
                "TblAssetSubCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblAssetSubCategories"));

                    AddHeader(
                        sheet,
                        L("AssetSubCategoryName"),
                        (L("TblAssetCategory")) + L("AssetCategory")
                        );

                    AddObjects(
                        sheet, 2, tblAssetSubCategories,
                        _ => _.TblAssetSubCategory.AssetSubCategoryName,
                        _ => _.TblAssetCategoryAssetCategory
                        );

					
					
                });
        }
    }
}
