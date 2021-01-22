using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyContactListsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyContactListForViewDto>> GetAll(GetAllTblHSEEmergencyContactListsInput input);

        Task<GetTblHSEEmergencyContactListForViewDto> GetTblHSEEmergencyContactListForView(int id);

		Task<GetTblHSEEmergencyContactListForEditOutput> GetTblHSEEmergencyContactListForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyContactListDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyContactListsToExcel(GetAllTblHSEEmergencyContactListsForExcelInput input);

		
		Task<List<TblHSEEmergencyContactListTblHSEEmergencyTypeLookupTableDto>> GetAllTblHSEEmergencyTypeForTableDropdown();
		
		Task<List<TblHSEEmergencyContactListTblHSEEmergencyContactCategoryLookupTableDto>> GetAllTblHSEEmergencyContactCategoryForTableDropdown();
		
    }
}