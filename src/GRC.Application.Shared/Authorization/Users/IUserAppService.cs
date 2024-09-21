using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;
using GRC.Dto;
using GRC.MRM.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Authorization.Users
{
    public interface IUserAppService : IApplicationService
    {
        Task<PagedResultDto<UserListDto>> GetUsers(GetUsersInput input);

        Task<List<UserListDto>> GetUser(string input);

        Task<FileDto> GetUsersToExcel(GetUsersToExcelInput input);

        Task<GetUserForEditOutput> GetUserForEdit(NullableIdDto<long> input);
        Task<List<DesignationLookupTableDto>> GetAllDesignationForTableDropdown();
        Task<List<DepartmentLookupTableDto>> GetAllDepartmentForTableDropdown();

        Task<GetUserPermissionsForEditOutput> GetUserPermissionsForEdit(EntityDto<long> input);

        Task ResetUserSpecificPermissions(EntityDto<long> input);
		Task<IEnumerable<Employee>> UserListWithDepartment();


		Task UpdateUserPermissions(UpdateUserPermissionsInput input);

        Task CreateOrUpdateUser(CreateOrUpdateUserInput input);

        Task DeleteUser(EntityDto<long> input);

        Task UnlockUser(EntityDto<long> input);
    }
}