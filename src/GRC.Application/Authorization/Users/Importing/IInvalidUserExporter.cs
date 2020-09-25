using System.Collections.Generic;
using GRC.Authorization.Users.Importing.Dto;
using GRC.Dto;

namespace GRC.Authorization.Users.Importing
{
    public interface IInvalidUserExporter
    {
        FileDto ExportToFile(List<ImportUserDto> userListDtos);
    }
}
