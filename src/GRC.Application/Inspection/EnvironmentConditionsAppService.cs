

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_EnvironmentConditions)]
    public class EnvironmentConditionsAppService : GRCAppServiceBase, IEnvironmentConditionsAppService
    {
		 private readonly IRepository<EnvironmentCondition> _environmentConditionRepository;
		 private readonly IEnvironmentConditionsExcelExporter _environmentConditionsExcelExporter;
		 

		  public EnvironmentConditionsAppService(IRepository<EnvironmentCondition> environmentConditionRepository, IEnvironmentConditionsExcelExporter environmentConditionsExcelExporter ) 
		  {
			_environmentConditionRepository = environmentConditionRepository;
			_environmentConditionsExcelExporter = environmentConditionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetEnvironmentConditionForViewDto>> GetAll(GetAllEnvironmentConditionsInput input)
         {
			
			var filteredEnvironmentConditions = _environmentConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredEnvironmentConditions = filteredEnvironmentConditions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var environmentConditions = from o in pagedAndFilteredEnvironmentConditions
                         select new GetEnvironmentConditionForViewDto() {
							EnvironmentCondition = new EnvironmentConditionDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredEnvironmentConditions.CountAsync();

            return new PagedResultDto<GetEnvironmentConditionForViewDto>(
                totalCount,
                await environmentConditions.ToListAsync()
            );
         }
		 
		 public async Task<GetEnvironmentConditionForViewDto> GetEnvironmentConditionForView(int id)
         {
            var environmentCondition = await _environmentConditionRepository.GetAsync(id);

            var output = new GetEnvironmentConditionForViewDto { EnvironmentCondition = ObjectMapper.Map<EnvironmentConditionDto>(environmentCondition) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_EnvironmentConditions_Edit)]
		 public async Task<GetEnvironmentConditionForEditOutput> GetEnvironmentConditionForEdit(EntityDto input)
         {
            var environmentCondition = await _environmentConditionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetEnvironmentConditionForEditOutput {EnvironmentCondition = ObjectMapper.Map<CreateOrEditEnvironmentConditionDto>(environmentCondition)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditEnvironmentConditionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_EnvironmentConditions_Create)]
		 protected virtual async Task Create(CreateOrEditEnvironmentConditionDto input)
         {
            var environmentCondition = ObjectMapper.Map<EnvironmentCondition>(input);

			
			if (AbpSession.TenantId != null)
			{
				environmentCondition.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _environmentConditionRepository.InsertAsync(environmentCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_EnvironmentConditions_Edit)]
		 protected virtual async Task Update(CreateOrEditEnvironmentConditionDto input)
         {
            var environmentCondition = await _environmentConditionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, environmentCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_EnvironmentConditions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _environmentConditionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetEnvironmentConditionsToExcel(GetAllEnvironmentConditionsForExcelInput input)
         {
			
			var filteredEnvironmentConditions = _environmentConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredEnvironmentConditions
                         select new GetEnvironmentConditionForViewDto() { 
							EnvironmentCondition = new EnvironmentConditionDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var environmentConditionListDtos = await query.ToListAsync();

            return _environmentConditionsExcelExporter.ExportToFile(environmentConditionListDtos);
         }


    }
}