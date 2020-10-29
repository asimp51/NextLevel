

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
	[AbpAuthorize(AppPermissions.Pages_DocumentFlowLines)]
    public class DocumentFlowLinesAppService : GRCAppServiceBase, IDocumentFlowLinesAppService
    {
		 private readonly IRepository<DocumentFlowLine> _documentFlowLineRepository;
		 private readonly IDocumentFlowLinesExcelExporter _documentFlowLinesExcelExporter;
		 

		  public DocumentFlowLinesAppService(IRepository<DocumentFlowLine> documentFlowLineRepository, IDocumentFlowLinesExcelExporter documentFlowLinesExcelExporter ) 
		  {
			_documentFlowLineRepository = documentFlowLineRepository;
			_documentFlowLinesExcelExporter = documentFlowLinesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDocumentFlowLineForViewDto>> GetAll(GetAllDocumentFlowLinesInput input)
         {
			
			var filteredDocumentFlowLines = _documentFlowLineRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter) || e.AttachedFile.Contains(input.Filter));

			var pagedAndFilteredDocumentFlowLines = filteredDocumentFlowLines
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentFlowLines = from o in pagedAndFilteredDocumentFlowLines
                         select new GetDocumentFlowLineForViewDto() {
							DocumentFlowLine = new DocumentFlowLineDto
							{
                                Id = o.Id
							}
						};

            var totalCount = await filteredDocumentFlowLines.CountAsync();

            return new PagedResultDto<GetDocumentFlowLineForViewDto>(
                totalCount,
                await documentFlowLines.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentFlowLineForViewDto> GetDocumentFlowLineForView(int id)
         {
            var documentFlowLine = await _documentFlowLineRepository.GetAsync(id);

            var output = new GetDocumentFlowLineForViewDto { DocumentFlowLine = ObjectMapper.Map<DocumentFlowLineDto>(documentFlowLine) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentFlowLines_Edit)]
		 public async Task<GetDocumentFlowLineForEditOutput> GetDocumentFlowLineForEdit(EntityDto input)
         {
            var documentFlowLine = await _documentFlowLineRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentFlowLineForEditOutput {DocumentFlowLine = ObjectMapper.Map<CreateOrEditDocumentFlowLineDto>(documentFlowLine)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentFlowLineDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentFlowLines_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentFlowLineDto input)
         {
            var documentFlowLine = ObjectMapper.Map<DocumentFlowLine>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentFlowLine.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentFlowLineRepository.InsertAsync(documentFlowLine);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentFlowLines_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentFlowLineDto input)
         {
            var documentFlowLine = await _documentFlowLineRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentFlowLine);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentFlowLines_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentFlowLineRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentFlowLinesToExcel(GetAllDocumentFlowLinesForExcelInput input)
         {
			
			var filteredDocumentFlowLines = _documentFlowLineRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Comment.Contains(input.Filter) || e.AttachedFile.Contains(input.Filter));

			var query = (from o in filteredDocumentFlowLines
                         select new GetDocumentFlowLineForViewDto() { 
							DocumentFlowLine = new DocumentFlowLineDto
							{
                                Id = o.Id
							}
						 });


            var documentFlowLineListDtos = await query.ToListAsync();

            return _documentFlowLinesExcelExporter.ExportToFile(documentFlowLineListDtos);
         }


    }
}