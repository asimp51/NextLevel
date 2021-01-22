using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEHazardSourcesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEHazardSourceForViewDto>> GetAll(GetAllTblHSEHazardSourcesInput input);

        Task<GetTblHSEHazardSourceForViewDto> GetTblHSEHazardSourceForView(int id);

		Task<GetTblHSEHazardSourceForEditOutput> GetTblHSEHazardSourceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEHazardSourceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEHazardSourcesToExcel(GetAllTblHSEHazardSourcesForExcelInput input);

		
    }
}