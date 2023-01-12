using System.Collections.Generic;
using GRC.Common.Dtos;
using GRC.Dto;

namespace GRC.Common.Exporting
{
    public interface IApplicationRemindersExcelExporter
    {
        FileDto ExportToFile(List<GetApplicationReminderForViewDto> applicationReminders);
    }
}