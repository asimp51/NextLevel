

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.QMS.Master.Operations.Exporting;
//using GRC.QMS.Master.Operations.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.QMS.Master.Operations
//{
//	[AbpAuthorize(AppPermissions.Pages_TblQMSProductCategories)]
//    public class TblQMSProductCategoriesAppService : GRCAppServiceBase, ITblQMSProductCategoriesAppService
//    {
//		 private readonly IRepository<TblQMSProductCategory> _tblQMSProductCategoryRepository;
//		 private readonly ITblQMSProductCategoriesExcelExporter _tblQMSProductCategoriesExcelExporter;
		 

//		  public TblQMSProductCategoriesAppService(IRepository<TblQMSProductCategory> tblQMSProductCategoryRepository, ITblQMSProductCategoriesExcelExporter tblQMSProductCategoriesExcelExporter ) 
//		  {
//			_tblQMSProductCategoryRepository = tblQMSProductCategoryRepository;
//			_tblQMSProductCategoriesExcelExporter = tblQMSProductCategoriesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblQMSProductCategoryForViewDto>> GetAll(GetAllTblQMSProductCategoriesInput input)
//         {
			
//			var filteredTblQMSProductCategories = _tblQMSProductCategoryRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProductCategoryName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ProductCategoryNameFilter),  e => e.ProductCategoryName == input.ProductCategoryNameFilter);

//			var pagedAndFilteredTblQMSProductCategories = filteredTblQMSProductCategories
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblQMSProductCategories = from o in pagedAndFilteredTblQMSProductCategories
//                         select new GetTblQMSProductCategoryForViewDto() {
//							TblQMSProductCategory = new TblQMSProductCategoryDto
//							{
//                                ProductCategoryName = o.ProductCategoryName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblQMSProductCategories.CountAsync();

//            return new PagedResultDto<GetTblQMSProductCategoryForViewDto>(
//                totalCount,
//                await tblQMSProductCategories.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblQMSProductCategoryForViewDto> GetTblQMSProductCategoryForView(int id)
//         {
//            var tblQMSProductCategory = await _tblQMSProductCategoryRepository.GetAsync(id);

//            var output = new GetTblQMSProductCategoryForViewDto { TblQMSProductCategory = ObjectMapper.Map<TblQMSProductCategoryDto>(tblQMSProductCategory) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblQMSProductCategories_Edit)]
//		 public async Task<GetTblQMSProductCategoryForEditOutput> GetTblQMSProductCategoryForEdit(EntityDto input)
//         {
//            var tblQMSProductCategory = await _tblQMSProductCategoryRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblQMSProductCategoryForEditOutput {TblQMSProductCategory = ObjectMapper.Map<CreateOrEditTblQMSProductCategoryDto>(tblQMSProductCategory)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblQMSProductCategoryDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSProductCategories_Create)]
//		 protected virtual async Task Create(CreateOrEditTblQMSProductCategoryDto input)
//         {
//            var tblQMSProductCategory = ObjectMapper.Map<TblQMSProductCategory>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblQMSProductCategory.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblQMSProductCategoryRepository.InsertAsync(tblQMSProductCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSProductCategories_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblQMSProductCategoryDto input)
//         {
//            var tblQMSProductCategory = await _tblQMSProductCategoryRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblQMSProductCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSProductCategories_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblQMSProductCategoryRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblQMSProductCategoriesToExcel(GetAllTblQMSProductCategoriesForExcelInput input)
//         {
			
//			var filteredTblQMSProductCategories = _tblQMSProductCategoryRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProductCategoryName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.ProductCategoryNameFilter),  e => e.ProductCategoryName == input.ProductCategoryNameFilter);

//			var query = (from o in filteredTblQMSProductCategories
//                         select new GetTblQMSProductCategoryForViewDto() { 
//							TblQMSProductCategory = new TblQMSProductCategoryDto
//							{
//                                ProductCategoryName = o.ProductCategoryName,
//                                Id = o.Id
//							}
//						 });


//            var tblQMSProductCategoryListDtos = await query.ToListAsync();

//            return _tblQMSProductCategoriesExcelExporter.ExportToFile(tblQMSProductCategoryListDtos);
//         }


//    }
//}