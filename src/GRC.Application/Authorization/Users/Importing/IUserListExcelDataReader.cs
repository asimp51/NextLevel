using System.Collections.Generic;
using GRC.Authorization.Users.Importing.Dto;
using Abp.Dependency;

namespace GRC.Authorization.Users.Importing
{
    public interface IUserListExcelDataReader: ITransientDependency
    {
        List<ImportUserDto> GetUsersFromExcel(byte[] fileBytes);
    }
}
