//using GRC.ISMS.Master;
//					using System.Collections.Generic;
//using GRC.Authorization.Users;
//					using System.Collections.Generic;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.ISMS.App.Asset.Exporting;
//using GRC.ISMS.App.Asset.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.ISMS.App.Asset
//{
//	[AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters)]
//    public class TblITAssetRegistersAppService : GRCAppServiceBase, ITblITAssetRegistersAppService
//    {
//		 private readonly IRepository<TblITAssetRegister> _tblITAssetRegisterRepository;
//		 private readonly ITblITAssetRegistersExcelExporter _tblITAssetRegistersExcelExporter;
//		 private readonly IRepository<TblITAssetCategory,int> _lookup_tblITAssetCategoryRepository;
//		 private readonly IRepository<TblITAssetSubCategory,int> _lookup_tblITAssetSubCategoryRepository;
//		 private readonly IRepository<User,long> _lookup_userRepository;
		 

//		  public TblITAssetRegistersAppService(IRepository<TblITAssetRegister> tblITAssetRegisterRepository, ITblITAssetRegistersExcelExporter tblITAssetRegistersExcelExporter , IRepository<TblITAssetCategory, int> lookup_tblITAssetCategoryRepository, IRepository<TblITAssetSubCategory, int> lookup_tblITAssetSubCategoryRepository, IRepository<User, long> lookup_userRepository) 
//		  {
//			_tblITAssetRegisterRepository = tblITAssetRegisterRepository;
//			_tblITAssetRegistersExcelExporter = tblITAssetRegistersExcelExporter;
//			_lookup_tblITAssetCategoryRepository = lookup_tblITAssetCategoryRepository;
//		_lookup_tblITAssetSubCategoryRepository = lookup_tblITAssetSubCategoryRepository;
//		_lookup_userRepository = lookup_userRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetTblITAssetRegisterForViewDto>> GetAll(GetAllTblITAssetRegistersInput input)
//         {
			
//			var filteredTblITAssetRegisters = _tblITAssetRegisterRepository.GetAll()
//						.Include( e => e.AssetCategoryFk)
//						.Include( e => e.AssetSubCategoryFk)
//						.Include( e => e.AssetOwnerFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetNameFilter),  e => e.AssetName == input.AssetNameFilter)
//						.WhereIf(input.MinAssetClassificationFilter != null, e => e.AssetClassification >= input.MinAssetClassificationFilter)
//						.WhereIf(input.MaxAssetClassificationFilter != null, e => e.AssetClassification <= input.MaxAssetClassificationFilter)
//						.WhereIf(input.MinConfidentialityFilter != null, e => e.Confidentiality >= input.MinConfidentialityFilter)
//						.WhereIf(input.MaxConfidentialityFilter != null, e => e.Confidentiality <= input.MaxConfidentialityFilter)
//						.WhereIf(input.MinIntegrityFilter != null, e => e.Integrity >= input.MinIntegrityFilter)
//						.WhereIf(input.MaxIntegrityFilter != null, e => e.Integrity <= input.MaxIntegrityFilter)
//						.WhereIf(input.MinAvailabilityFilter != null, e => e.Availability >= input.MinAvailabilityFilter)
//						.WhereIf(input.MaxAvailabilityFilter != null, e => e.Availability <= input.MaxAvailabilityFilter)
//						.WhereIf(input.MinAssetValueFilter != null, e => e.AssetValue >= input.MinAssetValueFilter)
//						.WhereIf(input.MaxAssetValueFilter != null, e => e.AssetValue <= input.MaxAssetValueFilter)
//						.WhereIf(input.MinModerateValueFilter != null, e => e.ModerateValue >= input.MinModerateValueFilter)
//						.WhereIf(input.MaxModerateValueFilter != null, e => e.ModerateValue <= input.MaxModerateValueFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TblITAssetCategoryAssetCategoryFilter), e => e.AssetCategoryFk != null && e.AssetCategoryFk.AssetCategory == input.TblITAssetCategoryAssetCategoryFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TblITAssetSubCategoryAssetSubCategoryNameFilter), e => e.AssetSubCategoryFk != null && e.AssetSubCategoryFk.AssetSubCategoryName == input.TblITAssetSubCategoryAssetSubCategoryNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssetOwnerFk != null && e.AssetOwnerFk.Name == input.UserNameFilter);

//			var pagedAndFilteredTblITAssetRegisters = filteredTblITAssetRegisters
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblITAssetRegisters = from o in pagedAndFilteredTblITAssetRegisters
//                         join o1 in _lookup_tblITAssetCategoryRepository.GetAll() on o.AssetCategoryId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_tblITAssetSubCategoryRepository.GetAll() on o.AssetSubCategoryId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         join o3 in _lookup_userRepository.GetAll() on o.AssetOwnerId equals o3.Id into j3
//                         from s3 in j3.DefaultIfEmpty()
                         
//                         select new GetTblITAssetRegisterForViewDto() {
//							TblITAssetRegister = new TblITAssetRegisterDto
//							{
//                                AssetName = o.AssetName,
//                                AssetClassification = o.AssetClassification,
//                                Confidentiality = o.Confidentiality,
//                                Integrity = o.Integrity,
//                                Availability = o.Availability,
//                                AssetValue = o.AssetValue,
//                                ModerateValue = o.ModerateValue,
//                                Id = o.Id
//							},
//                         	TblITAssetCategoryAssetCategory = s1 == null || s1.AssetCategory == null ? "" : s1.AssetCategory.ToString(),
//                         	TblITAssetSubCategoryAssetSubCategoryName = s2 == null || s2.AssetSubCategoryName == null ? "" : s2.AssetSubCategoryName.ToString(),
//                         	UserName = s3 == null || s3.Name == null ? "" : s3.Name.ToString()
//						};

//            var totalCount = await filteredTblITAssetRegisters.CountAsync();

//            return new PagedResultDto<GetTblITAssetRegisterForViewDto>(
//                totalCount,
//                await tblITAssetRegisters.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblITAssetRegisterForViewDto> GetTblITAssetRegisterForView(int id)
//         {
//            var tblITAssetRegister = await _tblITAssetRegisterRepository.GetAsync(id);

//            var output = new GetTblITAssetRegisterForViewDto { TblITAssetRegister = ObjectMapper.Map<TblITAssetRegisterDto>(tblITAssetRegister) };

//		    if (output.TblITAssetRegister.AssetCategoryId != null)
//            {
//                var _lookupTblITAssetCategory = await _lookup_tblITAssetCategoryRepository.FirstOrDefaultAsync((int)output.TblITAssetRegister.AssetCategoryId);
//                output.TblITAssetCategoryAssetCategory = _lookupTblITAssetCategory?.AssetCategory?.ToString();
//            }

//		    if (output.TblITAssetRegister.AssetSubCategoryId != null)
//            {
//                var _lookupTblITAssetSubCategory = await _lookup_tblITAssetSubCategoryRepository.FirstOrDefaultAsync((int)output.TblITAssetRegister.AssetSubCategoryId);
//                output.TblITAssetSubCategoryAssetSubCategoryName = _lookupTblITAssetSubCategory?.AssetSubCategoryName?.ToString();
//            }

//		    if (output.TblITAssetRegister.AssetOwnerId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TblITAssetRegister.AssetOwnerId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters_Edit)]
//		 public async Task<GetTblITAssetRegisterForEditOutput> GetTblITAssetRegisterForEdit(EntityDto input)
//         {
//            var tblITAssetRegister = await _tblITAssetRegisterRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblITAssetRegisterForEditOutput {TblITAssetRegister = ObjectMapper.Map<CreateOrEditTblITAssetRegisterDto>(tblITAssetRegister)};

//		    if (output.TblITAssetRegister.AssetCategoryId != null)
//            {
//                var _lookupTblITAssetCategory = await _lookup_tblITAssetCategoryRepository.FirstOrDefaultAsync((int)output.TblITAssetRegister.AssetCategoryId);
//                output.TblITAssetCategoryAssetCategory = _lookupTblITAssetCategory?.AssetCategory?.ToString();
//            }

//		    if (output.TblITAssetRegister.AssetSubCategoryId != null)
//            {
//                var _lookupTblITAssetSubCategory = await _lookup_tblITAssetSubCategoryRepository.FirstOrDefaultAsync((int)output.TblITAssetRegister.AssetSubCategoryId);
//                output.TblITAssetSubCategoryAssetSubCategoryName = _lookupTblITAssetSubCategory?.AssetSubCategoryName?.ToString();
//            }

//		    if (output.TblITAssetRegister.AssetOwnerId != null)
//            {
//                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TblITAssetRegister.AssetOwnerId);
//                output.UserName = _lookupUser?.Name?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblITAssetRegisterDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters_Create)]
//		 protected virtual async Task Create(CreateOrEditTblITAssetRegisterDto input)
//         {
//            var tblITAssetRegister = ObjectMapper.Map<TblITAssetRegister>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblITAssetRegister.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblITAssetRegisterRepository.InsertAsync(tblITAssetRegister);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblITAssetRegisterDto input)
//         {
//            var tblITAssetRegister = await _tblITAssetRegisterRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblITAssetRegister);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblITAssetRegisterRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblITAssetRegistersToExcel(GetAllTblITAssetRegistersForExcelInput input)
//         {
			
//			var filteredTblITAssetRegisters = _tblITAssetRegisterRepository.GetAll()
//						.Include( e => e.AssetCategoryFk)
//						.Include( e => e.AssetSubCategoryFk)
//						.Include( e => e.AssetOwnerFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetNameFilter),  e => e.AssetName == input.AssetNameFilter)
//						.WhereIf(input.MinAssetClassificationFilter != null, e => e.AssetClassification >= input.MinAssetClassificationFilter)
//						.WhereIf(input.MaxAssetClassificationFilter != null, e => e.AssetClassification <= input.MaxAssetClassificationFilter)
//						.WhereIf(input.MinConfidentialityFilter != null, e => e.Confidentiality >= input.MinConfidentialityFilter)
//						.WhereIf(input.MaxConfidentialityFilter != null, e => e.Confidentiality <= input.MaxConfidentialityFilter)
//						.WhereIf(input.MinIntegrityFilter != null, e => e.Integrity >= input.MinIntegrityFilter)
//						.WhereIf(input.MaxIntegrityFilter != null, e => e.Integrity <= input.MaxIntegrityFilter)
//						.WhereIf(input.MinAvailabilityFilter != null, e => e.Availability >= input.MinAvailabilityFilter)
//						.WhereIf(input.MaxAvailabilityFilter != null, e => e.Availability <= input.MaxAvailabilityFilter)
//						.WhereIf(input.MinAssetValueFilter != null, e => e.AssetValue >= input.MinAssetValueFilter)
//						.WhereIf(input.MaxAssetValueFilter != null, e => e.AssetValue <= input.MaxAssetValueFilter)
//						.WhereIf(input.MinModerateValueFilter != null, e => e.ModerateValue >= input.MinModerateValueFilter)
//						.WhereIf(input.MaxModerateValueFilter != null, e => e.ModerateValue <= input.MaxModerateValueFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TblITAssetCategoryAssetCategoryFilter), e => e.AssetCategoryFk != null && e.AssetCategoryFk.AssetCategory == input.TblITAssetCategoryAssetCategoryFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TblITAssetSubCategoryAssetSubCategoryNameFilter), e => e.AssetSubCategoryFk != null && e.AssetSubCategoryFk.AssetSubCategoryName == input.TblITAssetSubCategoryAssetSubCategoryNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssetOwnerFk != null && e.AssetOwnerFk.Name == input.UserNameFilter);

//			var query = (from o in filteredTblITAssetRegisters
//                         join o1 in _lookup_tblITAssetCategoryRepository.GetAll() on o.AssetCategoryId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         join o2 in _lookup_tblITAssetSubCategoryRepository.GetAll() on o.AssetSubCategoryId equals o2.Id into j2
//                         from s2 in j2.DefaultIfEmpty()
                         
//                         join o3 in _lookup_userRepository.GetAll() on o.AssetOwnerId equals o3.Id into j3
//                         from s3 in j3.DefaultIfEmpty()
                         
//                         select new GetTblITAssetRegisterForViewDto() { 
//							TblITAssetRegister = new TblITAssetRegisterDto
//							{
//                                AssetName = o.AssetName,
//                                AssetClassification = o.AssetClassification,
//                                Confidentiality = o.Confidentiality,
//                                Integrity = o.Integrity,
//                                Availability = o.Availability,
//                                AssetValue = o.AssetValue,
//                                ModerateValue = o.ModerateValue,
//                                Id = o.Id
//							},
//                         	TblITAssetCategoryAssetCategory = s1 == null || s1.AssetCategory == null ? "" : s1.AssetCategory.ToString(),
//                         	TblITAssetSubCategoryAssetSubCategoryName = s2 == null || s2.AssetSubCategoryName == null ? "" : s2.AssetSubCategoryName.ToString(),
//                         	UserName = s3 == null || s3.Name == null ? "" : s3.Name.ToString()
//						 });


//            var tblITAssetRegisterListDtos = await query.ToListAsync();

//            return _tblITAssetRegistersExcelExporter.ExportToFile(tblITAssetRegisterListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters)]
//			public async Task<List<TblITAssetRegisterTblITAssetCategoryLookupTableDto>> GetAllTblITAssetCategoryForTableDropdown()
//			{
//				return await _lookup_tblITAssetCategoryRepository.GetAll()
//					.Select(tblITAssetCategory => new TblITAssetRegisterTblITAssetCategoryLookupTableDto
//					{
//						Id = tblITAssetCategory.Id,
//						DisplayName = tblITAssetCategory == null || tblITAssetCategory.AssetCategory == null ? "" : tblITAssetCategory.AssetCategory.ToString()
//					}).ToListAsync();
//			}
							
//			[AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters)]
//			public async Task<List<TblITAssetRegisterTblITAssetSubCategoryLookupTableDto>> GetAllTblITAssetSubCategoryForTableDropdown()
//			{
//				return await _lookup_tblITAssetSubCategoryRepository.GetAll()
//					.Select(tblITAssetSubCategory => new TblITAssetRegisterTblITAssetSubCategoryLookupTableDto
//					{
//						Id = tblITAssetSubCategory.Id,
//						DisplayName = tblITAssetSubCategory == null || tblITAssetSubCategory.AssetSubCategoryName == null ? "" : tblITAssetSubCategory.AssetSubCategoryName.ToString()
//					}).ToListAsync();
//			}
							
//			[AbpAuthorize(AppPermissions.Pages_TblITAssetRegisters)]
//			public async Task<List<TblITAssetRegisterUserLookupTableDto>> GetAllUserForTableDropdown()
//			{
//				return await _lookup_userRepository.GetAll()
//					.Select(user => new TblITAssetRegisterUserLookupTableDto
//					{
//						Id = user.Id,
//						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}