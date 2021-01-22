using System.Collections.Generic;
using GRC.ISMS.Dtos;
using GRC.Dto;

namespace GRC.ISMS.Master.Exporting
{
    public interface ITblAssetCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblAssetCategoryForViewDto> tblAssetCategories);
    }
}