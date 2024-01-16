using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.TrainingManagement
{
    public interface ISkillSetRolesAppService : IApplicationService
    {
        Task<PagedResultDto<GetSkillSetRoleForViewDto>> GetAll(GetAllSkillSetRolesInput input);

        Task<GetSkillSetRoleForViewDto> GetSkillSetRoleForView(int id);

        Task<GetSkillSetRoleForEditOutput> GetSkillSetRoleForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSkillSetRoleDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetSkillSetRolesToExcel(GetAllSkillSetRolesForExcelInput input);

        Task<List<SkillSetRoleSkillSetLookupTableDto>> GetAllSkillSetForTableDropdown();

        Task<List<SkillSetRoleRoleLookupTableDto>> GetAllRoleForTableDropdown();

        Task<List<SkillSetRoleLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown();

        Task<List<SkillSetRoleUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}