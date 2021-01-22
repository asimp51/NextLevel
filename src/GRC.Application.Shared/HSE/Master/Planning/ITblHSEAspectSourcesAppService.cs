using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Planning
{
    public interface ITblHSEAspectSourcesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEAspectSourceForViewDto>> GetAll(GetAllTblHSEAspectSourcesInput input);

        Task<GetTblHSEAspectSourceForViewDto> GetTblHSEAspectSourceForView(int id);

		Task<GetTblHSEAspectSourceForEditOutput> GetTblHSEAspectSourceForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEAspectSourceDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEAspectSourcesToExcel(GetAllTblHSEAspectSourcesForExcelInput input);

		
    }
}