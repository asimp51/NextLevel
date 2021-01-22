using System.Collections.Generic;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;

namespace GRC.ISMS.Master.Exporting
{
    public interface ITblITIncidentSubCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblITIncidentSubCategoryForViewDto> tblITIncidentSubCategories);
    }
}