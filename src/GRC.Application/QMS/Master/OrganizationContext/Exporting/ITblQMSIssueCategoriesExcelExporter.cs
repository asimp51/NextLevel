using System.Collections.Generic;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.Dto;

namespace GRC.QMS.Master.OrganizationContext.Exporting
{
    public interface ITblQMSIssueCategoriesExcelExporter
    {
        FileDto ExportToFile(List<GetTblQMSIssueCategoryForViewDto> tblQMSIssueCategories);
    }
}