using System.Collections.Generic;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;

namespace GRC.ISMS.Master.Exporting
{
    public interface ITblITAssetSubCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblITAssetSubCategoryForViewDto> tblITAssetSubCategories);
    }
}