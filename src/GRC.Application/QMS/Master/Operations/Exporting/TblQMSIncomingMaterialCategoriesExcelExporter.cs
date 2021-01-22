using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.Operations.Exporting
{
    public class TblQMSIncomingMaterialCategoriesExcelExporter : NpoiExcelExporterBase, ITblQMSIncomingMaterialCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSIncomingMaterialCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSIncomingMaterialCategoryForViewDto> tblQMSIncomingMaterialCategories)
        {
            return CreateExcelPackage(
                "TblQMSIncomingMaterialCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSIncomingMaterialCategories"));

                    AddHeader(
                        sheet,
                        L("IncomingMaterialCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSIncomingMaterialCategories,
                        _ => _.TblQMSIncomingMaterialCategory.IncomingMaterialCategoryName
                        );

					
					
                });
        }
    }
}
