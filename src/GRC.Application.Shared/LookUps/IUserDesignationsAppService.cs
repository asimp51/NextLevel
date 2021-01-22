using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.LookUps
{
    public interface IUserDesignationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetUserDesignationForViewDto>> GetAll(GetAllUserDesignationsInput input);

        Task<GetUserDesignationForViewDto> GetUserDesignationForView(int id);

		Task<GetUserDesignationForEditOutput> GetUserDesignationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditUserDesignationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetUserDesignationsToExcel(GetAllUserDesignationsForExcelInput input);

		
		Task<List<UserDesignationLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown();
		
		Task<List<UserDesignationUserLookupTableDto>> GetAllUserForTableDropdown();
		
    }
}