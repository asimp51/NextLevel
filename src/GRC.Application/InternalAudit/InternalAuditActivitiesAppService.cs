

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_InternalAuditActivities)]
    public class InternalAuditActivitiesAppService : GRCAppServiceBase, IInternalAuditActivitiesAppService
    {
		 private readonly IRepository<InternalAuditActivity> _internalAuditActivityRepository;
		 private readonly IInternalAuditActivitiesExcelExporter _internalAuditActivitiesExcelExporter;
		 

		  public InternalAuditActivitiesAppService(IRepository<InternalAuditActivity> internalAuditActivityRepository, IInternalAuditActivitiesExcelExporter internalAuditActivitiesExcelExporter ) 
		  {
			_internalAuditActivityRepository = internalAuditActivityRepository;
			_internalAuditActivitiesExcelExporter = internalAuditActivitiesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditActivityForViewDto>> GetAll(GetAllInternalAuditActivitiesInput input)
         {
			
			var filteredInternalAuditActivities = _internalAuditActivityRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinStartTimeFilter != null, e => e.StartTime >= input.MinStartTimeFilter)
						.WhereIf(input.MaxStartTimeFilter != null, e => e.StartTime <= input.MaxStartTimeFilter)
						.WhereIf(input.MinEndTimeFilter != null, e => e.EndTime >= input.MinEndTimeFilter)
						.WhereIf(input.MaxEndTimeFilter != null, e => e.EndTime <= input.MaxEndTimeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter);

			var pagedAndFilteredInternalAuditActivities = filteredInternalAuditActivities
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditActivities = from o in pagedAndFilteredInternalAuditActivities
                         select new GetInternalAuditActivityForViewDto() {
							InternalAuditActivity = new InternalAuditActivityDto
							{
                                StartTime = o.StartTime,
                                EndTime = o.EndTime,
                                Description = o.Description,
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditActivities.CountAsync();

            return new PagedResultDto<GetInternalAuditActivityForViewDto>(
                totalCount,
                await internalAuditActivities.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditActivityForViewDto> GetInternalAuditActivityForView(int id)
         {
            var internalAuditActivity = await _internalAuditActivityRepository.GetAsync(id);

            var output = new GetInternalAuditActivityForViewDto { InternalAuditActivity = ObjectMapper.Map<InternalAuditActivityDto>(internalAuditActivity) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivities_Edit)]
		 public async Task<GetInternalAuditActivityForEditOutput> GetInternalAuditActivityForEdit(EntityDto input)
         {
            var internalAuditActivity = await _internalAuditActivityRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditActivityForEditOutput {InternalAuditActivity = ObjectMapper.Map<CreateOrEditInternalAuditActivityDto>(internalAuditActivity)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditActivityDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivities_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditActivityDto input)
         {
            var internalAuditActivity = ObjectMapper.Map<InternalAuditActivity>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditActivity.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditActivityRepository.InsertAsync(internalAuditActivity);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivities_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditActivityDto input)
         {
            var internalAuditActivity = await _internalAuditActivityRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditActivity);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditActivities_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditActivityRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditActivitiesToExcel(GetAllInternalAuditActivitiesForExcelInput input)
         {
			
			var filteredInternalAuditActivities = _internalAuditActivityRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinStartTimeFilter != null, e => e.StartTime >= input.MinStartTimeFilter)
						.WhereIf(input.MaxStartTimeFilter != null, e => e.StartTime <= input.MaxStartTimeFilter)
						.WhereIf(input.MinEndTimeFilter != null, e => e.EndTime >= input.MinEndTimeFilter)
						.WhereIf(input.MaxEndTimeFilter != null, e => e.EndTime <= input.MaxEndTimeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter);

			var query = (from o in filteredInternalAuditActivities
                         select new GetInternalAuditActivityForViewDto() { 
							InternalAuditActivity = new InternalAuditActivityDto
							{
                                StartTime = o.StartTime,
                                EndTime = o.EndTime,
                                Description = o.Description,
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                Id = o.Id
							}
						 });


            var internalAuditActivityListDtos = await query.ToListAsync();

            return _internalAuditActivitiesExcelExporter.ExportToFile(internalAuditActivityListDtos);
         }


    }
}