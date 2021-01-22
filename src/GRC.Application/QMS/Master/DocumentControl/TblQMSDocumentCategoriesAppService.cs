

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.DocumentControl.Exporting;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.DocumentControl
{
	[AbpAuthorize(AppPermissions.Pages_TblQMSDocumentCategories)]
    public class TblQMSDocumentCategoriesAppService : GRCAppServiceBase, ITblQMSDocumentCategoriesAppService
    {
		 private readonly IRepository<TblQMSDocumentCategory> _tblQMSDocumentCategoryRepository;
		 private readonly ITblQMSDocumentCategoriesExcelExporter _tblQMSDocumentCategoriesExcelExporter;
		 

		  public TblQMSDocumentCategoriesAppService(IRepository<TblQMSDocumentCategory> tblQMSDocumentCategoryRepository, ITblQMSDocumentCategoriesExcelExporter tblQMSDocumentCategoriesExcelExporter ) 
		  {
			_tblQMSDocumentCategoryRepository = tblQMSDocumentCategoryRepository;
			_tblQMSDocumentCategoriesExcelExporter = tblQMSDocumentCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSDocumentCategoryForViewDto>> GetAll(GetAllTblQMSDocumentCategoriesInput input)
         {
			
			var filteredTblQMSDocumentCategories = _tblQMSDocumentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentCategoryNameFilter),  e => e.DocumentCategoryName == input.DocumentCategoryNameFilter);

			var pagedAndFilteredTblQMSDocumentCategories = filteredTblQMSDocumentCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSDocumentCategories = from o in pagedAndFilteredTblQMSDocumentCategories
                         select new GetTblQMSDocumentCategoryForViewDto() {
							TblQMSDocumentCategory = new TblQMSDocumentCategoryDto
							{
                                DocumentCategoryName = o.DocumentCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSDocumentCategories.CountAsync();

            return new PagedResultDto<GetTblQMSDocumentCategoryForViewDto>(
                totalCount,
                await tblQMSDocumentCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSDocumentCategoryForViewDto> GetTblQMSDocumentCategoryForView(int id)
         {
            var tblQMSDocumentCategory = await _tblQMSDocumentCategoryRepository.GetAsync(id);

            var output = new GetTblQMSDocumentCategoryForViewDto { TblQMSDocumentCategory = ObjectMapper.Map<TblQMSDocumentCategoryDto>(tblQMSDocumentCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentCategories_Edit)]
		 public async Task<GetTblQMSDocumentCategoryForEditOutput> GetTblQMSDocumentCategoryForEdit(EntityDto input)
         {
            var tblQMSDocumentCategory = await _tblQMSDocumentCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSDocumentCategoryForEditOutput {TblQMSDocumentCategory = ObjectMapper.Map<CreateOrEditTblQMSDocumentCategoryDto>(tblQMSDocumentCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSDocumentCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSDocumentCategoryDto input)
         {
            var tblQMSDocumentCategory = ObjectMapper.Map<TblQMSDocumentCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSDocumentCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSDocumentCategoryRepository.InsertAsync(tblQMSDocumentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSDocumentCategoryDto input)
         {
            var tblQMSDocumentCategory = await _tblQMSDocumentCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSDocumentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSDocumentCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSDocumentCategoriesToExcel(GetAllTblQMSDocumentCategoriesForExcelInput input)
         {
			
			var filteredTblQMSDocumentCategories = _tblQMSDocumentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentCategoryNameFilter),  e => e.DocumentCategoryName == input.DocumentCategoryNameFilter);

			var query = (from o in filteredTblQMSDocumentCategories
                         select new GetTblQMSDocumentCategoryForViewDto() { 
							TblQMSDocumentCategory = new TblQMSDocumentCategoryDto
							{
                                DocumentCategoryName = o.DocumentCategoryName,
                                Id = o.Id
							}
						 });


            var tblQMSDocumentCategoryListDtos = await query.ToListAsync();

            return _tblQMSDocumentCategoriesExcelExporter.ExportToFile(tblQMSDocumentCategoryListDtos);
         }


    }
}