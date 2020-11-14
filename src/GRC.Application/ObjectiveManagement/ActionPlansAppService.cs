

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ObjectiveManagement.Exporting;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ObjectiveManagement
{
	[AbpAuthorize(AppPermissions.Pages_ActionPlans)]
    public class ActionPlansAppService : GRCAppServiceBase, IActionPlansAppService
    {
		 private readonly IRepository<ActionPlan> _actionPlanRepository;
		 private readonly IActionPlansExcelExporter _actionPlansExcelExporter;
		 

		  public ActionPlansAppService(IRepository<ActionPlan> actionPlanRepository, IActionPlansExcelExporter actionPlansExcelExporter ) 
		  {
			_actionPlanRepository = actionPlanRepository;
			_actionPlansExcelExporter = actionPlansExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetActionPlanForViewDto>> GetAll(GetAllActionPlansInput input)
         {
			
			var filteredActionPlans = _actionPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PlanDescription.Contains(input.Filter) || e.RequiredResource.Contains(input.Filter) || e.EvaluationMethod.Contains(input.Filter))
						.WhereIf(input.MinObjectiveIdFilter != null, e => e.ObjectiveId >= input.MinObjectiveIdFilter)
						.WhereIf(input.MaxObjectiveIdFilter != null, e => e.ObjectiveId <= input.MaxObjectiveIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PlanDescriptionFilter),  e => e.PlanDescription == input.PlanDescriptionFilter)
						.WhereIf(input.MinTargetDateFilter != null, e => e.TargetDate >= input.MinTargetDateFilter)
						.WhereIf(input.MaxTargetDateFilter != null, e => e.TargetDate <= input.MaxTargetDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RequiredResourceFilter),  e => e.RequiredResource == input.RequiredResourceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EvaluationMethodFilter),  e => e.EvaluationMethod == input.EvaluationMethodFilter);

			var pagedAndFilteredActionPlans = filteredActionPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var actionPlans = from o in pagedAndFilteredActionPlans
                         select new GetActionPlanForViewDto() {
							ActionPlan = new ActionPlanDto
							{
                                ObjectiveId = o.ObjectiveId,
                                PlanDescription = o.PlanDescription,
                                TargetDate = o.TargetDate,
                                RequiredResource = o.RequiredResource,
                                EvaluationMethod = o.EvaluationMethod,
                                Id = o.Id
							}
						};

            var totalCount = await filteredActionPlans.CountAsync();

            return new PagedResultDto<GetActionPlanForViewDto>(
                totalCount,
                await actionPlans.ToListAsync()
            );
         }
		 
		 public async Task<GetActionPlanForViewDto> GetActionPlanForView(int id)
         {
            var actionPlan = await _actionPlanRepository.GetAsync(id);

            var output = new GetActionPlanForViewDto { ActionPlan = ObjectMapper.Map<ActionPlanDto>(actionPlan) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ActionPlans_Edit)]
		 public async Task<GetActionPlanForEditOutput> GetActionPlanForEdit(EntityDto input)
         {
            var actionPlan = await _actionPlanRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetActionPlanForEditOutput {ActionPlan = ObjectMapper.Map<CreateOrEditActionPlanDto>(actionPlan)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditActionPlanDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ActionPlans_Create)]
		 protected virtual async Task Create(CreateOrEditActionPlanDto input)
         {
            var actionPlan = ObjectMapper.Map<ActionPlan>(input);

			
			if (AbpSession.TenantId != null)
			{
				actionPlan.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _actionPlanRepository.InsertAsync(actionPlan);
         }

		 [AbpAuthorize(AppPermissions.Pages_ActionPlans_Edit)]
		 protected virtual async Task Update(CreateOrEditActionPlanDto input)
         {
            var actionPlan = await _actionPlanRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, actionPlan);
         }

		 [AbpAuthorize(AppPermissions.Pages_ActionPlans_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _actionPlanRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetActionPlansToExcel(GetAllActionPlansForExcelInput input)
         {
			
			var filteredActionPlans = _actionPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PlanDescription.Contains(input.Filter) || e.RequiredResource.Contains(input.Filter) || e.EvaluationMethod.Contains(input.Filter))
						.WhereIf(input.MinObjectiveIdFilter != null, e => e.ObjectiveId >= input.MinObjectiveIdFilter)
						.WhereIf(input.MaxObjectiveIdFilter != null, e => e.ObjectiveId <= input.MaxObjectiveIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PlanDescriptionFilter),  e => e.PlanDescription == input.PlanDescriptionFilter)
						.WhereIf(input.MinTargetDateFilter != null, e => e.TargetDate >= input.MinTargetDateFilter)
						.WhereIf(input.MaxTargetDateFilter != null, e => e.TargetDate <= input.MaxTargetDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RequiredResourceFilter),  e => e.RequiredResource == input.RequiredResourceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EvaluationMethodFilter),  e => e.EvaluationMethod == input.EvaluationMethodFilter);

			var query = (from o in filteredActionPlans
                         select new GetActionPlanForViewDto() { 
							ActionPlan = new ActionPlanDto
							{
                                ObjectiveId = o.ObjectiveId,
                                PlanDescription = o.PlanDescription,
                                TargetDate = o.TargetDate,
                                RequiredResource = o.RequiredResource,
                                EvaluationMethod = o.EvaluationMethod,
                                Id = o.Id
							}
						 });


            var actionPlanListDtos = await query.ToListAsync();

            return _actionPlansExcelExporter.ExportToFile(actionPlanListDtos);
         }


    }
}