using System.Collections.Generic;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;

namespace GRC.ISMS.Master.Exporting
{
    public interface ITblITIncidentCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblITIncidentCategoryForViewDto> tblITIncidentCategories);
    }
}