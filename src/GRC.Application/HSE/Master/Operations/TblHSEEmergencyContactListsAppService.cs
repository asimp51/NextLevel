using GRC.HSE.Master.Operations;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Operations.Exporting;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists)]
    public class TblHSEEmergencyContactListsAppService : GRCAppServiceBase, ITblHSEEmergencyContactListsAppService
    {
		 private readonly IRepository<TblHSEEmergencyContactList> _tblHSEEmergencyContactListRepository;
		 private readonly ITblHSEEmergencyContactListsExcelExporter _tblHSEEmergencyContactListsExcelExporter;
		 private readonly IRepository<TblHSEEmergencyType,int> _lookup_tblHSEEmergencyTypeRepository;
		 private readonly IRepository<TblHSEEmergencyContactCategory,int> _lookup_tblHSEEmergencyContactCategoryRepository;
		 

		  public TblHSEEmergencyContactListsAppService(IRepository<TblHSEEmergencyContactList> tblHSEEmergencyContactListRepository, ITblHSEEmergencyContactListsExcelExporter tblHSEEmergencyContactListsExcelExporter , IRepository<TblHSEEmergencyType, int> lookup_tblHSEEmergencyTypeRepository, IRepository<TblHSEEmergencyContactCategory, int> lookup_tblHSEEmergencyContactCategoryRepository) 
		  {
			_tblHSEEmergencyContactListRepository = tblHSEEmergencyContactListRepository;
			_tblHSEEmergencyContactListsExcelExporter = tblHSEEmergencyContactListsExcelExporter;
			_lookup_tblHSEEmergencyTypeRepository = lookup_tblHSEEmergencyTypeRepository;
		_lookup_tblHSEEmergencyContactCategoryRepository = lookup_tblHSEEmergencyContactCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyContactListForViewDto>> GetAll(GetAllTblHSEEmergencyContactListsInput input)
         {
			
			var filteredTblHSEEmergencyContactLists = _tblHSEEmergencyContactListRepository.GetAll()
						.Include( e => e.EmergencyTypeFk)
						.Include( e => e.EmergencyContactCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyContactListName.Contains(input.Filter) || e.ContactNumber.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyContactListNameFilter),  e => e.EmergencyContactListName == input.EmergencyContactListNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContactNumberFilter),  e => e.ContactNumber == input.ContactNumberFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEEmergencyTypeEmergencyTypeNameFilter), e => e.EmergencyTypeFk != null && e.EmergencyTypeFk.EmergencyTypeName == input.TblHSEEmergencyTypeEmergencyTypeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter), e => e.EmergencyContactCategoryFk != null && e.EmergencyContactCategoryFk.EmergencyContactCategoryName == input.TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter);

			var pagedAndFilteredTblHSEEmergencyContactLists = filteredTblHSEEmergencyContactLists
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyContactLists = from o in pagedAndFilteredTblHSEEmergencyContactLists
                         join o1 in _lookup_tblHSEEmergencyTypeRepository.GetAll() on o.EmergencyTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_tblHSEEmergencyContactCategoryRepository.GetAll() on o.EmergencyContactCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetTblHSEEmergencyContactListForViewDto() {
							TblHSEEmergencyContactList = new TblHSEEmergencyContactListDto
							{
                                EmergencyContactListName = o.EmergencyContactListName,
                                ContactNumber = o.ContactNumber,
                                Id = o.Id
							},
                         	TblHSEEmergencyTypeEmergencyTypeName = s1 == null || s1.EmergencyTypeName == null ? "" : s1.EmergencyTypeName.ToString(),
                         	TblHSEEmergencyContactCategoryEmergencyContactCategoryName = s2 == null || s2.EmergencyContactCategoryName == null ? "" : s2.EmergencyContactCategoryName.ToString()
						};

            var totalCount = await filteredTblHSEEmergencyContactLists.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyContactListForViewDto>(
                totalCount,
                await tblHSEEmergencyContactLists.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyContactListForViewDto> GetTblHSEEmergencyContactListForView(int id)
         {
            var tblHSEEmergencyContactList = await _tblHSEEmergencyContactListRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyContactListForViewDto { TblHSEEmergencyContactList = ObjectMapper.Map<TblHSEEmergencyContactListDto>(tblHSEEmergencyContactList) };

		    if (output.TblHSEEmergencyContactList.EmergencyTypeId != null)
            {
                var _lookupTblHSEEmergencyType = await _lookup_tblHSEEmergencyTypeRepository.FirstOrDefaultAsync((int)output.TblHSEEmergencyContactList.EmergencyTypeId);
                output.TblHSEEmergencyTypeEmergencyTypeName = _lookupTblHSEEmergencyType?.EmergencyTypeName?.ToString();
            }

		    if (output.TblHSEEmergencyContactList.EmergencyContactCategoryId != null)
            {
                var _lookupTblHSEEmergencyContactCategory = await _lookup_tblHSEEmergencyContactCategoryRepository.FirstOrDefaultAsync((int)output.TblHSEEmergencyContactList.EmergencyContactCategoryId);
                output.TblHSEEmergencyContactCategoryEmergencyContactCategoryName = _lookupTblHSEEmergencyContactCategory?.EmergencyContactCategoryName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists_Edit)]
		 public async Task<GetTblHSEEmergencyContactListForEditOutput> GetTblHSEEmergencyContactListForEdit(EntityDto input)
         {
            var tblHSEEmergencyContactList = await _tblHSEEmergencyContactListRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyContactListForEditOutput {TblHSEEmergencyContactList = ObjectMapper.Map<CreateOrEditTblHSEEmergencyContactListDto>(tblHSEEmergencyContactList)};

		    if (output.TblHSEEmergencyContactList.EmergencyTypeId != null)
            {
                var _lookupTblHSEEmergencyType = await _lookup_tblHSEEmergencyTypeRepository.FirstOrDefaultAsync((int)output.TblHSEEmergencyContactList.EmergencyTypeId);
                output.TblHSEEmergencyTypeEmergencyTypeName = _lookupTblHSEEmergencyType?.EmergencyTypeName?.ToString();
            }

		    if (output.TblHSEEmergencyContactList.EmergencyContactCategoryId != null)
            {
                var _lookupTblHSEEmergencyContactCategory = await _lookup_tblHSEEmergencyContactCategoryRepository.FirstOrDefaultAsync((int)output.TblHSEEmergencyContactList.EmergencyContactCategoryId);
                output.TblHSEEmergencyContactCategoryEmergencyContactCategoryName = _lookupTblHSEEmergencyContactCategory?.EmergencyContactCategoryName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyContactListDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyContactListDto input)
         {
            var tblHSEEmergencyContactList = ObjectMapper.Map<TblHSEEmergencyContactList>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyContactList.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyContactListRepository.InsertAsync(tblHSEEmergencyContactList);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyContactListDto input)
         {
            var tblHSEEmergencyContactList = await _tblHSEEmergencyContactListRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyContactList);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyContactListRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyContactListsToExcel(GetAllTblHSEEmergencyContactListsForExcelInput input)
         {
			
			var filteredTblHSEEmergencyContactLists = _tblHSEEmergencyContactListRepository.GetAll()
						.Include( e => e.EmergencyTypeFk)
						.Include( e => e.EmergencyContactCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyContactListName.Contains(input.Filter) || e.ContactNumber.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyContactListNameFilter),  e => e.EmergencyContactListName == input.EmergencyContactListNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContactNumberFilter),  e => e.ContactNumber == input.ContactNumberFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEEmergencyTypeEmergencyTypeNameFilter), e => e.EmergencyTypeFk != null && e.EmergencyTypeFk.EmergencyTypeName == input.TblHSEEmergencyTypeEmergencyTypeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter), e => e.EmergencyContactCategoryFk != null && e.EmergencyContactCategoryFk.EmergencyContactCategoryName == input.TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter);

			var query = (from o in filteredTblHSEEmergencyContactLists
                         join o1 in _lookup_tblHSEEmergencyTypeRepository.GetAll() on o.EmergencyTypeId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_tblHSEEmergencyContactCategoryRepository.GetAll() on o.EmergencyContactCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetTblHSEEmergencyContactListForViewDto() { 
							TblHSEEmergencyContactList = new TblHSEEmergencyContactListDto
							{
                                EmergencyContactListName = o.EmergencyContactListName,
                                ContactNumber = o.ContactNumber,
                                Id = o.Id
							},
                         	TblHSEEmergencyTypeEmergencyTypeName = s1 == null || s1.EmergencyTypeName == null ? "" : s1.EmergencyTypeName.ToString(),
                         	TblHSEEmergencyContactCategoryEmergencyContactCategoryName = s2 == null || s2.EmergencyContactCategoryName == null ? "" : s2.EmergencyContactCategoryName.ToString()
						 });


            var tblHSEEmergencyContactListListDtos = await query.ToListAsync();

            return _tblHSEEmergencyContactListsExcelExporter.ExportToFile(tblHSEEmergencyContactListListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists)]
			public async Task<List<TblHSEEmergencyContactListTblHSEEmergencyTypeLookupTableDto>> GetAllTblHSEEmergencyTypeForTableDropdown()
			{
				return await _lookup_tblHSEEmergencyTypeRepository.GetAll()
					.Select(tblHSEEmergencyType => new TblHSEEmergencyContactListTblHSEEmergencyTypeLookupTableDto
					{
						Id = tblHSEEmergencyType.Id,
						DisplayName = tblHSEEmergencyType == null || tblHSEEmergencyType.EmergencyTypeName == null ? "" : tblHSEEmergencyType.EmergencyTypeName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactLists)]
			public async Task<List<TblHSEEmergencyContactListTblHSEEmergencyContactCategoryLookupTableDto>> GetAllTblHSEEmergencyContactCategoryForTableDropdown()
			{
				return await _lookup_tblHSEEmergencyContactCategoryRepository.GetAll()
					.Select(tblHSEEmergencyContactCategory => new TblHSEEmergencyContactListTblHSEEmergencyContactCategoryLookupTableDto
					{
						Id = tblHSEEmergencyContactCategory.Id,
						DisplayName = tblHSEEmergencyContactCategory == null || tblHSEEmergencyContactCategory.EmergencyContactCategoryName == null ? "" : tblHSEEmergencyContactCategory.EmergencyContactCategoryName.ToString()
					}).ToListAsync();
			}
							
    }
}