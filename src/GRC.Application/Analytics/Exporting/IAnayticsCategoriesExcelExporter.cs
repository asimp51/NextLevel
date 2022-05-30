using System.Collections.Generic;
using GRC.Analytics.Dtos;
using GRC.Dto;

namespace GRC.Analytics.Exporting
{
    public interface IAnayticsCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetAnayticsCategoryForViewDto> anayticsCategories);
    }
}