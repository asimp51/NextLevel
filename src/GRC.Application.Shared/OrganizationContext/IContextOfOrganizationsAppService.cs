using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.OrganizationContext.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.Organizations.Dto;

namespace GRC.OrganizationContext
{
    public interface IContextOfOrganizationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetContextOfOrganizationForViewDto>> GetAll(GetAllContextOfOrganizationsInput input);
        Task<PagedResultDto<OrganizationUnitDto>> GetAllDepartment(GetAllContextOfOrganizationsInput input);
        Task<GetContextOfOrganizationForViewDto> GetContextOfOrganizationForView(int id);

		//Task<GetContextOfOrganizationForEditOutput> GetContextOfOrganizationForEdit(EntityDto input);

		Task CreateOrEdit(IList<CreateOrEditContextOfOrganizationDto> input);

		Task Delete(EntityDto input);

		Task<FileDto> GetContextOfOrganizationsToExcel(GetAllContextOfOrganizationsForExcelInput input);

		
    }
}