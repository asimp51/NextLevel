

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
	[AbpAuthorize(AppPermissions.Pages_InternalAuditPlans)]
    public class InternalAuditPlansAppService : GRCAppServiceBase, IInternalAuditPlansAppService
    {
		 private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
		 private readonly IInternalAuditPlansExcelExporter _internalAuditPlansExcelExporter;
		 

		  public InternalAuditPlansAppService(IRepository<InternalAuditPlan> internalAuditPlanRepository, IInternalAuditPlansExcelExporter internalAuditPlansExcelExporter ) 
		  {
			_internalAuditPlanRepository = internalAuditPlanRepository;
			_internalAuditPlansExcelExporter = internalAuditPlansExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input)
         {
			
			var filteredInternalAuditPlans = _internalAuditPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter);

			var pagedAndFilteredInternalAuditPlans = filteredInternalAuditPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlans = from o in pagedAndFilteredInternalAuditPlans
                         select new GetInternalAuditPlanForViewDto() {
							InternalAuditPlan = new InternalAuditPlanDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlans.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanForViewDto>(
                totalCount,
                await internalAuditPlans.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.GetAsync(id);

            var output = new GetInternalAuditPlanForViewDto { InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(internalAuditPlan) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Edit)]
		 public async Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditPlanForEditOutput {InternalAuditPlan = ObjectMapper.Map<CreateOrEditInternalAuditPlanDto>(internalAuditPlan)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInternalAuditPlanDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);

			
			if (AbpSession.TenantId != null)
			{
				internalAuditPlan.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _internalAuditPlanRepository.InsertAsync(internalAuditPlan);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlan);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInternalAuditPlansToExcel(GetAllInternalAuditPlansForExcelInput input)
         {
			
			var filteredInternalAuditPlans = _internalAuditPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter);

			var query = (from o in filteredInternalAuditPlans
                         select new GetInternalAuditPlanForViewDto() { 
							InternalAuditPlan = new InternalAuditPlanDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Id = o.Id
							}
						 });


            var internalAuditPlanListDtos = await query.ToListAsync();

            return _internalAuditPlansExcelExporter.ExportToFile(internalAuditPlanListDtos);
         }


    }
}