using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.MRM.Dtos;

namespace GRC.LookUps
{
    public interface ITblTeamsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblTeamForViewDto>> GetAll(GetAllTblTeamsInput input);
        Task<object> GetTeams();
        Task<object> GetTeamPic(int id);

        
        Task<GetTblTeamForViewDto> GetTblTeamForView(int id);

		Task<GetTblTeamForEditOutput> GetTblTeamForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditTblTeamDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblTeamsToExcel(GetAllTblTeamsForExcelInput input);

		Task<IEnumerable<Employee>> UserListWithDepartment();

    }
}