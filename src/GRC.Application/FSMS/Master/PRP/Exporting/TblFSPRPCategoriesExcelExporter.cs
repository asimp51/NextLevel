using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.FSMS.Master.PRP.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.FSMS.Master.PRP.Exporting
{
    public class TblFSPRPCategoriesExcelExporter : NpoiExcelExporterBase, ITblFSPRPCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblFSPRPCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblFSPRPCategoryForViewDto> tblFSPRPCategories)
        {
            return CreateExcelPackage(
                "TblFSPRPCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblFSPRPCategories"));

                    AddHeader(
                        sheet,
                        L("PRPCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblFSPRPCategories,
                        _ => _.TblFSPRPCategory.PRPCategoryName
                        );

					
					
                });
        }
    }
}
