using System.Collections.Generic;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.QMS.Master.DocumentControl.Exporting
{
    public interface ITblQMSDocumentCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblQMSDocumentCategoryForViewDto> tblQMSDocumentCategories);
    }
}