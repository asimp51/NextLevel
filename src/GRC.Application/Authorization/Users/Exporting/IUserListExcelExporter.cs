using System.Collections.Generic;
using GRC.Authorization.Users.Dto;
using GRC.Dto;

namespace GRC.Authorization.Users.Exporting
{
    public interface IUserListExcelExporter
    {
        FileDto ExportToFile(List<UserListDto> userListDtos);
    }
}