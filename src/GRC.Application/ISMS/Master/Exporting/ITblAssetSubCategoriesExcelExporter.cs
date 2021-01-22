using System.Collections.Generic;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;

namespace GRC.ISMS.Master.Exporting
{
    public interface ITblAssetSubCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblAssetSubCategoryForViewDto> tblAssetSubCategories);
    }
}