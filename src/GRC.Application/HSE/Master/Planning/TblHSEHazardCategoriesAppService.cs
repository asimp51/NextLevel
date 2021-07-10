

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
//	[AbpAuthorize(AppPermissions.Pages_TblHSEHazardCategories)]
//    public class TblHSEHazardCategoriesAppService : GRCAppServiceBase, ITblHSEHazardCategoriesAppService
//    {
//		 private readonly IRepository<TblHSEHazardCategory> _tblHSEHazardCategoryRepository;
//		 private readonly ITblHSEHazardCategoriesExcelExporter _tblHSEHazardCategoriesExcelExporter;
		 

//		  public TblHSEHazardCategoriesAppService(IRepository<TblHSEHazardCategory> tblHSEHazardCategoryRepository, ITblHSEHazardCategoriesExcelExporter tblHSEHazardCategoriesExcelExporter ) 
//		  {
//			_tblHSEHazardCategoryRepository = tblHSEHazardCategoryRepository;
//			_tblHSEHazardCategoriesExcelExporter = tblHSEHazardCategoriesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEHazardCategoryForViewDto>> GetAll(GetAllTblHSEHazardCategoriesInput input)
//         {
			
//			var filteredTblHSEHazardCategories = _tblHSEHazardCategoryRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardCategoryName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardCategoryNameFilter),  e => e.HazardCategoryName == input.HazardCategoryNameFilter);

//			var pagedAndFilteredTblHSEHazardCategories = filteredTblHSEHazardCategories
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEHazardCategories = from o in pagedAndFilteredTblHSEHazardCategories
//                         select new GetTblHSEHazardCategoryForViewDto() {
//							TblHSEHazardCategory = new TblHSEHazardCategoryDto
//							{
//                                HazardCategoryName = o.HazardCategoryName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEHazardCategories.CountAsync();

//            return new PagedResultDto<GetTblHSEHazardCategoryForViewDto>(
//                totalCount,
//                await tblHSEHazardCategories.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEHazardCategoryForViewDto> GetTblHSEHazardCategoryForView(int id)
//         {
//            var tblHSEHazardCategory = await _tblHSEHazardCategoryRepository.GetAsync(id);

//            var output = new GetTblHSEHazardCategoryForViewDto { TblHSEHazardCategory = ObjectMapper.Map<TblHSEHazardCategoryDto>(tblHSEHazardCategory) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardCategories_Edit)]
//		 public async Task<GetTblHSEHazardCategoryForEditOutput> GetTblHSEHazardCategoryForEdit(EntityDto input)
//         {
//            var tblHSEHazardCategory = await _tblHSEHazardCategoryRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEHazardCategoryForEditOutput {TblHSEHazardCategory = ObjectMapper.Map<CreateOrEditTblHSEHazardCategoryDto>(tblHSEHazardCategory)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEHazardCategoryDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardCategories_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEHazardCategoryDto input)
//         {
//            var tblHSEHazardCategory = ObjectMapper.Map<TblHSEHazardCategory>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEHazardCategory.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEHazardCategoryRepository.InsertAsync(tblHSEHazardCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardCategories_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEHazardCategoryDto input)
//         {
//            var tblHSEHazardCategory = await _tblHSEHazardCategoryRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEHazardCategory);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardCategories_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEHazardCategoryRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEHazardCategoriesToExcel(GetAllTblHSEHazardCategoriesForExcelInput input)
//         {
			
//			var filteredTblHSEHazardCategories = _tblHSEHazardCategoryRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardCategoryName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardCategoryNameFilter),  e => e.HazardCategoryName == input.HazardCategoryNameFilter);

//			var query = (from o in filteredTblHSEHazardCategories
//                         select new GetTblHSEHazardCategoryForViewDto() { 
//							TblHSEHazardCategory = new TblHSEHazardCategoryDto
//							{
//                                HazardCategoryName = o.HazardCategoryName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEHazardCategoryListDtos = await query.ToListAsync();

//            return _tblHSEHazardCategoriesExcelExporter.ExportToFile(tblHSEHazardCategoryListDtos);
//         }


//    }
//}