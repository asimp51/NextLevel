using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.Operations.Exporting
{
    public class TblQMSBreakdownCategoriesExcelExporter : NpoiExcelExporterBase, ITblQMSBreakdownCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSBreakdownCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSBreakdownCategoryForViewDto> tblQMSBreakdownCategories)
        {
            return CreateExcelPackage(
                "TblQMSBreakdownCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSBreakdownCategories"));

                    AddHeader(
                        sheet,
                        L("BreakdownCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSBreakdownCategories,
                        _ => _.TblQMSBreakdownCategory.BreakdownCategoryName
                        );

					
					
                });
        }
    }
}
