using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface IManagementSystemTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetManagementSystemTypeForViewDto>> GetAll(GetAllManagementSystemTypesInput input);

        Task<GetManagementSystemTypeForViewDto> GetManagementSystemTypeForView(int id);

		Task<GetManagementSystemTypeForEditOutput> GetManagementSystemTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditManagementSystemTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetManagementSystemTypesToExcel(GetAllManagementSystemTypesForExcelInput input);

		
    }
}