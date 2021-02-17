using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;


namespace GRC.MRM
{
    public interface IManagementReviewsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input);

		Task<GetManagementReviewForEditOutput> GetManagementReviewForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditManagementReviewDto input);

		Task Delete(EntityDto input);

		
		Task<List<ManagementReviewLTMonitoringFrequencyLookupTableDto>> GetAllLTMonitoringFrequencyForTableDropdown();
		
		Task<List<ManagementReviewLTMeetingTypeLookupTableDto>> GetAllLTMeetingTypeForTableDropdown();
		
		Task<PagedResultDto<ManagementReviewOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForLookupTable(GetAllForLookupTableInput input);
		
    }
}