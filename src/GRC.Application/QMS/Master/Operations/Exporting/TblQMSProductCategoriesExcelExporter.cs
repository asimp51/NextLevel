using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.Operations.Exporting
{
    public class TblQMSProductCategoriesExcelExporter : NpoiExcelExporterBase, ITblQMSProductCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSProductCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSProductCategoryForViewDto> tblQMSProductCategories)
        {
            return CreateExcelPackage(
                "TblQMSProductCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSProductCategories"));

                    AddHeader(
                        sheet,
                        L("ProductCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSProductCategories,
                        _ => _.TblQMSProductCategory.ProductCategoryName
                        );

					
					
                });
        }
    }
}
