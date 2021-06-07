using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface ITblTeamsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblTeamForViewDto>> GetAll(GetAllTblTeamsInput input);

        Task<GetTblTeamForViewDto> GetTblTeamForView(int id);

		Task<GetTblTeamForEditOutput> GetTblTeamForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblTeamDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblTeamsToExcel(GetAllTblTeamsForExcelInput input);

		
    }
}