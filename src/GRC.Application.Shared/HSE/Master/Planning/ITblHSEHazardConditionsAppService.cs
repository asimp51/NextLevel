using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEHazardConditionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEHazardConditionForViewDto>> GetAll(GetAllTblHSEHazardConditionsInput input);

        Task<GetTblHSEHazardConditionForViewDto> GetTblHSEHazardConditionForView(int id);

		Task<GetTblHSEHazardConditionForEditOutput> GetTblHSEHazardConditionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEHazardConditionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEHazardConditionsToExcel(GetAllTblHSEHazardConditionsForExcelInput input);

		
    }
}