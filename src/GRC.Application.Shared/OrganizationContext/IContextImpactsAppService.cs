using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IContextImpactsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetContextImpactForViewDto>> GetAll(GetAllContextImpactsInput input);

        Task<GetContextImpactForViewDto> GetContextImpactForView(int id);

		Task<GetContextImpactForEditOutput> GetContextImpactForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditContextImpactDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetContextImpactsToExcel(GetAllContextImpactsForExcelInput input);

		
    }
}