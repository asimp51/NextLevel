

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.DocumentControl.Exporting;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.DocumentControl
{
	[AbpAuthorize(AppPermissions.Pages_DocumentCategories)]
    public class DocumentCategoriesAppService : GRCAppServiceBase, IDocumentCategoriesAppService
    {
		 private readonly IRepository<DocumentCategory> _documentCategoryRepository;
		 private readonly IDocumentCategoriesExcelExporter _documentCategoriesExcelExporter;
		 

		  public DocumentCategoriesAppService(IRepository<DocumentCategory> documentCategoryRepository, IDocumentCategoriesExcelExporter documentCategoriesExcelExporter ) 
		  {
			_documentCategoryRepository = documentCategoryRepository;
			_documentCategoriesExcelExporter = documentCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDocumentCategoryForViewDto>> GetAll(GetAllDocumentCategoriesInput input)
         {
			
			var filteredDocumentCategories = _documentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentCategoryNameFilter),  e => e.DocumentCategoryName == input.DocumentCategoryNameFilter);

			var pagedAndFilteredDocumentCategories = filteredDocumentCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentCategories = from o in pagedAndFilteredDocumentCategories
                         select new GetDocumentCategoryForViewDto() {
							DocumentCategory = new DocumentCategoryDto
							{
                                DocumentCategoryName = o.DocumentCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredDocumentCategories.CountAsync();

            return new PagedResultDto<GetDocumentCategoryForViewDto>(
                totalCount,
                await documentCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentCategoryForViewDto> GetDocumentCategoryForView(int id)
         {
            var documentCategory = await _documentCategoryRepository.GetAsync(id);

            var output = new GetDocumentCategoryForViewDto { DocumentCategory = ObjectMapper.Map<DocumentCategoryDto>(documentCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentCategories_Edit)]
		 public async Task<GetDocumentCategoryForEditOutput> GetDocumentCategoryForEdit(EntityDto input)
         {
            var documentCategory = await _documentCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentCategoryForEditOutput {DocumentCategory = ObjectMapper.Map<CreateOrEditDocumentCategoryDto>(documentCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentCategories_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentCategoryDto input)
         {
            var documentCategory = ObjectMapper.Map<DocumentCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentCategoryRepository.InsertAsync(documentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentCategoryDto input)
         {
            var documentCategory = await _documentCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentCategoriesToExcel(GetAllDocumentCategoriesForExcelInput input)
         {
			
			var filteredDocumentCategories = _documentCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentCategoryNameFilter),  e => e.DocumentCategoryName == input.DocumentCategoryNameFilter);

			var query = (from o in filteredDocumentCategories
                         select new GetDocumentCategoryForViewDto() { 
							DocumentCategory = new DocumentCategoryDto
							{
                                DocumentCategoryName = o.DocumentCategoryName,
                                Id = o.Id
							}
						 });


            var documentCategoryListDtos = await query.ToListAsync();

            return _documentCategoriesExcelExporter.ExportToFile(documentCategoryListDtos);
         }


    }
}