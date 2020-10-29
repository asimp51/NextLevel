using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.Dto;

namespace GRC.MRM.Exporting
{
    public interface IManagementReviewAgendasExcelExporter
    {
        FileDto ExportToFile(List<GetManagementReviewAgendaForViewDto> managementReviewAgendas);
    }
}