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

        public FormBuildersAppService(IUnitOfWorkManager unitOfWorkManager, IRepository<RecordPermission> recordPermissionRepository,IRepository<FormFile> formFileRepository,IRepository<FormEntry> formEntryRepository,IRepository<RecordGroupType> recordGroupTypeRepository,IRepository<FormBuilder> formBuilderRepository, IFormBuildersExcelExporter formBuildersExcelExporter, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository)
        {
            _formBuilderRepository = formBuilderRepository;
            _formBuildersExcelExporter = formBuildersExcelExporter;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _recordGroupTypeRepository = recordGroupTypeRepository;
            _formEntryRepository = formEntryRepository;
            _formFileRepository = formFileRepository;
            _recordPermissionRepository = recordPermissionRepository;
            _unitOfWorkManager = unitOfWorkManager;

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
                using (_unitOfWorkManager.Current.DisableFilter("MayHaveOrganizationUnit"))
                {
                    var filteredFormBuilders = _formBuilderRepository.GetAll()
                                .Include(e => e.OrganizationUnitFk)
                                .Include(e => e.FormEntries)
                                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FormName.Contains(input.Filter) || e.FormDescription.Contains(input.Filter) || e.JsonData.Contains(input.Filter))
                                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.FormName == input.NameFilter)
                                .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.FormDescription == input.DescriptionFilter)
                                .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter)
                                .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                                .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                                .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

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
            }
            else
            {
                var filteredFormBuilders = _formBuilderRepository.GetAll()
                           .Include(e => e.OrganizationUnitFk)
                           .Include(e => e.FormEntries)
                           .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FormName.Contains(input.Filter) || e.FormDescription.Contains(input.Filter) || e.JsonData.Contains(input.Filter))
                           .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.FormName == input.NameFilter)
                           .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.FormDescription == input.DescriptionFilter)
                           .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter)
                           .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                           .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                           .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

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
           

        }

        public async Task<PagedResultDto<GetFormBuilderForViewDto>> GetAllRecordPermission(GetAllFormBuildersInput input)
        {
            using (CurrentUnitOfWork.DisableFilter("MayHaveOrganizationUnit"))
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
            

        }

        public async Task<List<GetFormBuilderForViewDto>> GetAllByCategory(int Id)
        {
            using (CurrentUnitOfWork.DisableFilter("MayHaveOrganizationUnit"))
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

                                   where o.RecordGroupTypeId == Id && o.ModuleId == 14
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

        }


        public async Task<List<FormEntryDto>> GetAllRecords(int Id)
        {

            var filteredFormBuilders = ObjectMapper.Map<List<FormEntryDto>>(_formEntryRepository.GetAll().Where(fb => fb.FormBuilderId == Id));
                        
            
            return  filteredFormBuilders.ToList();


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
            using (CurrentUnitOfWork.DisableFilter("MayHaveOrganizationUnit"))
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
            using (CurrentUnitOfWork.DisableFilter("MayHaveOrganizationUnit"))
            {
                var formBuilder = await _formBuilderRepository.FirstOrDefaultAsync((int)input.Id);
                ObjectMapper.Map(input, formBuilder);
            }
            

        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Edit)]
        protected virtual async Task Clone(CreateOrEditFormBuilderDto input)
        {
            using (CurrentUnitOfWork.DisableFilter("MayHaveOrganizationUnit"))
            {
                var formBuilder = await _formBuilderRepository.FirstOrDefaultAsync((int)input.Id);
                formBuilder.Id = 0;
                await _formBuilderRepository.InsertAsync(formBuilder);
            }
           


        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders_Delete)]
        public async Task Delete(EntityDto input)
        {
            using (CurrentUnitOfWork.DisableFilter("MayHaveOrganizationUnit"))
            {
                await _formBuilderRepository.DeleteAsync(input.Id);

            }
        }

        public async Task<FileDto> GetFormBuildersToExcel(GetAllFormBuildersForExcelInput input)
        {

            var filteredFormBuilders = _formBuilderRepository.GetAll()
                        .Include(e => e.OrganizationUnitFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.FormName.Contains(input.Filter) || e.FormDescription.Contains(input.Filter) || e.JsonData.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.FormName == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.FormDescription == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.JsonDataFilter), e => e.JsonData == input.JsonDataFilter)
                        .WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
                        .WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

            var query = (from o in filteredFormBuilders
                         join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetFormBuilderForViewDto()
                         {
                             FormBuilder = new FormBuilderDto
                             {
								 FormName = o.FormName,
								 FormDescription = o.FormDescription,
                                 JsonData = o.JsonData,
                                 IsApproved = o.IsApproved,
                                 Id = o.Id
                             },
                             OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString()
                         });

            var formBuilderListDtos = await query.ToListAsync();

            return _formBuildersExcelExporter.ExportToFile(formBuilderListDtos);
        }

        [AbpAuthorize(AppPermissions.Pages_FormBuilders)]
        public async Task<List<FormBuilderOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
        {
            return await _lookup_organizationUnitRepository.GetAll()
                .Select(organizationUnit => new FormBuilderOrganizationUnitLookupTableDto
                {
                    Id = organizationUnit.Id,
                    DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
                }).ToListAsync();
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