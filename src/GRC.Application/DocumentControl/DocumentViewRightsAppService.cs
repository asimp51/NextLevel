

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
	[AbpAuthorize(AppPermissions.Pages_DocumentViewRights)]
    public class DocumentViewRightsAppService : GRCAppServiceBase, IDocumentViewRightsAppService
    {
		 private readonly IRepository<DocumentViewRight> _documentViewRightRepository;
		 private readonly IDocumentViewRightsExcelExporter _documentViewRightsExcelExporter;
		 

		  public DocumentViewRightsAppService(IRepository<DocumentViewRight> documentViewRightRepository, IDocumentViewRightsExcelExporter documentViewRightsExcelExporter ) 
		  {
			_documentViewRightRepository = documentViewRightRepository;
			_documentViewRightsExcelExporter = documentViewRightsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDocumentViewRightForViewDto>> GetAll(GetAllDocumentViewRightsInput input)
         {
			
			var filteredDocumentViewRights = _documentViewRightRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false );

			var pagedAndFilteredDocumentViewRights = filteredDocumentViewRights
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentViewRights = from o in pagedAndFilteredDocumentViewRights
                         select new GetDocumentViewRightForViewDto() {
							DocumentViewRight = new DocumentViewRightDto
							{
                                Id = o.Id
							}
						};

            var totalCount = await filteredDocumentViewRights.CountAsync();

            return new PagedResultDto<GetDocumentViewRightForViewDto>(
                totalCount,
                await documentViewRights.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentViewRightForViewDto> GetDocumentViewRightForView(int id)
         {
            var documentViewRight = await _documentViewRightRepository.GetAsync(id);

            var output = new GetDocumentViewRightForViewDto { DocumentViewRight = ObjectMapper.Map<DocumentViewRightDto>(documentViewRight) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentViewRights_Edit)]
		 public async Task<GetDocumentViewRightForEditOutput> GetDocumentViewRightForEdit(EntityDto input)
         {
            var documentViewRight = await _documentViewRightRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentViewRightForEditOutput {DocumentViewRight = ObjectMapper.Map<CreateOrEditDocumentViewRightDto>(documentViewRight)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentViewRightDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentViewRights_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentViewRightDto input)
         {
            var documentViewRight = ObjectMapper.Map<DocumentViewRight>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentViewRight.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentViewRightRepository.InsertAsync(documentViewRight);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentViewRights_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentViewRightDto input)
         {
            var documentViewRight = await _documentViewRightRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentViewRight);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentViewRights_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentViewRightRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentViewRightsToExcel(GetAllDocumentViewRightsForExcelInput input)
         {
			
			var filteredDocumentViewRights = _documentViewRightRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false );

			var query = (from o in filteredDocumentViewRights
                         select new GetDocumentViewRightForViewDto() { 
							DocumentViewRight = new DocumentViewRightDto
							{
                                Id = o.Id
							}
						 });


            var documentViewRightListDtos = await query.ToListAsync();

            return _documentViewRightsExcelExporter.ExportToFile(documentViewRightListDtos);
         }


    }
}