using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.Master.Exporting
{
    public class TblAssetCategoriesExcelExporter : NpoiExcelExporterBase, ITblAssetCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblAssetCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblAssetCategoryForViewDto> tblAssetCategories)
        {
            return CreateExcelPackage(
                "TblAssetCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblAssetCategories"));

                    AddHeader(
                        sheet,
                        L("AssetCategory")
                        );

                    AddObjects(
                        sheet, 2, tblAssetCategories,
                        _ => _.TblAssetCategory.AssetCategory
                        );

					
					
                });
        }
    }
}
