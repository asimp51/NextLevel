using System.Collections.Generic;
using Abp;
using GRC.Chat.Dto;
using GRC.Dto;

namespace GRC.Chat.Exporting
{
    public interface IChatMessageListExcelExporter
    {
        FileDto ExportToFile(UserIdentifier user, List<ChatMessageExportDto> messages);
    }
}
