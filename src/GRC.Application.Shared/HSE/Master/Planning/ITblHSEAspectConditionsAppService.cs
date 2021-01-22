using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEAspectConditionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEAspectConditionForViewDto>> GetAll(GetAllTblHSEAspectConditionsInput input);

        Task<GetTblHSEAspectConditionForViewDto> GetTblHSEAspectConditionForView(int id);

		Task<GetTblHSEAspectConditionForEditOutput> GetTblHSEAspectConditionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEAspectConditionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEAspectConditionsToExcel(GetAllTblHSEAspectConditionsForExcelInput input);

		
    }
}