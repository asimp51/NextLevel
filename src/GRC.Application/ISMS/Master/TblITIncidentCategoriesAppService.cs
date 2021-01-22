

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.ISMS.Master.Exporting;
using GRC.ISMS.Master.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.ISMS.Master
{
	[AbpAuthorize(AppPermissions.Pages_TblITIncidentCategories)]
    public class TblITIncidentCategoriesAppService : GRCAppServiceBase, ITblITIncidentCategoriesAppService
    {
		 private readonly IRepository<TblITIncidentCategory> _tblITIncidentCategoryRepository;
		 private readonly ITblITIncidentCategoriesExcelExporter _tblITIncidentCategoriesExcelExporter;
		 

		  public TblITIncidentCategoriesAppService(IRepository<TblITIncidentCategory> tblITIncidentCategoryRepository, ITblITIncidentCategoriesExcelExporter tblITIncidentCategoriesExcelExporter ) 
		  {
			_tblITIncidentCategoryRepository = tblITIncidentCategoryRepository;
			_tblITIncidentCategoriesExcelExporter = tblITIncidentCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblITIncidentCategoryForViewDto>> GetAll(GetAllTblITIncidentCategoriesInput input)
         {
			
			var filteredTblITIncidentCategories = _tblITIncidentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryFilter),  e => e.IncidentCategory == input.IncidentCategoryFilter);

			var pagedAndFilteredTblITIncidentCategories = filteredTblITIncidentCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblITIncidentCategories = from o in pagedAndFilteredTblITIncidentCategories
                         select new GetTblITIncidentCategoryForViewDto() {
							TblITIncidentCategory = new TblITIncidentCategoryDto
							{
                                IncidentCategory = o.IncidentCategory,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblITIncidentCategories.CountAsync();

            return new PagedResultDto<GetTblITIncidentCategoryForViewDto>(
                totalCount,
                await tblITIncidentCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblITIncidentCategoryForViewDto> GetTblITIncidentCategoryForView(int id)
         {
            var tblITIncidentCategory = await _tblITIncidentCategoryRepository.GetAsync(id);

            var output = new GetTblITIncidentCategoryForViewDto { TblITIncidentCategory = ObjectMapper.Map<TblITIncidentCategoryDto>(tblITIncidentCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentCategories_Edit)]
		 public async Task<GetTblITIncidentCategoryForEditOutput> GetTblITIncidentCategoryForEdit(EntityDto input)
         {
            var tblITIncidentCategory = await _tblITIncidentCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblITIncidentCategoryForEditOutput {TblITIncidentCategory = ObjectMapper.Map<CreateOrEditTblITIncidentCategoryDto>(tblITIncidentCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblITIncidentCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblITIncidentCategoryDto input)
         {
            var tblITIncidentCategory = ObjectMapper.Map<TblITIncidentCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblITIncidentCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblITIncidentCategoryRepository.InsertAsync(tblITIncidentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblITIncidentCategoryDto input)
         {
            var tblITIncidentCategory = await _tblITIncidentCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblITIncidentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblITIncidentCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblITIncidentCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblITIncidentCategoriesToExcel(GetAllTblITIncidentCategoriesForExcelInput input)
         {
			
			var filteredTblITIncidentCategories = _tblITIncidentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentCategory.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryFilter),  e => e.IncidentCategory == input.IncidentCategoryFilter);

			var query = (from o in filteredTblITIncidentCategories
                         select new GetTblITIncidentCategoryForViewDto() { 
							TblITIncidentCategory = new TblITIncidentCategoryDto
							{
                                IncidentCategory = o.IncidentCategory,
                                Id = o.Id
							}
						 });


            var tblITIncidentCategoryListDtos = await query.ToListAsync();

            return _tblITIncidentCategoriesExcelExporter.ExportToFile(tblITIncidentCategoryListDtos);
         }


    }
}