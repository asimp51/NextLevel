

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_Goals)]
    public class GoalsAppService : GRCAppServiceBase, IGoalsAppService
    {
		 private readonly IRepository<Goal> _goalRepository;
		 private readonly IGoalsExcelExporter _goalsExcelExporter;
		 

		  public GoalsAppService(IRepository<Goal> goalRepository, IGoalsExcelExporter goalsExcelExporter ) 
		  {
			_goalRepository = goalRepository;
			_goalsExcelExporter = goalsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetGoalForViewDto>> GetAll(GetAllGoalsInput input)
         {
			
			var filteredGoals = _goalRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredGoals = filteredGoals
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var goals = from o in pagedAndFilteredGoals
                         select new GetGoalForViewDto() {
							Goal = new GoalDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredGoals.CountAsync();

            return new PagedResultDto<GetGoalForViewDto>(
                totalCount,
                await goals.ToListAsync()
            );
         }
		 
		 public async Task<GetGoalForViewDto> GetGoalForView(int id)
         {
            var goal = await _goalRepository.GetAsync(id);

            var output = new GetGoalForViewDto { Goal = ObjectMapper.Map<GoalDto>(goal) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Goals_Edit)]
		 public async Task<GetGoalForEditOutput> GetGoalForEdit(EntityDto input)
         {
            var goal = await _goalRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetGoalForEditOutput {Goal = ObjectMapper.Map<CreateOrEditGoalDto>(goal)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditGoalDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Goals_Create)]
		 protected virtual async Task Create(CreateOrEditGoalDto input)
         {
            var goal = ObjectMapper.Map<Goal>(input);

			
			if (AbpSession.TenantId != null)
			{
				goal.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _goalRepository.InsertAsync(goal);
         }

		 [AbpAuthorize(AppPermissions.Pages_Goals_Edit)]
		 protected virtual async Task Update(CreateOrEditGoalDto input)
         {
            var goal = await _goalRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, goal);
         }

		 [AbpAuthorize(AppPermissions.Pages_Goals_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _goalRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetGoalsToExcel(GetAllGoalsForExcelInput input)
         {
			
			var filteredGoals = _goalRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredGoals
                         select new GetGoalForViewDto() { 
							Goal = new GoalDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var goalListDtos = await query.ToListAsync();

            return _goalsExcelExporter.ExportToFile(goalListDtos);
         }


    }
}