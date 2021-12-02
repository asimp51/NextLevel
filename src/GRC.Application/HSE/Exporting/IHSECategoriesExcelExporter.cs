using System.Collections.Generic;
using GRC.HSE.Dtos;
using GRC.Dto;

namespace GRC.HSE.Exporting
{
    public interface IHSECategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetHSECategoryForViewDto> hseCategories);
    }
}