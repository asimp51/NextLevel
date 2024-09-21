using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.MRM
{
	public interface IManagementReviewsAppService : IApplicationService
	{
		Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input);

		Task<GetManagementReviewForViewDto> GetManagementReviewForView(int id);

		Task<GetManagementReviewForEditOutput> GetManagementReviewForEdit(EntityDto input);
        Task<List<GetManagementReview>> GetMinutes();
        Task<IEnumerable<Employee>> UserListWithDepartment();


        Task<object> CreateOrEdit(CreateOrEditManagementReviewDto input);
		

		Task Delete(EntityDto input);
        Task Renotify(EntityDto input);

        //Task<object> GetChartDataWithStatus(EntityDto input);

        Task<List<ManagementReviewLTMeetingTypeLookupTableDto>> GetAllLTMeetingTypeForTableDropdown();

		Task<List<ManagementReviewOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

		Task<List<ManagementReviewLTMonitoringFrequencyLookupTableDto>> GetAllLTMonitoringFrequencyForTableDropdown();

		Task<dynamic> MRMByDepartmentChart();
		Task<dynamic> MRMByMeetingTypeChart();
		Task<dynamic> ByMeetingTypeCount();

	}
}