using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;


namespace GRC.OrganizationContext
{
    public interface IInterestedPartiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInterestedPartyForViewDto>> GetAll(GetAllInterestedPartiesInput input);

        Task<GetInterestedPartyForViewDto> GetInterestedPartyForView(int id);

		Task<GetInterestedPartyForEditOutput> GetInterestedPartyForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInterestedPartyDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInterestedPartiesToExcel(GetAllInterestedPartiesForExcelInput input);

		
    }
}