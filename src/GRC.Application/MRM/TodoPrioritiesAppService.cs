

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MRM.Exporting;
using GRC.MRM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.MRM
{
	[AbpAuthorize(AppPermissions.Pages_Administration_TodoPriorities)]
    public class TodoPrioritiesAppService : GRCAppServiceBase, ITodoPrioritiesAppService
    {
		 private readonly IRepository<TodoPriority> _todoPriorityRepository;
		 private readonly ITodoPrioritiesExcelExporter _todoPrioritiesExcelExporter;
		 

		  public TodoPrioritiesAppService(IRepository<TodoPriority> todoPriorityRepository, ITodoPrioritiesExcelExporter todoPrioritiesExcelExporter ) 
		  {
			_todoPriorityRepository = todoPriorityRepository;
			_todoPrioritiesExcelExporter = todoPrioritiesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTodoPriorityForViewDto>> GetAll(GetAllTodoPrioritiesInput input)
         {
			
			var filteredTodoPriorities = _todoPriorityRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var pagedAndFilteredTodoPriorities = filteredTodoPriorities
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var todoPriorities = from o in pagedAndFilteredTodoPriorities
                         select new GetTodoPriorityForViewDto() {
							TodoPriority = new TodoPriorityDto
							{
                                Name = o.Name,
                                Icon = o.Icon,
                                Color = o.Color,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTodoPriorities.CountAsync();

            return new PagedResultDto<GetTodoPriorityForViewDto>(
                totalCount,
                await todoPriorities.ToListAsync()
            );
         }
		 
		 public async Task<GetTodoPriorityForViewDto> GetTodoPriorityForView(int id)
         {
            var todoPriority = await _todoPriorityRepository.GetAsync(id);

            var output = new GetTodoPriorityForViewDto { TodoPriority = ObjectMapper.Map<TodoPriorityDto>(todoPriority) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoPriorities_Edit)]
		 public async Task<GetTodoPriorityForEditOutput> GetTodoPriorityForEdit(EntityDto input)
         {
            var todoPriority = await _todoPriorityRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTodoPriorityForEditOutput {TodoPriority = ObjectMapper.Map<CreateOrEditTodoPriorityDto>(todoPriority)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTodoPriorityDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoPriorities_Create)]
		 protected virtual async Task Create(CreateOrEditTodoPriorityDto input)
         {
            var todoPriority = ObjectMapper.Map<TodoPriority>(input);

			
			if (AbpSession.TenantId != null)
			{
				todoPriority.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _todoPriorityRepository.InsertAsync(todoPriority);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoPriorities_Edit)]
		 protected virtual async Task Update(CreateOrEditTodoPriorityDto input)
         {
            var todoPriority = await _todoPriorityRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, todoPriority);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoPriorities_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _todoPriorityRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTodoPrioritiesToExcel(GetAllTodoPrioritiesForExcelInput input)
         {
			
			var filteredTodoPriorities = _todoPriorityRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Icon.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var query = (from o in filteredTodoPriorities
                         select new GetTodoPriorityForViewDto() { 
							TodoPriority = new TodoPriorityDto
							{
                                Name = o.Name,
                                Icon = o.Icon,
                                Color = o.Color,
                                Id = o.Id
							}
						 });


            var todoPriorityListDtos = await query.ToListAsync();

            return _todoPrioritiesExcelExporter.ExportToFile(todoPriorityListDtos);
         }


    }
}