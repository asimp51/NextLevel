

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.ISMS.Master.Exporting;
//using GRC.ISMS.Master.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.ISMS.Master
//{
//	[AbpAuthorize(AppPermissions.Pages_TblITAssetCategories)]
//    public class TblITAssetCategoriesAppService : GRCAppServiceBase, ITblITAssetCategoriesAppService
//    {
//		 private readonly IRepository<TblITAssetCategory> _tblITAssetCategoryRepository;
//		 private readonly ITblITAssetCategoriesExcelExporter _tblITAssetCategoriesExcelExporter;
		 

//		  public TblITAssetCategoriesAppService(IRepository<TblITAssetCategory> tblITAssetCategoryRepository, ITblITAssetCategoriesExcelExporter tblITAssetCategoriesExcelExporter ) 
//		  {
//			_tblITAssetCategoryRepository = tblITAssetCategoryRepository;
//			_tblITAssetCategoriesExcelExporter = tblITAssetCategoriesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblITAssetCategoryForViewDto>> GetAll(GetAllTblITAssetCategoriesInput input)
//         {
			
//			var filteredTblITAssetCategories = _tblITAssetCategoryRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetCategory.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetCategoryFilter),  e => e.AssetCategory == input.AssetCategoryFilter);

//			var pagedAndFilteredTblITAssetCategories = filteredTblITAssetCategories
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblITAssetCategories = from o in pagedAndFilteredTblITAssetCategories
//                         select new GetTblITAssetCategoryForViewDto() {
//							TblITAssetCategory = new TblITAssetCategoryDto
//							{
//                                AssetCategory = o.AssetCategory,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblITAssetCategories.CountAsync();

//            return new PagedResultDto<GetTblITAssetCategoryForViewDto>(
//                totalCount,
//                await tblITAssetCategories.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblITAssetCategoryForViewDto> GetTblITAssetCategoryForView(int id)
//         {
//            var tblITAssetCategory = await _tblITAssetCategoryRepository.GetAsync(id);

//            var output = new GetTblITAssetCategoryForViewDto { TblITAssetCategory = ObjectMapper.Map<TblITAssetCategoryDto>(tblITAssetCategory) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetCategories_Edit)]
//		 public async Task<GetTblITAssetCategoryForEditOutput> GetTblITAssetCategoryForEdit(EntityDto input)
//         {
//            var tblITAssetCategory = await _tblITAssetCategoryRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblITAssetCategoryForEditOutput {TblITAssetCategory = ObjectMapper.Map<CreateOrEditTblITAssetCategoryDto>(tblITAssetCategory)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblITAssetCategoryDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetCategories_Create)]
//		 protected virtual async Task Create(CreateOrEditTblITAssetCategoryDto input)
//         {
//            var tblITAssetCategory = ObjectMapper.Map<TblITAssetCategory>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblITAssetCategory.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblITAssetCategoryRepository.InsertAsync(tblITAssetCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetCategories_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblITAssetCategoryDto input)
//         {
//            var tblITAssetCategory = await _tblITAssetCategoryRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblITAssetCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblITAssetCategories_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblITAssetCategoryRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblITAssetCategoriesToExcel(GetAllTblITAssetCategoriesForExcelInput input)
//         {
			
//			var filteredTblITAssetCategories = _tblITAssetCategoryRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AssetCategory.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.AssetCategoryFilter),  e => e.AssetCategory == input.AssetCategoryFilter);

//			var query = (from o in filteredTblITAssetCategories
//                         select new GetTblITAssetCategoryForViewDto() { 
//							TblITAssetCategory = new TblITAssetCategoryDto
//							{
//                                AssetCategory = o.AssetCategory,
//                                Id = o.Id
//							}
//						 });


//            var tblITAssetCategoryListDtos = await query.ToListAsync();

//            return _tblITAssetCategoriesExcelExporter.ExportToFile(tblITAssetCategoryListDtos);
//         }


//    }
//}