using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.ISMS.Master.Exporting
{
    public class TblITAssetCategoriesExcelExporter : NpoiExcelExporterBase, ITblITAssetCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblITAssetCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblITAssetCategoryForViewDto> tblITAssetCategories)
        {
            return CreateExcelPackage(
                "TblITAssetCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblITAssetCategories"));

                    AddHeader(
                        sheet,
                        L("AssetCategory")
                        );

                    AddObjects(
                        sheet, 2, tblITAssetCategories,
                        _ => _.TblITAssetCategory.AssetCategory
                        );

					
					
                });
        }
    }
}
