using System.Collections.Generic;
using Abp.Runtime.Session;
using Abp.Timing.Timezone;
using GRC.DataExporting.Excel.NPOI;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.Storage;

namespace GRC.DocumentControl.Exporting
{
    public class DocumentCategoriesExcelExporter : NpoiExcelExporterBase, IDocumentCategoriesExcelExporter
    {

        private readonly ITimeZoneConverter _timeZoneConverter;
        private readonly IAbpSession _abpSession;

        public DocumentCategoriesExcelExporter(
            ITimeZoneConverter timeZoneConverter,
            IAbpSession abpSession,
			ITempFileCacheManager tempFileCacheManager) :  
	base(tempFileCacheManager)
        {
            _timeZoneConverter = timeZoneConverter;
            _abpSession = abpSession;
        }

        public FileDto ExportToFile(List<GetDocumentCategoryForViewDto> documentCategories)
        {
            return CreateExcelPackage(
                "DocumentCategories.xlsx",
                excelPackage =>
                {
                    
                    var sheet = excelPackage.CreateSheet(L("DocumentCategories"));

                    AddHeader(
                        sheet,
                        L("DocumentCategoryName")
                        );

                    AddObjects(
                        sheet, 2, documentCategories,
                        _ => _.DocumentCategory.DocumentCategoryName
                        );

					
					
                });
        }
    }
}
