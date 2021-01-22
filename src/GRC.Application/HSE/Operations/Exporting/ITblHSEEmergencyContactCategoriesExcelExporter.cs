using System.Collections.Generic;
using GRC.HSE.Operations.Dtos;
using GRC.Dto;

namespace GRC.HSE.Operations.Exporting
{
    public interface ITblHSEEmergencyContactCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblHSEEmergencyContactCategoryForViewDto> tblHSEEmergencyContactCategories);
    }
}