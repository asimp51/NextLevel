using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.Master.Exporting
{
    public class TblITAssetSubCategoriesExcelExporter : NpoiExcelExporterBase, ITblITAssetSubCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblITAssetSubCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblITAssetSubCategoryForViewDto> tblITAssetSubCategories)
        {
            return CreateExcelPackage(
                "TblITAssetSubCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblITAssetSubCategories"));

                    AddHeader(
                        sheet,
                        L("AssetSubCategoryName"),
                        (L("TblAssetCategory")) + L("AssetCategory")
                        );

                    AddObjects(
                        sheet, 2, tblITAssetSubCategories,
                        _ => _.TblITAssetSubCategory.AssetSubCategoryName,
                        _ => _.TblAssetCategoryAssetCategory
                        );

					
					
                });
        }
    }
}
