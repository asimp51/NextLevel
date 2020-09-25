using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.Dto;

namespace GRC.MRM.Exporting
{
    public interface IMeetingAgendasExcelExporter
    {
        FileDto ExportToFile(List<GetMeetingAgendaForViewDto> meetingAgendas);
    }
}