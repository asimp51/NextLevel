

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
	[AbpAuthorize(AppPermissions.Pages_DocumentChangeRights)]
    public class DocumentChangeRightsAppService : GRCAppServiceBase, IDocumentChangeRightsAppService
    {
		 private readonly IRepository<DocumentChangeRight> _documentChangeRightRepository;
		 private readonly IDocumentChangeRightsExcelExporter _documentChangeRightsExcelExporter;
		 

		  public DocumentChangeRightsAppService(IRepository<DocumentChangeRight> documentChangeRightRepository, IDocumentChangeRightsExcelExporter documentChangeRightsExcelExporter ) 
		  {
			_documentChangeRightRepository = documentChangeRightRepository;
			_documentChangeRightsExcelExporter = documentChangeRightsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDocumentChangeRightForViewDto>> GetAll(GetAllDocumentChangeRightsInput input)
         {
			
			var filteredDocumentChangeRights = _documentChangeRightRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false );

			var pagedAndFilteredDocumentChangeRights = filteredDocumentChangeRights
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentChangeRights = from o in pagedAndFilteredDocumentChangeRights
                         select new GetDocumentChangeRightForViewDto() {
							DocumentChangeRight = new DocumentChangeRightDto
							{
                                Id = o.Id
							}
						};

            var totalCount = await filteredDocumentChangeRights.CountAsync();

            return new PagedResultDto<GetDocumentChangeRightForViewDto>(
                totalCount,
                await documentChangeRights.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentChangeRightForViewDto> GetDocumentChangeRightForView(int id)
         {
            var documentChangeRight = await _documentChangeRightRepository.GetAsync(id);

            var output = new GetDocumentChangeRightForViewDto { DocumentChangeRight = ObjectMapper.Map<DocumentChangeRightDto>(documentChangeRight) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentChangeRights_Edit)]
		 public async Task<GetDocumentChangeRightForEditOutput> GetDocumentChangeRightForEdit(EntityDto input)
         {
            var documentChangeRight = await _documentChangeRightRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentChangeRightForEditOutput {DocumentChangeRight = ObjectMapper.Map<CreateOrEditDocumentChangeRightDto>(documentChangeRight)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentChangeRightDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentChangeRights_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentChangeRightDto input)
         {
            var documentChangeRight = ObjectMapper.Map<DocumentChangeRight>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentChangeRight.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentChangeRightRepository.InsertAsync(documentChangeRight);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentChangeRights_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentChangeRightDto input)
         {
            var documentChangeRight = await _documentChangeRightRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentChangeRight);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentChangeRights_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentChangeRightRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentChangeRightsToExcel(GetAllDocumentChangeRightsForExcelInput input)
         {
			
			var filteredDocumentChangeRights = _documentChangeRightRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false );

			var query = (from o in filteredDocumentChangeRights
                         select new GetDocumentChangeRightForViewDto() { 
							DocumentChangeRight = new DocumentChangeRightDto
							{
                                Id = o.Id
							}
						 });


            var documentChangeRightListDtos = await query.ToListAsync();

            return _documentChangeRightsExcelExporter.ExportToFile(documentChangeRightListDtos);
         }


    }
}