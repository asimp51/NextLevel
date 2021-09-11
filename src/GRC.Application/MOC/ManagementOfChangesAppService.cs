using Abp.Organizations;
using GRC.Authorization.Users;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MOC.Exporting;
using GRC.MOC.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.MOC
{
	[AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
    public class ManagementOfChangesAppService : GRCAppServiceBase, IManagementOfChangesAppService
    {
		 private readonly IRepository<ManagementOfChange> _managementOfChangeRepository;
		 private readonly IManagementOfChangesExcelExporter _managementOfChangesExcelExporter;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 

		  public ManagementOfChangesAppService(IRepository<ManagementOfChange> managementOfChangeRepository, IManagementOfChangesExcelExporter managementOfChangesExcelExporter , IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<User, long> lookup_userRepository) 
		  {
			_managementOfChangeRepository = managementOfChangeRepository;
			_managementOfChangesExcelExporter = managementOfChangesExcelExporter;
			_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_userRepository = lookup_userRepository;
		
		  }

		 public async Task<PagedResultDto<GetManagementOfChangeForViewDto>> GetAll(GetAllManagementOfChangesInput input)
         {
			
			var filteredManagementOfChanges = _managementOfChangeRepository.GetAll()
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.AssignedToFk)
						.Include( e => e.ImplementedByFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.OtherChange.Contains(input.Filter) || e.OtherSource.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter))
						.WhereIf(input.MinChangeTypeFilter != null, e => e.ChangeType >= input.MinChangeTypeFilter)
						.WhereIf(input.MaxChangeTypeFilter != null, e => e.ChangeType <= input.MaxChangeTypeFilter)
						.WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
						.WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OtherChangeFilter),  e => e.OtherChange == input.OtherChangeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OtherSourceFilter),  e => e.OtherSource == input.OtherSourceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
						.WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter),  e => e.ModuleName == input.ModuleNameFilter)
						.WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
						.WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
						.WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
						.WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter),  e => e.Signature == input.SignatureFilter)
						.WhereIf(input.MinIsImplementedFilter != null, e => e.IsImplemented >= input.MinIsImplementedFilter)
						.WhereIf(input.MaxIsImplementedFilter != null, e => e.IsImplemented <= input.MaxIsImplementedFilter)
						.WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
						.WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter),  e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter);

			var pagedAndFilteredManagementOfChanges = filteredManagementOfChanges
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var managementOfChanges = from o in pagedAndFilteredManagementOfChanges
                         join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.AssignedToId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_userRepository.GetAll() on o.ImplementedById equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetManagementOfChangeForViewDto() {
							ManagementOfChange = new ManagementOfChangeDto
							{
                                ChangeType = o.ChangeType,
                                ChangeSource = o.ChangeSource,
                                OtherChange = o.OtherChange,
                                OtherSource = o.OtherSource,
                                Description = o.Description,
                                IsRisk = o.IsRisk,
                                ModuleId = o.ModuleId,
                                ModuleName = o.ModuleName,
                                RecordId = o.RecordId,
                                IsApproved = o.IsApproved,
                                Signature = o.Signature,
                                IsImplemented = o.IsImplemented,
                                ImplementationDate = o.ImplementationDate,
                                ImplementeeSignature = o.ImplementeeSignature,
                                Id = o.Id
							},
                         	OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                         	UserName2 = s3 == null || s3.Name == null ? "" : s3.Name.ToString()
						};

            var totalCount = await filteredManagementOfChanges.CountAsync();

            return new PagedResultDto<GetManagementOfChangeForViewDto>(
                totalCount,
                await managementOfChanges.ToListAsync()
            );
         }
		 
		 public async Task<GetManagementOfChangeForViewDto> GetManagementOfChangeForView(int id)
         {
            var managementOfChange = await _managementOfChangeRepository.GetAsync(id);

            var output = new GetManagementOfChangeForViewDto { ManagementOfChange = ObjectMapper.Map<ManagementOfChangeDto>(managementOfChange) };

		    if (output.ManagementOfChange.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.ManagementOfChange.AssignedToId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.AssignedToId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ManagementOfChange.ImplementedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.ImplementedById);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Edit)]
		 public async Task<GetManagementOfChangeForEditOutput> GetManagementOfChangeForEdit(EntityDto input)
         {
            var managementOfChange = await _managementOfChangeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetManagementOfChangeForEditOutput {ManagementOfChange = ObjectMapper.Map<CreateOrEditManagementOfChangeDto>(managementOfChange)};

		    if (output.ManagementOfChange.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.ManagementOfChange.AssignedToId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.AssignedToId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.ManagementOfChange.ImplementedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ManagementOfChange.ImplementedById);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditManagementOfChangeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Create)]
		 protected virtual async Task Create(CreateOrEditManagementOfChangeDto input)
         {
            var managementOfChange = ObjectMapper.Map<ManagementOfChange>(input);

			
			if (AbpSession.TenantId != null)
			{
				managementOfChange.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _managementOfChangeRepository.InsertAsync(managementOfChange);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Edit)]
		 protected virtual async Task Update(CreateOrEditManagementOfChangeDto input)
         {
            var managementOfChange = await _managementOfChangeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, managementOfChange);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementOfChanges_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _managementOfChangeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetManagementOfChangesToExcel(GetAllManagementOfChangesForExcelInput input)
         {
			
			var filteredManagementOfChanges = _managementOfChangeRepository.GetAll()
						.Include( e => e.OrganizationUnitFk)
						.Include( e => e.AssignedToFk)
						.Include( e => e.ImplementedByFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.OtherChange.Contains(input.Filter) || e.OtherSource.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.Signature.Contains(input.Filter) || e.ImplementeeSignature.Contains(input.Filter))
						.WhereIf(input.MinChangeTypeFilter != null, e => e.ChangeType >= input.MinChangeTypeFilter)
						.WhereIf(input.MaxChangeTypeFilter != null, e => e.ChangeType <= input.MaxChangeTypeFilter)
						.WhereIf(input.MinChangeSourceFilter != null, e => e.ChangeSource >= input.MinChangeSourceFilter)
						.WhereIf(input.MaxChangeSourceFilter != null, e => e.ChangeSource <= input.MaxChangeSourceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OtherChangeFilter),  e => e.OtherChange == input.OtherChangeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OtherSourceFilter),  e => e.OtherSource == input.OtherSourceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinIsRiskFilter != null, e => e.IsRisk >= input.MinIsRiskFilter)
						.WhereIf(input.MaxIsRiskFilter != null, e => e.IsRisk <= input.MaxIsRiskFilter)
						.WhereIf(input.MinModuleIdFilter != null, e => e.ModuleId >= input.MinModuleIdFilter)
						.WhereIf(input.MaxModuleIdFilter != null, e => e.ModuleId <= input.MaxModuleIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ModuleNameFilter),  e => e.ModuleName == input.ModuleNameFilter)
						.WhereIf(input.MinRecordIdFilter != null, e => e.RecordId >= input.MinRecordIdFilter)
						.WhereIf(input.MaxRecordIdFilter != null, e => e.RecordId <= input.MaxRecordIdFilter)
						.WhereIf(input.MinIsApprovedFilter != null, e => e.IsApproved >= input.MinIsApprovedFilter)
						.WhereIf(input.MaxIsApprovedFilter != null, e => e.IsApproved <= input.MaxIsApprovedFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SignatureFilter),  e => e.Signature == input.SignatureFilter)
						.WhereIf(input.MinIsImplementedFilter != null, e => e.IsImplemented >= input.MinIsImplementedFilter)
						.WhereIf(input.MaxIsImplementedFilter != null, e => e.IsImplemented <= input.MaxIsImplementedFilter)
						.WhereIf(input.MinImplementationDateFilter != null, e => e.ImplementationDate >= input.MinImplementationDateFilter)
						.WhereIf(input.MaxImplementationDateFilter != null, e => e.ImplementationDate <= input.MaxImplementationDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ImplementeeSignatureFilter),  e => e.ImplementeeSignature == input.ImplementeeSignatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssignedToFk != null && e.AssignedToFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ImplementedByFk != null && e.ImplementedByFk.Name == input.UserName2Filter);

			var query = (from o in filteredManagementOfChanges
                         join o1 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_userRepository.GetAll() on o.AssignedToId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_userRepository.GetAll() on o.ImplementedById equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetManagementOfChangeForViewDto() { 
							ManagementOfChange = new ManagementOfChangeDto
							{
                                ChangeType = o.ChangeType,
                                ChangeSource = o.ChangeSource,
                                OtherChange = o.OtherChange,
                                OtherSource = o.OtherSource,
                                Description = o.Description,
                                IsRisk = o.IsRisk,
                                ModuleId = o.ModuleId,
                                ModuleName = o.ModuleName,
                                RecordId = o.RecordId,
                                IsApproved = o.IsApproved,
                                Signature = o.Signature,
                                IsImplemented = o.IsImplemented,
                                ImplementationDate = o.ImplementationDate,
                                ImplementeeSignature = o.ImplementeeSignature,
                                Id = o.Id
							},
                         	OrganizationUnitDisplayName = s1 == null || s1.DisplayName == null ? "" : s1.DisplayName.ToString(),
                         	UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString(),
                         	UserName2 = s3 == null || s3.Name == null ? "" : s3.Name.ToString()
						 });


            var managementOfChangeListDtos = await query.ToListAsync();

            return _managementOfChangesExcelExporter.ExportToFile(managementOfChangeListDtos);
         }



		[AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
         public async Task<PagedResultDto<ManagementOfChangeOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForLookupTable(GetAllForLookupTableInput input)
         {
             var query = _lookup_organizationUnitRepository.GetAll().WhereIf(
                    !string.IsNullOrWhiteSpace(input.Filter),
                   e=> e.DisplayName != null && e.DisplayName.Contains(input.Filter)
                );

            var totalCount = await query.CountAsync();

            var organizationUnitList = await query
                .PageBy(input)
                .ToListAsync();

			var lookupTableDtoList = new List<ManagementOfChangeOrganizationUnitLookupTableDto>();
			foreach(var organizationUnit in organizationUnitList){
				lookupTableDtoList.Add(new ManagementOfChangeOrganizationUnitLookupTableDto
				{
					Id = organizationUnit.Id,
					DisplayName = organizationUnit.DisplayName?.ToString()
				});
			}

            return new PagedResultDto<ManagementOfChangeOrganizationUnitLookupTableDto>(
                totalCount,
                lookupTableDtoList
            );
         }
			[AbpAuthorize(AppPermissions.Pages_ManagementOfChanges)]
			public async Task<List<ManagementOfChangeUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new ManagementOfChangeUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
    }
}