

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
	[AbpAuthorize(AppPermissions.Pages_Administration_TodoStatuses)]
    public class TodoStatusesAppService : GRCAppServiceBase, ITodoStatusesAppService
    {
		 private readonly IRepository<TodoStatus> _todoStatusRepository;
		 private readonly ITodoStatusesExcelExporter _todoStatusesExcelExporter;
		 

		  public TodoStatusesAppService(IRepository<TodoStatus> todoStatusRepository, ITodoStatusesExcelExporter todoStatusesExcelExporter ) 
		  {
			_todoStatusRepository = todoStatusRepository;
			_todoStatusesExcelExporter = todoStatusesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTodoStatusForViewDto>> GetAll(GetAllTodoStatusesInput input)
         {
			
			var filteredTodoStatuses = _todoStatusRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Color.Contains(input.Filter) || e.Icon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter);

			var pagedAndFilteredTodoStatuses = filteredTodoStatuses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var todoStatuses = from o in pagedAndFilteredTodoStatuses
                         select new GetTodoStatusForViewDto() {
							TodoStatus = new TodoStatusDto
							{
                                Name = o.Name,
                                Color = o.Color,
                                Icon = o.Icon,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTodoStatuses.CountAsync();

            return new PagedResultDto<GetTodoStatusForViewDto>(
                totalCount,
                await todoStatuses.ToListAsync()
            );
         }
		 
		 public async Task<GetTodoStatusForViewDto> GetTodoStatusForView(int id)
         {
            var todoStatus = await _todoStatusRepository.GetAsync(id);

            var output = new GetTodoStatusForViewDto { TodoStatus = ObjectMapper.Map<TodoStatusDto>(todoStatus) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoStatuses_Edit)]
		 public async Task<GetTodoStatusForEditOutput> GetTodoStatusForEdit(EntityDto input)
         {
            var todoStatus = await _todoStatusRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTodoStatusForEditOutput {TodoStatus = ObjectMapper.Map<CreateOrEditTodoStatusDto>(todoStatus)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTodoStatusDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoStatuses_Create)]
		 protected virtual async Task Create(CreateOrEditTodoStatusDto input)
         {
            var todoStatus = ObjectMapper.Map<TodoStatus>(input);

			
			if (AbpSession.TenantId != null)
			{
				todoStatus.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _todoStatusRepository.InsertAsync(todoStatus);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoStatuses_Edit)]
		 protected virtual async Task Update(CreateOrEditTodoStatusDto input)
         {
            var todoStatus = await _todoStatusRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, todoStatus);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TodoStatuses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _todoStatusRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTodoStatusesToExcel(GetAllTodoStatusesForExcelInput input)
         {
			
			var filteredTodoStatuses = _todoStatusRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Color.Contains(input.Filter) || e.Icon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IconFilter),  e => e.Icon == input.IconFilter);

			var query = (from o in filteredTodoStatuses
                         select new GetTodoStatusForViewDto() { 
							TodoStatus = new TodoStatusDto
							{
                                Name = o.Name,
                                Color = o.Color,
                                Icon = o.Icon,
                                Id = o.Id
							}
						 });


            var todoStatusListDtos = await query.ToListAsync();

            return _todoStatusesExcelExporter.ExportToFile(todoStatusListDtos);
         }


    }
}