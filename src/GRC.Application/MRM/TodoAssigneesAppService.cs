using GRC.MRM;
					using System.Collections.Generic;
using GRC.Authorization.Users;
					using System.Collections.Generic;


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
	[AbpAuthorize(AppPermissions.Pages_TodoAssignees)]
    public class TodoAssigneesAppService : GRCAppServiceBase, ITodoAssigneesAppService
    {
		 private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
		 private readonly ITodoAssigneesExcelExporter _todoAssigneesExcelExporter;
		 private readonly IRepository<Todolist,int> _lookup_todolistRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public TodoAssigneesAppService(IRepository<TodoAssignee> todoAssigneeRepository, ITodoAssigneesExcelExporter todoAssigneesExcelExporter , IRepository<Todolist, int> lookup_todolistRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_todoAssigneeRepository = todoAssigneeRepository;
			_todoAssigneesExcelExporter = todoAssigneesExcelExporter;
			_lookup_todolistRepository = lookup_todolistRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetTodoAssigneeForViewDto>> GetAll(GetAllTodoAssigneesInput input)
         {
			
			var filteredTodoAssignees = _todoAssigneeRepository.GetAll()
						.Include( e => e.TodolistFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.TodolistTitleFilter), e => e.TodolistFk != null && e.TodolistFk.Title == input.TodolistTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var pagedAndFilteredTodoAssignees = filteredTodoAssignees
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var todoAssignees = from o in pagedAndFilteredTodoAssignees
                         join o1 in _lookup_todolistRepository.GetAll() on o.TodolistId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetTodoAssigneeForViewDto() {
							TodoAssignee = new TodoAssigneeDto
							{
                                Id = o.Id
							},
                         	TodolistTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredTodoAssignees.CountAsync();

            return new PagedResultDto<GetTodoAssigneeForViewDto>(
                totalCount,
                await todoAssignees.ToListAsync()
            );
         }
		 
		 public async Task<GetTodoAssigneeForViewDto> GetTodoAssigneeForView(int id)
         {
            var todoAssignee = await _todoAssigneeRepository.GetAsync(id);

            var output = new GetTodoAssigneeForViewDto { TodoAssignee = ObjectMapper.Map<TodoAssigneeDto>(todoAssignee) };

		    if (output.TodoAssignee.TodolistId != null)
            {
                var _lookupTodolist = await _lookup_todolistRepository.FirstOrDefaultAsync((int)output.TodoAssignee.TodolistId);
                output.TodolistTitle = _lookupTodolist?.Title?.ToString();
            }

		    if (output.TodoAssignee.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TodoAssignee.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TodoAssignees_Edit)]
		 public async Task<GetTodoAssigneeForEditOutput> GetTodoAssigneeForEdit(EntityDto input)
         {
            var todoAssignee = await _todoAssigneeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTodoAssigneeForEditOutput {TodoAssignee = ObjectMapper.Map<CreateOrEditTodoAssigneeDto>(todoAssignee)};

		    if (output.TodoAssignee.TodolistId != null)
            {
                var _lookupTodolist = await _lookup_todolistRepository.FirstOrDefaultAsync((int)output.TodoAssignee.TodolistId);
                output.TodolistTitle = _lookupTodolist?.Title?.ToString();
            }

		    if (output.TodoAssignee.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TodoAssignee.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTodoAssigneeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TodoAssignees_Create)]
		 protected virtual async Task Create(CreateOrEditTodoAssigneeDto input)
         {
            var todoAssignee = ObjectMapper.Map<TodoAssignee>(input);

			
			if (AbpSession.TenantId != null)
			{
				todoAssignee.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _todoAssigneeRepository.InsertAsync(todoAssignee);
         }

		 [AbpAuthorize(AppPermissions.Pages_TodoAssignees_Edit)]
		 protected virtual async Task Update(CreateOrEditTodoAssigneeDto input)
         {
            var todoAssignee = await _todoAssigneeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, todoAssignee);
         }

		 [AbpAuthorize(AppPermissions.Pages_TodoAssignees_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _todoAssigneeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTodoAssigneesToExcel(GetAllTodoAssigneesForExcelInput input)
         {
			
			var filteredTodoAssignees = _todoAssigneeRepository.GetAll()
						.Include( e => e.TodolistFk)
						.Include( e => e.UserFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.TodolistTitleFilter), e => e.TodolistFk != null && e.TodolistFk.Title == input.TodolistTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

			var query = (from o in filteredTodoAssignees
                         join o1 in _lookup_todolistRepository.GetAll() on o.TodolistId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetTodoAssigneeForViewDto() { 
							TodoAssignee = new TodoAssigneeDto
							{
                                Id = o.Id
							},
                         	TodolistTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var todoAssigneeListDtos = await query.ToListAsync();

            return _todoAssigneesExcelExporter.ExportToFile(todoAssigneeListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TodoAssignees)]
			public async Task<List<TodoAssigneeTodolistLookupTableDto>> GetAllTodolistForTableDropdown()
			{
				return await _lookup_todolistRepository.GetAll()
					.Select(todolist => new TodoAssigneeTodolistLookupTableDto
					{
						Id = todolist.Id,
						DisplayName = todolist == null || todolist.Title == null ? "" : todolist.Title.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_TodoAssignees)]
			public async Task<List<TodoAssigneeUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new TodoAssigneeUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}