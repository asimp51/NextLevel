using GRC.Authorization.Users;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;

namespace GRC.Common
{
    public class RecordPermissionsAppService : GRCAppServiceBase, IRecordPermissionsAppService
    {
        private readonly IRepository<RecordPermission> _recordPermissionRepository;
        private readonly IRecordPermissionsExcelExporter _recordPermissionsExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;

		public RecordPermissionsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<RecordPermission> recordPermissionRepository, IRecordPermissionsExcelExporter recordPermissionsExcelExporter, IRepository<User, long> lookup_userRepository)
        {
            _recordPermissionRepository = recordPermissionRepository;
            _recordPermissionsExcelExporter = recordPermissionsExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _storeProcedureRepository = storeProcedureRepository;


		}

        public async Task<PagedResultDto<GetRecordPermissionForViewDto>> GetAll(GetAllRecordPermissionsInput input)
        {

            var filteredRecordPermissions = _recordPermissionRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.NotifiedUsers.Contains(input.Filter))
                        .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                        .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                        .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                        .WhereIf(input.ViewFilter.HasValue && input.ViewFilter > -1, e => (input.ViewFilter == 1 && e.View) || (input.ViewFilter == 0 && !e.View))
                        .WhereIf(input.EditFilter.HasValue && input.EditFilter > -1, e => (input.EditFilter == 1 && e.Edit) || (input.EditFilter == 0 && !e.Edit))
                        .WhereIf(input.CreateFilter.HasValue && input.CreateFilter > -1, e => (input.CreateFilter == 1 && e.Create) || (input.CreateFilter == 0 && !e.Create))
                        .WhereIf(input.DeleteFilter.HasValue && input.DeleteFilter > -1, e => (input.DeleteFilter == 1 && e.Delete) || (input.DeleteFilter == 0 && !e.Delete))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotifiedUsersFilter), e => e.NotifiedUsers == input.NotifiedUsersFilter)
                        .WhereIf(input.FilledFilter.HasValue && input.FilledFilter > -1, e => (input.FilledFilter == 1 && e.Filled) || (input.FilledFilter == 0 && !e.Filled))
                        .WhereIf(input.EditedFilter.HasValue && input.EditedFilter > -1, e => (input.EditedFilter == 1 && e.Edited) || (input.EditedFilter == 0 && !e.Edited))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var pagedAndFilteredRecordPermissions = filteredRecordPermissions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var recordPermissions = from o in pagedAndFilteredRecordPermissions
                                    join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                    from s1 in j1.DefaultIfEmpty()

                                    select new
                                    {

                                        o.RecordId,
                                        o.ModuleId,
                                        o.View,
                                        o.Edit,
                                        o.Create,
                                        o.Delete,
                                        o.NotifiedUsers,
                                        o.Filled,
                                        o.Edited,
                                        Id = o.Id,
                                        UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                                    };

            var totalCount = await filteredRecordPermissions.CountAsync();

            var dbList = await recordPermissions.ToListAsync();
            var results = new List<GetRecordPermissionForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRecordPermissionForViewDto()
                {
                    RecordPermission = new RecordPermissionDto
                    {

                        RecordId = o.RecordId,
                        ModuleId = o.ModuleId,
                        View = o.View,
                        Edit = o.Edit,
                        Create = o.Create,
                        Delete = o.Delete,
                        NotifiedUsers = o.NotifiedUsers,
                        Filled = o.Filled,
                        Edited = o.Edited,
                        Id = o.Id,
                    },
                    UserName = o.UserName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRecordPermissionForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRecordPermissionForViewDto> GetRecordPermissionForView(int id)
        {
            var recordPermission = await _recordPermissionRepository.GetAsync(id);

            var output = new GetRecordPermissionForViewDto { RecordPermission = ObjectMapper.Map<RecordPermissionDto>(recordPermission) };

            if (output.RecordPermission.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RecordPermission.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task<GetRecordPermissionForEditOutput> GetRecordPermissionForEdit(EntityDto input)
        {
            var recordPermission = await _recordPermissionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRecordPermissionForEditOutput { RecordPermission = ObjectMapper.Map<CreateOrEditRecordPermissionDto>(recordPermission) };

            if (output.RecordPermission.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.RecordPermission.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRecordPermissionDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }


		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);
			var selectListGroups = data
				  .Select(i => i.Department)
				  .Distinct()
				  .ToDictionary(i => i,
					  i => new SelectListGroup
					  {
						  Name = i
					  });
			return data
					   .Select(user => new SelectListItem
					   {
						   Value = user.Id.ToString(),
						   Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
						   Group = selectListGroups[user.Department],
					   });


		}


		protected virtual async Task Create(CreateOrEditRecordPermissionDto input)
        {
            var recordPermission = ObjectMapper.Map<RecordPermission>(input);

            if (AbpSession.TenantId != null)
            {
                recordPermission.TenantId = (int?)AbpSession.TenantId;
            }

            await _recordPermissionRepository.InsertAsync(recordPermission);

        }

        protected virtual async Task Update(CreateOrEditRecordPermissionDto input)
        {
            var recordPermission = await _recordPermissionRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, recordPermission);

        }

        public async Task Delete(EntityDto input)
        {
            await _recordPermissionRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRecordPermissionsToExcel(GetAllRecordPermissionsForExcelInput input)
        {

            var filteredRecordPermissions = _recordPermissionRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.NotifiedUsers.Contains(input.Filter))
                        .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                        .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                        .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
                        .WhereIf(input.ViewFilter.HasValue && input.ViewFilter > -1, e => (input.ViewFilter == 1 && e.View) || (input.ViewFilter == 0 && !e.View))
                        .WhereIf(input.EditFilter.HasValue && input.EditFilter > -1, e => (input.EditFilter == 1 && e.Edit) || (input.EditFilter == 0 && !e.Edit))
                        .WhereIf(input.CreateFilter.HasValue && input.CreateFilter > -1, e => (input.CreateFilter == 1 && e.Create) || (input.CreateFilter == 0 && !e.Create))
                        .WhereIf(input.DeleteFilter.HasValue && input.DeleteFilter > -1, e => (input.DeleteFilter == 1 && e.Delete) || (input.DeleteFilter == 0 && !e.Delete))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotifiedUsersFilter), e => e.NotifiedUsers == input.NotifiedUsersFilter)
                        .WhereIf(input.FilledFilter.HasValue && input.FilledFilter > -1, e => (input.FilledFilter == 1 && e.Filled) || (input.FilledFilter == 0 && !e.Filled))
                        .WhereIf(input.EditedFilter.HasValue && input.EditedFilter > -1, e => (input.EditedFilter == 1 && e.Edited) || (input.EditedFilter == 0 && !e.Edited))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var query = (from o in filteredRecordPermissions
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetRecordPermissionForViewDto()
                         {
                             RecordPermission = new RecordPermissionDto
                             {
                                 RecordId = o.RecordId,
                                 ModuleId = o.ModuleId,
                                 View = o.View,
                                 Edit = o.Edit,
                                 Create = o.Create,
                                 Delete = o.Delete,
                                 NotifiedUsers = o.NotifiedUsers,
                                 Filled = o.Filled,
                                 Edited = o.Edited,
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });

            var recordPermissionListDtos = await query.ToListAsync();

            return _recordPermissionsExcelExporter.ExportToFile(recordPermissionListDtos);
        }

        public async Task<List<RecordPermissionUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new RecordPermissionUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}