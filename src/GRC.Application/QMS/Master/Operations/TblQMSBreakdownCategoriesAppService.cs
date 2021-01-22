

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.Operations.Exporting;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories)]
    public class TblQMSBreakdownCategoriesAppService : GRCAppServiceBase, ITblQMSBreakdownCategoriesAppService
    {
		 private readonly IRepository<TblQMSBreakdownCategory> _tblQMSBreakdownCategoryRepository;
		 private readonly ITblQMSBreakdownCategoriesExcelExporter _tblQMSBreakdownCategoriesExcelExporter;
		 

		  public TblQMSBreakdownCategoriesAppService(IRepository<TblQMSBreakdownCategory> tblQMSBreakdownCategoryRepository, ITblQMSBreakdownCategoriesExcelExporter tblQMSBreakdownCategoriesExcelExporter ) 
		  {
			_tblQMSBreakdownCategoryRepository = tblQMSBreakdownCategoryRepository;
			_tblQMSBreakdownCategoriesExcelExporter = tblQMSBreakdownCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSBreakdownCategoryForViewDto>> GetAll(GetAllTblQMSBreakdownCategoriesInput input)
         {
			
			var filteredTblQMSBreakdownCategories = _tblQMSBreakdownCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.BreakdownCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.BreakdownCategoryNameFilter),  e => e.BreakdownCategoryName == input.BreakdownCategoryNameFilter);

			var pagedAndFilteredTblQMSBreakdownCategories = filteredTblQMSBreakdownCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSBreakdownCategories = from o in pagedAndFilteredTblQMSBreakdownCategories
                         select new GetTblQMSBreakdownCategoryForViewDto() {
							TblQMSBreakdownCategory = new TblQMSBreakdownCategoryDto
							{
                                BreakdownCategoryName = o.BreakdownCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSBreakdownCategories.CountAsync();

            return new PagedResultDto<GetTblQMSBreakdownCategoryForViewDto>(
                totalCount,
                await tblQMSBreakdownCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSBreakdownCategoryForViewDto> GetTblQMSBreakdownCategoryForView(int id)
         {
            var tblQMSBreakdownCategory = await _tblQMSBreakdownCategoryRepository.GetAsync(id);

            var output = new GetTblQMSBreakdownCategoryForViewDto { TblQMSBreakdownCategory = ObjectMapper.Map<TblQMSBreakdownCategoryDto>(tblQMSBreakdownCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories_Edit)]
		 public async Task<GetTblQMSBreakdownCategoryForEditOutput> GetTblQMSBreakdownCategoryForEdit(EntityDto input)
         {
            var tblQMSBreakdownCategory = await _tblQMSBreakdownCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSBreakdownCategoryForEditOutput {TblQMSBreakdownCategory = ObjectMapper.Map<CreateOrEditTblQMSBreakdownCategoryDto>(tblQMSBreakdownCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSBreakdownCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSBreakdownCategoryDto input)
         {
            var tblQMSBreakdownCategory = ObjectMapper.Map<TblQMSBreakdownCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSBreakdownCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSBreakdownCategoryRepository.InsertAsync(tblQMSBreakdownCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSBreakdownCategoryDto input)
         {
            var tblQMSBreakdownCategory = await _tblQMSBreakdownCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSBreakdownCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSBreakdownCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSBreakdownCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSBreakdownCategoriesToExcel(GetAllTblQMSBreakdownCategoriesForExcelInput input)
         {
			
			var filteredTblQMSBreakdownCategories = _tblQMSBreakdownCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.BreakdownCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.BreakdownCategoryNameFilter),  e => e.BreakdownCategoryName == input.BreakdownCategoryNameFilter);

			var query = (from o in filteredTblQMSBreakdownCategories
                         select new GetTblQMSBreakdownCategoryForViewDto() { 
							TblQMSBreakdownCategory = new TblQMSBreakdownCategoryDto
							{
                                BreakdownCategoryName = o.BreakdownCategoryName,
                                Id = o.Id
							}
						 });


            var tblQMSBreakdownCategoryListDtos = await query.ToListAsync();

            return _tblQMSBreakdownCategoriesExcelExporter.ExportToFile(tblQMSBreakdownCategoryListDtos);
         }


    }
}