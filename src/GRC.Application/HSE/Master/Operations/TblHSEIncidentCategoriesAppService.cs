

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEIncidentCategories)]
    public class TblHSEIncidentCategoriesAppService : GRCAppServiceBase, ITblHSEIncidentCategoriesAppService
    {
		 private readonly IRepository<TblHSEIncidentCategory> _tblHSEIncidentCategoryRepository;
		 private readonly ITblHSEIncidentCategoriesExcelExporter _tblHSEIncidentCategoriesExcelExporter;
		 

		  public TblHSEIncidentCategoriesAppService(IRepository<TblHSEIncidentCategory> tblHSEIncidentCategoryRepository, ITblHSEIncidentCategoriesExcelExporter tblHSEIncidentCategoriesExcelExporter ) 
		  {
			_tblHSEIncidentCategoryRepository = tblHSEIncidentCategoryRepository;
			_tblHSEIncidentCategoriesExcelExporter = tblHSEIncidentCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEIncidentCategoryForViewDto>> GetAll(GetAllTblHSEIncidentCategoriesInput input)
         {
			
			var filteredTblHSEIncidentCategories = _tblHSEIncidentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryNameFilter),  e => e.IncidentCategoryName == input.IncidentCategoryNameFilter);

			var pagedAndFilteredTblHSEIncidentCategories = filteredTblHSEIncidentCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEIncidentCategories = from o in pagedAndFilteredTblHSEIncidentCategories
                         select new GetTblHSEIncidentCategoryForViewDto() {
							TblHSEIncidentCategory = new TblHSEIncidentCategoryDto
							{
                                IncidentCategoryName = o.IncidentCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEIncidentCategories.CountAsync();

            return new PagedResultDto<GetTblHSEIncidentCategoryForViewDto>(
                totalCount,
                await tblHSEIncidentCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEIncidentCategoryForViewDto> GetTblHSEIncidentCategoryForView(int id)
         {
            var tblHSEIncidentCategory = await _tblHSEIncidentCategoryRepository.GetAsync(id);

            var output = new GetTblHSEIncidentCategoryForViewDto { TblHSEIncidentCategory = ObjectMapper.Map<TblHSEIncidentCategoryDto>(tblHSEIncidentCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEIncidentCategories_Edit)]
		 public async Task<GetTblHSEIncidentCategoryForEditOutput> GetTblHSEIncidentCategoryForEdit(EntityDto input)
         {
            var tblHSEIncidentCategory = await _tblHSEIncidentCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEIncidentCategoryForEditOutput {TblHSEIncidentCategory = ObjectMapper.Map<CreateOrEditTblHSEIncidentCategoryDto>(tblHSEIncidentCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEIncidentCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEIncidentCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEIncidentCategoryDto input)
         {
            var tblHSEIncidentCategory = ObjectMapper.Map<TblHSEIncidentCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEIncidentCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEIncidentCategoryRepository.InsertAsync(tblHSEIncidentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEIncidentCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEIncidentCategoryDto input)
         {
            var tblHSEIncidentCategory = await _tblHSEIncidentCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEIncidentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEIncidentCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEIncidentCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEIncidentCategoriesToExcel(GetAllTblHSEIncidentCategoriesForExcelInput input)
         {
			
			var filteredTblHSEIncidentCategories = _tblHSEIncidentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryNameFilter),  e => e.IncidentCategoryName == input.IncidentCategoryNameFilter);

			var query = (from o in filteredTblHSEIncidentCategories
                         select new GetTblHSEIncidentCategoryForViewDto() { 
							TblHSEIncidentCategory = new TblHSEIncidentCategoryDto
							{
                                IncidentCategoryName = o.IncidentCategoryName,
                                Id = o.Id
							}
						 });


            var tblHSEIncidentCategoryListDtos = await query.ToListAsync();

            return _tblHSEIncidentCategoriesExcelExporter.ExportToFile(tblHSEIncidentCategoryListDtos);
         }


    }
}