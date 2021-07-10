//using GRC.HSE.Master.Planning;
//					using System.Collections.Generic;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.HSE.Master.Planning.Exporting;
//using GRC.HSE.Master.Planning.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.HSE.Master.Planning
//{
//	[AbpAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories)]
//    public class TblHSEHazardSubCategoriesAppService : GRCAppServiceBase, ITblHSEHazardSubCategoriesAppService
//    {
//		 private readonly IRepository<TblHSEHazardSubCategory> _tblHSEHazardSubCategoryRepository;
//		 private readonly ITblHSEHazardSubCategoriesExcelExporter _tblHSEHazardSubCategoriesExcelExporter;
//		 private readonly IRepository<TblHSEHazardCategory,int> _lookup_tblHSEHazardCategoryRepository;
		 

//		  public TblHSEHazardSubCategoriesAppService(IRepository<TblHSEHazardSubCategory> tblHSEHazardSubCategoryRepository, ITblHSEHazardSubCategoriesExcelExporter tblHSEHazardSubCategoriesExcelExporter , IRepository<TblHSEHazardCategory, int> lookup_tblHSEHazardCategoryRepository) 
//		  {
//			_tblHSEHazardSubCategoryRepository = tblHSEHazardSubCategoryRepository;
//			_tblHSEHazardSubCategoriesExcelExporter = tblHSEHazardSubCategoriesExcelExporter;
//			_lookup_tblHSEHazardCategoryRepository = lookup_tblHSEHazardCategoryRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetTblHSEHazardSubCategoryForViewDto>> GetAll(GetAllTblHSEHazardSubCategoriesInput input)
//         {
			
//			var filteredTblHSEHazardSubCategories = _tblHSEHazardSubCategoryRepository.GetAll()
//						.Include( e => e.HazardCategoryFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardSubCategoryName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardSubCategoryNameFilter),  e => e.HazardSubCategoryName == input.HazardSubCategoryNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEHazardCategoryHazardCategoryNameFilter), e => e.HazardCategoryFk != null && e.HazardCategoryFk.HazardCategoryName == input.TblHSEHazardCategoryHazardCategoryNameFilter);

//			var pagedAndFilteredTblHSEHazardSubCategories = filteredTblHSEHazardSubCategories
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEHazardSubCategories = from o in pagedAndFilteredTblHSEHazardSubCategories
//                         join o1 in _lookup_tblHSEHazardCategoryRepository.GetAll() on o.HazardCategoryId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetTblHSEHazardSubCategoryForViewDto() {
//							TblHSEHazardSubCategory = new TblHSEHazardSubCategoryDto
//							{
//                                HazardSubCategoryName = o.HazardSubCategoryName,
//                                Id = o.Id
//							},
//                         	TblHSEHazardCategoryHazardCategoryName = s1 == null || s1.HazardCategoryName == null ? "" : s1.HazardCategoryName.ToString()
//						};

//            var totalCount = await filteredTblHSEHazardSubCategories.CountAsync();

//            return new PagedResultDto<GetTblHSEHazardSubCategoryForViewDto>(
//                totalCount,
//                await tblHSEHazardSubCategories.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEHazardSubCategoryForViewDto> GetTblHSEHazardSubCategoryForView(int id)
//         {
//            var tblHSEHazardSubCategory = await _tblHSEHazardSubCategoryRepository.GetAsync(id);

//            var output = new GetTblHSEHazardSubCategoryForViewDto { TblHSEHazardSubCategory = ObjectMapper.Map<TblHSEHazardSubCategoryDto>(tblHSEHazardSubCategory) };

//		    if (output.TblHSEHazardSubCategory.HazardCategoryId != null)
//            {
//                var _lookupTblHSEHazardCategory = await _lookup_tblHSEHazardCategoryRepository.FirstOrDefaultAsync((int)output.TblHSEHazardSubCategory.HazardCategoryId);
//                output.TblHSEHazardCategoryHazardCategoryName = _lookupTblHSEHazardCategory?.HazardCategoryName?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories_Edit)]
//		 public async Task<GetTblHSEHazardSubCategoryForEditOutput> GetTblHSEHazardSubCategoryForEdit(EntityDto input)
//         {
//            var tblHSEHazardSubCategory = await _tblHSEHazardSubCategoryRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEHazardSubCategoryForEditOutput {TblHSEHazardSubCategory = ObjectMapper.Map<CreateOrEditTblHSEHazardSubCategoryDto>(tblHSEHazardSubCategory)};

//		    if (output.TblHSEHazardSubCategory.HazardCategoryId != null)
//            {
//                var _lookupTblHSEHazardCategory = await _lookup_tblHSEHazardCategoryRepository.FirstOrDefaultAsync((int)output.TblHSEHazardSubCategory.HazardCategoryId);
//                output.TblHSEHazardCategoryHazardCategoryName = _lookupTblHSEHazardCategory?.HazardCategoryName?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEHazardSubCategoryDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEHazardSubCategoryDto input)
//         {
//            var tblHSEHazardSubCategory = ObjectMapper.Map<TblHSEHazardSubCategory>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEHazardSubCategory.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEHazardSubCategoryRepository.InsertAsync(tblHSEHazardSubCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEHazardSubCategoryDto input)
//         {
//            var tblHSEHazardSubCategory = await _tblHSEHazardSubCategoryRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEHazardSubCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEHazardSubCategoryRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEHazardSubCategoriesToExcel(GetAllTblHSEHazardSubCategoriesForExcelInput input)
//         {
			
//			var filteredTblHSEHazardSubCategories = _tblHSEHazardSubCategoryRepository.GetAll()
//						.Include( e => e.HazardCategoryFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardSubCategoryName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardSubCategoryNameFilter),  e => e.HazardSubCategoryName == input.HazardSubCategoryNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.TblHSEHazardCategoryHazardCategoryNameFilter), e => e.HazardCategoryFk != null && e.HazardCategoryFk.HazardCategoryName == input.TblHSEHazardCategoryHazardCategoryNameFilter);

//			var query = (from o in filteredTblHSEHazardSubCategories
//                         join o1 in _lookup_tblHSEHazardCategoryRepository.GetAll() on o.HazardCategoryId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetTblHSEHazardSubCategoryForViewDto() { 
//							TblHSEHazardSubCategory = new TblHSEHazardSubCategoryDto
//							{
//                                HazardSubCategoryName = o.HazardSubCategoryName,
//                                Id = o.Id
//							},
//                         	TblHSEHazardCategoryHazardCategoryName = s1 == null || s1.HazardCategoryName == null ? "" : s1.HazardCategoryName.ToString()
//						 });


//            var tblHSEHazardSubCategoryListDtos = await query.ToListAsync();

//            return _tblHSEHazardSubCategoriesExcelExporter.ExportToFile(tblHSEHazardSubCategoryListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_TblHSEHazardSubCategories)]
//			public async Task<List<TblHSEHazardSubCategoryTblHSEHazardCategoryLookupTableDto>> GetAllTblHSEHazardCategoryForTableDropdown()
//			{
//				return await _lookup_tblHSEHazardCategoryRepository.GetAll()
//					.Select(tblHSEHazardCategory => new TblHSEHazardSubCategoryTblHSEHazardCategoryLookupTableDto
//					{
//						Id = tblHSEHazardCategory.Id,
//						DisplayName = tblHSEHazardCategory == null || tblHSEHazardCategory.HazardCategoryName == null ? "" : tblHSEHazardCategory.HazardCategoryName.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}