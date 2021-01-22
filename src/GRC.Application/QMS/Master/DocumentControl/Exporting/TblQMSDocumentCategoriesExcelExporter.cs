using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.QMS.Master.DocumentControl.Exporting
{
    public class TblQMSDocumentCategoriesExcelExporter : NpoiExcelExporterBase, ITblQMSDocumentCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public TblQMSDocumentCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetTblQMSDocumentCategoryForViewDto> tblQMSDocumentCategories)
        {
            return CreateExcelPackage(
                "TblQMSDocumentCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("TblQMSDocumentCategories"));

                    AddHeader(
                        sheet,
                        L("DocumentCategoryName")
                        );

                    AddObjects(
                        sheet, 2, tblQMSDocumentCategories,
                        _ => _.TblQMSDocumentCategory.DocumentCategoryName
                        );

					
					
                });
        }
    }
}
