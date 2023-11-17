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
using Abp.Authorization.Users;
using PayPalCheckoutSdk.Orders;

namespace GRC.Common
{
    public class RecordPermissionsAppService : GRCAppServiceBase, IRecordPermissionsAppService
    {
        private readonly IRepository<RecordPermission> _recordPermissionRepository;
        private readonly IRecordPermissionsExcelExporter _recordPermissionsExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IPermissionManager _permissionManager;
		public RecordPermissionsAppService(IPermissionManager permissionManager,IStoreProcedureRepository storeProcedureRepository,IRepository<RecordPermission> recordPermissionRepository, IRecordPermissionsExcelExporter recordPermissionsExcelExporter, IRepository<User, long> lookup_userRepository)
        {
            _recordPermissionRepository = recordPermissionRepository;
            _recordPermissionsExcelExporter = recordPermissionsExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _permissionManager = permissionManager;

		}

        public async Task<PagedResultDto<GetRecordPermissionForViewDto>> GetAll(GetAllRecordPermissionsInput input)
        {

            var filteredRecordPermissions = _recordPermissionRepository.GetAll()
                        .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                        .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                        .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter);

            var pagedAndFilteredRecordPermissions = filteredRecordPermissions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var recordPermissions = from o in pagedAndFilteredRecordPermissions
                                    
                                    select new
                                    {

                                        o.RecordId,
                                        o.ModuleId,
                                        Id = o.Id,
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
                        Id = o.Id,
                    },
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
            foreach(var p in input.Permissions)
            {
                if(p== "Pages.FormBuilders.View")
                {
                    if(input.ViewUsers !=null)
                    {
                        var Vu = input.ViewUsers.Split(",");
                        foreach (var v in Vu)
                        {

							var vuser = await UserManager.GetUserByIdAsync(Convert.ToInt64(v));
							var vgrantedPermissions = await UserManager.GetGrantedPermissionsAsync(vuser);
							CheckPermissionsToUpdate(vuser, vgrantedPermissions);
							var IsGranted =await UserManager.IsGrantedAsync(vuser.Id, p);
                            if(!IsGranted)
                            {
								var permission = _permissionManager.GetPermission(p);
                                await UserManager.GrantPermissionAsync(vuser, permission);

							}
							
							

							//input.PermissionId = permission.id;
							var recordPermission = ObjectMapper.Map<RecordPermission>(input);
                            recordPermission.PermissioName = p;
							if (AbpSession.TenantId != null)
							{
								recordPermission.TenantId = (int?)AbpSession.TenantId;
							}

							await _recordPermissionRepository.InsertAsync(recordPermission);
						}
					}
                    
                }
               else if(p == "Pages.FormBuilders.Edit")
                {
					var Eu = input.ViewUsers.Split(",");
					foreach (var v in Eu)
					{

						var vuser = await UserManager.GetUserByIdAsync(Convert.ToInt64(v));
						var vgrantedPermissions = await UserManager.GetGrantedPermissionsAsync(vuser);
						CheckPermissionsToUpdate(vuser, vgrantedPermissions);
						var IsGranted = await UserManager.IsGrantedAsync(vuser.Id, p);
						if (!IsGranted)
						{
							var permission = _permissionManager.GetPermission(p);
							await UserManager.GrantPermissionAsync(vuser, permission);

						}



						//input.PermissionId = permission.id;
						var recordPermission = ObjectMapper.Map<RecordPermission>(input);
						recordPermission.PermissioName = p;
						if (AbpSession.TenantId != null)
						{
							recordPermission.TenantId = (int?)AbpSession.TenantId;
						}

						await _recordPermissionRepository.InsertAsync(recordPermission);
					}
				}
				else if (p == "Pages.FormBuilders.Delete")
				{
					var Du = input.ViewUsers.Split(",");
					foreach (var v in Du)
					{

						var vuser = await UserManager.GetUserByIdAsync(Convert.ToInt64(v));
						var vgrantedPermissions = await UserManager.GetGrantedPermissionsAsync(vuser);
						CheckPermissionsToUpdate(vuser, vgrantedPermissions);
						var IsGranted = await UserManager.IsGrantedAsync(vuser.Id, p);
						if (!IsGranted)
						{
							var permission = _permissionManager.GetPermission(p);
							await UserManager.GrantPermissionAsync(vuser, permission);

						}



						//input.PermissionId = permission.id;
						var recordPermission = ObjectMapper.Map<RecordPermission>(input);
						recordPermission.PermissioName = p;
						if (AbpSession.TenantId != null)
						{
							recordPermission.TenantId = (int?)AbpSession.TenantId;
						}

						await _recordPermissionRepository.InsertAsync(recordPermission);
					}
				}
				else if (p == "Pages.FormBuilders.Fill")
				{
					var Fu = input.ViewUsers.Split(",");
					foreach (var v in Fu)
					{

						var vuser = await UserManager.GetUserByIdAsync(Convert.ToInt64(v));
						var vgrantedPermissions = await UserManager.GetGrantedPermissionsAsync(vuser);
						CheckPermissionsToUpdate(vuser, vgrantedPermissions);
						var IsGranted = await UserManager.IsGrantedAsync(vuser.Id, p);
						if (!IsGranted)
						{
							var permission = _permissionManager.GetPermission(p);
							await UserManager.GrantPermissionAsync(vuser, permission);

						}



						//input.PermissionId = permission.id;
						var recordPermission = ObjectMapper.Map<RecordPermission>(input);
						recordPermission.PermissioName = p;
						if (AbpSession.TenantId != null)
						{
							recordPermission.TenantId = (int?)AbpSession.TenantId;
						}

						await _recordPermissionRepository.InsertAsync(recordPermission);
					}
				}

			}
			//var user = await UserManager.GetUserByIdAsync(input.Id);
			//var permissions = PermissionManager.GetAllPermissions();
			//var grantedPermissions = await UserManager.GetGrantedPermissionsAsync(user);
		//	await UserManager.SetGrantedPermissionsAsync(user, grantedPermissions)


			//var recordPermission = ObjectMapper.Map<RecordPermission>(input);

   //         if (AbpSession.TenantId != null)
   //         {
   //             recordPermission.TenantId = (int?)AbpSession.TenantId;
   //         }

   //         await _recordPermissionRepository.InsertAsync(recordPermission);

        }

        protected virtual async Task Update(CreateOrEditRecordPermissionDto input)
        {
            var recordPermission = await _recordPermissionRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, recordPermission);

        }


		private void CheckPermissionsToUpdate(User user, IEnumerable<Permission> permissions)
		{
			if (user.Name == AbpUserBase.AdminUserName &&
				(!permissions.Any(p => p.Name == AppPermissions.Pages_Administration_Roles_Edit) ||
				!permissions.Any(p => p.Name == AppPermissions.Pages_Administration_Users_ChangePermissions)))
			{
				throw new UserFriendlyException(L("YouCannotRemoveUserRolePermissionsFromAdminUser"));
			}
		}

		public async Task Delete(EntityDto input)
        {
            await _recordPermissionRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRecordPermissionsToExcel(GetAllRecordPermissionsForExcelInput input)
        {

            var filteredRecordPermissions = _recordPermissionRepository.GetAll()
                        .WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
                        .WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
                        .WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
                        .WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter);
                       
            var query = (from o in filteredRecordPermissions
                         
                         select new GetRecordPermissionForViewDto()
                         {
                             RecordPermission = new RecordPermissionDto
                             {
                                 RecordId = o.RecordId,
                                 ModuleId = o.ModuleId,
                                 Id = o.Id
                             },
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