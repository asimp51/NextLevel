using Abp.Organizations;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.DocumentControl.Exporting;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.Authorization.Users;
using GRC.Common;
using System.Reflection;
using Abp.Domain.Uow;
using GRC.Authorization.Users.Dto;
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using NPOI.HPSF;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

namespace GRC.DocumentControl
{
    [AbpAuthorize(AppPermissions.Pages_FormBuilders)]
    public class FormBuildersAppService : GRCAppServiceBase, IFormBuildersAppService
    {
        private readonly IRepository<FormBuilder> _formBuilderRepository;
        private readonly IFormBuildersExcelExporter _formBuildersExcelExporter;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<RecordGroupType> _recordGroupTypeRepository;
		private readonly IRepository<FormEntry> _formEntryRepository;
		private readonly IRepository<FormFile> _formFileRepository;
        private readonly IRepository<RecordPermission> _recordPermissionRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IBlobMethods _blobMethods;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FormBuildersAppService(IHttpContextAccessor httpContextAccessor,IStoreProcedureRepository storeProcedureRepository,IBlobMethods blobMethods,IUnitOfWorkManager unitOfWorkManager, IRepository<RecordPermission> recordPermissionRepository,IRepository<FormFile> formFileRepository,IRepository<FormEntry> formEntryRepository,IRepository<RecordGroupType> recordGroupTypeRepository,IRepository<FormBuilder> formBuilderRepository, IFormBuildersExcelExporter formBuildersExcelExporter, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _blobMethods = blobMethods;
            _formBuilderRepository = formBuilderRepository;
            _formBuildersExcelExporter = formBuildersExcelExporter;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _recordGroupTypeRepository = recordGroupTypeRepository;
            _formEntryRepository = formEntryRepository;
            _formFileRepository = formFileRepository;
            _recordPermissionRepository = recordPermissionRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _storeProcedureRepository = storeProcedureRepository;
        }

        public async Task<List<RecordGroupTypeDto>> GetAllByRecordGroup()
        {
            var recordGroup = ObjectMapper.Map<List<RecordGroupTypeDto>>(_recordGroupTypeRepository.GetAll());


            return recordGroup;
        }

        public async Task<PagedResultDto<GetFormBuilderForViewDto>> GetAll(GetAllFormBuildersInput input)
        {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredFormBuilders = _formBuilderRepository.GetAll()
           .Include(e => e.OrganizationUnitFk)
           .Include(e => e.FormEntries)
           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FormName.Contains(input.Filter) || e.FormDescription.Contains(input.Filter) || e.FormEntries.Any(c => c.JsonData.Contains(input.Filter)))
            .WhereIf(input.Department != null, e => e.OrganizationUnitId == input.Department)
            .WhereIf(input.RecordGroup != null, e => e.RecordGroupTypeId == input.RecordGroup)
           .WhereIf((input.IsCreated == 1 && input.NameFilter!=null), e => e.CreatorUserId == input.NameFilter)
           .WhereIf((input.IsCreated == 2 && input.NameFilter != null), e => e.FormEntries.Any(c => c.CreatorUserId == input.NameFilter))
           .WhereIf((input.IsCreated == 1 && input.From!=null && input.To!=null), e => e.CreationTime >= input.From && e.CreationTime <= input.To)
           .WhereIf((input.IsCreated == 2 && input.From != null && input.To != null), e => e.FormEntries.Any(c=>c.CreationTime >= input.From && c.CreationTime <= input.To));



                var pagedAndFilteredFormBuilders = filteredFormBuilders
                    .OrderBy(input.Sorting ?? "id asc")
                    .PageBy(input);

                var formBuilders = from o in pagedAndFilteredFormBuilders
                                   join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o2 in _recordGroupTypeRepository.GetAll() on o.RecordGroupTypeId equals o2.Id into j2
                                   from s2 in j2.DefaultIfEmpty()

                                   select new
                                   {
                                       o.AutoCode,
                                       o.FormName,
                                       o.FormDescription,
                                       o.IsApproved,
                                       Id = o.Id,
                                       o.Favorite,
                                       o.Type,
                                       OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                       entryCount = o.FormEntries.Count(),
                                       o.FormEntries,
                                       RecordGroupName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                   };

                var totalCount = await filteredFormBuilders.CountAsync();

                var dbList = await formBuilders.ToListAsync();
                var results = new List<GetFormBuilderForViewDto>();

                foreach (var o in dbList)
                {
                    var res = new GetFormBuilderForViewDto()
                    {
                        FormBuilder = new FormBuilderDto
                        {
                            AutoCode = o.AutoCode,
                            FormName = o.FormName,
                            FormDescription = o.FormDescription,
                            IsApproved = o.IsApproved,
                            Id = o.Id,
                            Favorite=o.Favorite,
                            Type=o.Type,
                            Count = o.entryCount,
                            FormEntryList= ObjectMapper.Map<List<FormEntryDto>>(o.FormEntries),
                        },
                        OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                        RecordGroupName = o.RecordGroupName
                    };

                    results.Add(res);
                }

                return new PagedResultDto<GetFormBuilderForViewDto>(
                    totalCount,
                    results
                );

            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);

                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();
                //using (_unitOfWorkManager.Current.EnableFilter("MayHaveOrganizationUnit"))
                //{
                var filteredFormBuilders = _formBuilderRepository.GetAll()
                                .Include(e => e.OrganizationUnitFk)
                                .Include(e => e.FormEntries)
                              .Include(e => e.FormEntries)
           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FormName.Contains(input.Filter) || e.FormDescription.Contains(input.Filter) || e.FormEntries.Any(c => c.JsonData.Contains(input.Filter)))
            .WhereIf(input.Department != null, e => e.OrganizationUnitId == input.Department)
            .WhereIf(input.RecordGroup != null, e => e.RecordGroupTypeId == input.RecordGroup)
           .WhereIf(input.IsCreated == 1, e => e.CreatorUserId == input.NameFilter)
           .WhereIf(input.IsCreated == 2, e => e.FormEntries.Any(c => c.CreatorUserId == input.NameFilter))
           .WhereIf(input.IsCreated == 1, e => e.CreationTime >= input.From && e.CreationTime <= input.To)
           .WhereIf(input.IsCreated == 2, e => e.FormEntries.Any(c => c.CreationTime >= input.From && c.CreationTime <= input.To))
             .Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId));


                var pagedAndFilteredFormBuilders = filteredFormBuilders
                        .OrderBy(input.Sorting ?? "id asc")
                        .PageBy(input);

                    var formBuilders = from o in pagedAndFilteredFormBuilders
                                       join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                       from s1 in j1.DefaultIfEmpty()

                                       join o2 in _recordGroupTypeRepository.GetAll() on o.RecordGroupTypeId equals o2.Id into j2
                                       from s2 in j2.DefaultIfEmpty()

                                       select new
                                       {
                                           o.AutoCode,
                                           o.FormName,
                                           o.FormDescription,
                                           o.IsApproved,
                                           Id = o.Id,
                                           o.Favorite,
                                           o.Type,
                                           OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                           entryCount = o.FormEntries.Count(),
                                           RecordGroupName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                       };

                    var totalCount = await filteredFormBuilders.CountAsync();

                    var dbList = await formBuilders.ToListAsync();
                    var results = new List<GetFormBuilderForViewDto>();

                    foreach (var o in dbList)
                    {
                        var res = new GetFormBuilderForViewDto()
                        {
                            FormBuilder = new FormBuilderDto
                            {
                                AutoCode = o.AutoCode,
                                FormName = o.FormName,
                                FormDescription = o.FormDescription,
                                IsApproved = o.IsApproved,
                                Id = o.Id,
                                Favorite = o.Favorite,
                                Type   = o.Type,
                                Count = o.entryCount
                            },
                            OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                            RecordGroupName = o.RecordGroupName
                        };

                        results.Add(res);
                    }

                    return new PagedResultDto<GetFormBuilderForViewDto>(
                        totalCount,
                        results
                    );
                }


           // }
           

        }

        public async Task<PagedResultDto<GetFormBuilderForViewDto>> GetAllRecordPermission(GetAllFormBuildersInput input)
        {
         
                var filteredFormBuilders = (from fb in _formBuilderRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.FormEntries)
                                            join rp in _recordPermissionRepository.GetAll() on fb.Id equals rp.RecordId into gj
                                            from subpet in gj.DefaultIfEmpty()
                                            where subpet.ModuleId == 14 && subpet.UserId == AbpSession.UserId && subpet.PermissioName == AppPermissions.Pages_FormBuilders_Fill
                                            select new
                                            {
                                                fb.AutoCode,
                                                fb.FormName,
                                                fb.FormDescription,
                                                fb.IsApproved,
                                                fb.Id,
                                                fb.OrganizationUnitId,
                                                fb.RecordGroupTypeId,
                                                subpet.PermissioName


                                            }).AsQueryable();
                var pagedAndFilteredFormBuilders = filteredFormBuilders
      .OrderBy(input.Sorting ?? "id asc")
      .PageBy(input);

                var formBuilders = from o in pagedAndFilteredFormBuilders
                                   join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o2 in _recordGroupTypeRepository.GetAll() on o.RecordGroupTypeId equals o2.Id into j2
                                   from s2 in j2.DefaultIfEmpty()

                                   select new
                                   {
                                       o.AutoCode,
                                       o.FormName,
                                       o.FormDescription,
                                       o.IsApproved,
                                       Id = o.Id,
                                       OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                       RecordGroupName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                       PermissionName = o.PermissioName
                                   };

                var totalCount = await filteredFormBuilders.CountAsync();

                var dbList = await formBuilders.ToListAsync();
                var results = new List<GetFormBuilderForViewDto>();

                foreach (var o in dbList)
                {
                    var res = new GetFormBuilderForViewDto()
                    {
                        FormBuilder = new FormBuilderDto
                        {
                            AutoCode = o.AutoCode,
                            FormName = o.FormName,
                            FormDescription = o.FormDescription,
                            IsApproved = o.IsApproved,
                            Id = o.Id,
                        },
                        OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                        RecordGroupName = o.RecordGroupName,
                        PermissionName = o.PermissionName
                    };

                    results.Add(res);
                }

                return new PagedResultDto<GetFormBuilderForViewDto>(
                    totalCount,
                    results
                );
                        

        }

        public async Task<List<GetFormBuilderForViewDto>> GetAllByCategory(int Id)
        {
     
                var filteredFormBuilders = (from fb in _formBuilderRepository.GetAll()
                       .Include(e => e.OrganizationUnitFk)
                       .Include(e => e.FormEntries)
                                            join rp in _recordPermissionRepository.GetAll() on fb.Id equals rp.RecordId into gj
                                            from subpet in gj.DefaultIfEmpty()
                                            select new
                                            {
                                                fb.AutoCode,
                                                fb.FormName,
                                                fb.FormDescription,
                                                fb.IsApproved,
                                                fb.Id,
                                                fb.OrganizationUnitId,
                                                fb.RecordGroupTypeId,
                                                subpet.PermissioName,
                                                subpet.ModuleId,
                                                subpet.UserId,
                                                Count = fb.FormEntries.Count(),

                                            }).AsQueryable();

                var pagedAndFilteredFormBuilders = filteredFormBuilders;

                var formBuilders = from o in pagedAndFilteredFormBuilders
                                   join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o2 in _recordGroupTypeRepository.GetAll() on o.RecordGroupTypeId equals o2.Id into j2
                                   from s2 in j2.DefaultIfEmpty()

                                   where o.RecordGroupTypeId == Id //&& o.ModuleId == 14
                                   select new
                                   {
                                       o.AutoCode,
                                       o.FormName,
                                       o.FormDescription,
                                       o.IsApproved,
                                       Id = o.Id,
                                       o.PermissioName,
                                       o.UserId,
                                       OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                                       entryCount = o.Count,
                                       RecordGroupName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                                   };


                var dbList = await formBuilders.ToListAsync();
                var results = new List<GetFormBuilderForViewDto>();

                foreach (var o in dbList)
                {
                    var res = new GetFormBuilderForViewDto()
                    {
                        FormBuilder = new FormBuilderDto
                        {
                            AutoCode = o.AutoCode,
                            FormName = o.FormName,
                            FormDescription = o.FormDescription,
                            IsApproved = o.IsApproved,
                            Id = o.Id,
                            Count = o.entryCount
                        },
                        OrganizationUnitDisplayName = o.OrganizationUnitDisplayName,
                        RecordGroupName = o.RecordGroupName,
                        PermissionName = o.PermissioName,
                        UserId = o.UserId
                    };

                    results.Add(res);
                }
                return results.ToList();
           

        }


        public async Task<List<FormEntryDto>> GetAllRecords(int Id)
        {

            var filteredFormBuilders = ObjectMapper.Map<List<FormEntryDto>>(_formEntryRepository.GetAll().Where(fb => fb.FormBuilderId == Id));
                        
            
            return  filteredFormBuilders.ToList();


        }
        public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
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
                           Disabled = !user.ActivateLogin
                       });


        }



        public async Task<GetFormBuilderForViewDto> GetFormBuilderForView(int id)
        {
            var formBuilder = await _formBuilderRepository.GetAsync(id);

            var output = new GetFormBuilderForViewDto { FormBuilder = ObjectMapper.Map<FormBuilderDto>(formBuilder) };

            if (output.FormBuilder.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.FormBuilder.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Edit)]
        public async Task<GetFormBuilderForEditOutput> GetFormBuilderForEdit(EntityDto input)
        {
         
                var formBuilder = await _formBuilderRepository.FirstOrDefaultAsync(input.Id);

                var output = new GetFormBuilderForEditOutput { FormBuilder = ObjectMapper.Map<CreateOrEditFormBuilderDto>(formBuilder) };

                if (output.FormBuilder.OrganizationUnitId != null)
                {
                    var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.FormBuilder.OrganizationUnitId);
                    output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
                }

                return output;
           
           
        }

        public async Task CreateOrEdit(CreateOrEditFormBuilderDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else if(input.IsClone)
            {
                await Clone(input);
            }
            else
            {
                await Update(input);
            }
        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Create)]
        protected virtual async Task Create(CreateOrEditFormBuilderDto input)
        {
            var formBuilder = ObjectMapper.Map<FormBuilder>(input);

            if (AbpSession.TenantId != null)
            {
                formBuilder.TenantId = (int?)AbpSession.TenantId;
            }

            await _formBuilderRepository.InsertAsync(formBuilder);

        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Edit)]
        protected virtual async Task Update(CreateOrEditFormBuilderDto input)
        {
         
                var formBuilder = await _formBuilderRepository.FirstOrDefaultAsync((int)input.Id);
                ObjectMapper.Map(input, formBuilder);
           

        }



        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Edit)]
        public async Task UpdateFavorite(UpdateFavorite input)
        {

            var formBuilder = await _formBuilderRepository.FirstOrDefaultAsync((int)input.Id);
            formBuilder.Favorite= input.Favorite;
            await _formBuilderRepository.UpdateAsync(formBuilder);


        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Edit)]
        protected virtual async Task Clone(CreateOrEditFormBuilderDto input)
        {
         
                var formBuilder = await _formBuilderRepository.FirstOrDefaultAsync((int)input.Id);
                formBuilder.Id = 0;
                await _formBuilderRepository.InsertAsync(formBuilder);
                    


        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Delete)]
        public async Task Delete(EntityDto input)
        {
            
                await _formBuilderRepository.DeleteAsync(input.Id);

        }


        public async Task<string> UploadDocument(FileStream file, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.Name);
            var Extension = Path.GetExtension(file.Name);
            //put the timestamp back in
            //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

            var FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;
            var blob = await _blobMethods.UploadFromStream(file, FileName);

                    // Get a reference to a blob  
                   // CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
               
            
            return URL;
        }


        //public async Task<FileDto> GetFormBuildersToExcel(GetAllFormBuildersForExcelInput input)
        //{

        //    var filteredFormBuilders = _formBuilderRepository.GetAll()
        //                .Include(e => e.OrganizationUnitFk)
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FormName.Contains(input.Filter) || e.FormDescription.Contains(input.Filter) || e.JsonData.Contains(input.Filter))
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.FormName == input.NameFilter)
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.FormDescription == input.DescriptionFilter)
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter)
        //                .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
        //                .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
        //                .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

        //    var query = (from o in filteredFormBuilders
        //                 join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
        //                 from s1 in j1.DefaultIfEmpty()

        //                 select new GetFormBuilderForViewDto()
        //                 {
        //                     FormBuilder = new FormBuilderDto
        //                     {
        // FormName = o.FormName,
        // FormDescription = o.FormDescription,
        //                         JsonData = o.JsonData,
        //                         IsApproved = o.IsApproved,
        //                         Id = o.Id
        //                     },
        //                     OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
        //                 });

        //    var formBuilderListDtos = await query.ToListAsync();

        //    return _formBuildersExcelExporter.ExportToFile(formBuilderListDtos);
        //}

        [AbpAuthorize(AppPermissions.Pages_FormBuilders)]
        public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
        {
            {
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
                var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


                var selectListGroups = data
                .Where(c => c.ParentId == null)
                .Select(i => new
                {
                    Code = i.Code,
                    Group = new SelectListGroup { Name = i.DisplayName }
                })
                .ToDictionary(x => x.Code, x => x.Group);

                // Create the SelectListItems with appropriate groups  
                var selectListItems = data
                .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
                .Select(user => new SelectListItem
                {
                    Value = user.Id.ToString(),
                    Text = user.DisplayName,
                    Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
                })
                .ToList();

                return selectListItems;
            }
        }
        [AbpAuthorize(AppPermissions.Pages_FormBuilders)]
        public async Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllRecordGroupForTableDropdown()
        {
            return await _recordGroupTypeRepository.GetAll()
                .Select(organizationUnit => new FormBuilderOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.Name == null ? "" : organizationUnit.Name.ToString()
                }).ToListAsync();
        }

    }
}