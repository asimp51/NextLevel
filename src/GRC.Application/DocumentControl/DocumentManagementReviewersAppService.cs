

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
	[AbpAuthorize(AppPermissions.Pages_DocumentManagementReviewers)]
    public class DocumentManagementReviewersAppService : GRCAppServiceBase, IDocumentManagementReviewersAppService
    {
		 private readonly IRepository<DocumentManagementReviewer> _documentManagementReviewerRepository;
		 private readonly IDocumentManagementReviewersExcelExporter _documentManagementReviewersExcelExporter;
		 

		  public DocumentManagementReviewersAppService(IRepository<DocumentManagementReviewer> documentManagementReviewerRepository, IDocumentManagementReviewersExcelExporter documentManagementReviewersExcelExporter ) 
		  {
			_documentManagementReviewerRepository = documentManagementReviewerRepository;
			_documentManagementReviewersExcelExporter = documentManagementReviewersExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDocumentManagementReviewerForViewDto>> GetAll(GetAllDocumentManagementReviewersInput input)
         {
			
			var filteredDocumentManagementReviewers = _documentManagementReviewerRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false );

			var pagedAndFilteredDocumentManagementReviewers = filteredDocumentManagementReviewers
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentManagementReviewers = from o in pagedAndFilteredDocumentManagementReviewers
                         select new GetDocumentManagementReviewerForViewDto() {
							DocumentManagementReviewer = new DocumentManagementReviewerDto
							{
                                Id = o.Id
							}
						};

            var totalCount = await filteredDocumentManagementReviewers.CountAsync();

            return new PagedResultDto<GetDocumentManagementReviewerForViewDto>(
                totalCount,
                await documentManagementReviewers.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentManagementReviewerForViewDto> GetDocumentManagementReviewerForView(int id)
         {
            var documentManagementReviewer = await _documentManagementReviewerRepository.GetAsync(id);

            var output = new GetDocumentManagementReviewerForViewDto { DocumentManagementReviewer = ObjectMapper.Map<DocumentManagementReviewerDto>(documentManagementReviewer) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentManagementReviewers_Edit)]
		 public async Task<GetDocumentManagementReviewerForEditOutput> GetDocumentManagementReviewerForEdit(EntityDto input)
         {
            var documentManagementReviewer = await _documentManagementReviewerRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentManagementReviewerForEditOutput {DocumentManagementReviewer = ObjectMapper.Map<CreateOrEditDocumentManagementReviewerDto>(documentManagementReviewer)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentManagementReviewerDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentManagementReviewers_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentManagementReviewerDto input)
         {
            var documentManagementReviewer = ObjectMapper.Map<DocumentManagementReviewer>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentManagementReviewer.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentManagementReviewerRepository.InsertAsync(documentManagementReviewer);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentManagementReviewers_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentManagementReviewerDto input)
         {
            var documentManagementReviewer = await _documentManagementReviewerRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentManagementReviewer);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentManagementReviewers_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentManagementReviewerRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentManagementReviewersToExcel(GetAllDocumentManagementReviewersForExcelInput input)
         {
			
			var filteredDocumentManagementReviewers = _documentManagementReviewerRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false );

			var query = (from o in filteredDocumentManagementReviewers
                         select new GetDocumentManagementReviewerForViewDto() { 
							DocumentManagementReviewer = new DocumentManagementReviewerDto
							{
                                Id = o.Id
							}
						 });


            var documentManagementReviewerListDtos = await query.ToListAsync();

            return _documentManagementReviewersExcelExporter.ExportToFile(documentManagementReviewerListDtos);
         }


    }
}