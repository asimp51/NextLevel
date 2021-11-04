using GRC.DocumentControl;
					using System.Collections.Generic;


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
	[AbpAuthorize(AppPermissions.Pages_DocumentProcesses)]
    public class DocumentProcessesAppService : GRCAppServiceBase, IDocumentProcessesAppService
    {
		 private readonly IRepository<DocumentProcess> _documentProcessRepository;
		 private readonly IDocumentProcessesExcelExporter _documentProcessesExcelExporter;
		 private readonly IRepository<DocumentManagement,int> _lookup_documentManagementRepository;
		 

		  public DocumentProcessesAppService(IRepository<DocumentProcess> documentProcessRepository, IDocumentProcessesExcelExporter documentProcessesExcelExporter , IRepository<DocumentManagement, int> lookup_documentManagementRepository) 
		  {
			_documentProcessRepository = documentProcessRepository;
			_documentProcessesExcelExporter = documentProcessesExcelExporter;
			_lookup_documentManagementRepository = lookup_documentManagementRepository;
		
		  }

		 public async Task<PagedResultDto<GetDocumentProcessForViewDto>> GetAll(GetAllDocumentProcessesInput input)
         {
			
			var filteredDocumentProcesses = _documentProcessRepository.GetAll()
						.Include( e => e.DocumentManagementFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProcessName.Contains(input.Filter) || e.SectionNo.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessNameFilter),  e => e.ProcessName == input.ProcessNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SectionNoFilter),  e => e.SectionNo == input.SectionNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentManagementDocumentNameFilter), e => e.DocumentManagementFk != null && e.DocumentManagementFk.DocumentName == input.DocumentManagementDocumentNameFilter);

			var pagedAndFilteredDocumentProcesses = filteredDocumentProcesses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentProcesses = from o in pagedAndFilteredDocumentProcesses
                         join o1 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetDocumentProcessForViewDto() {
							DocumentProcess = new DocumentProcessDto
							{
                                ProcessName = o.ProcessName,
                                SectionNo = o.SectionNo,
                                Id = o.Id
							},
                         	DocumentManagementDocumentName = s1 == null || s1.DocumentName == null ? "" : s1.DocumentName.ToString()
						};

            var totalCount = await filteredDocumentProcesses.CountAsync();

            return new PagedResultDto<GetDocumentProcessForViewDto>(
                totalCount,
                await documentProcesses.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentProcessForViewDto> GetDocumentProcessForView(int id)
         {
            var documentProcess = await _documentProcessRepository.GetAsync(id);

            var output = new GetDocumentProcessForViewDto { DocumentProcess = ObjectMapper.Map<DocumentProcessDto>(documentProcess) };

		    if (output.DocumentProcess.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.DocumentProcess.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentProcesses_Edit)]
		 public async Task<GetDocumentProcessForEditOutput> GetDocumentProcessForEdit(EntityDto input)
         {
            var documentProcess = await _documentProcessRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentProcessForEditOutput {DocumentProcess = ObjectMapper.Map<CreateOrEditDocumentProcessDto>(documentProcess)};

		    if (output.DocumentProcess.DocumentManagementId != null)
            {
                var _lookupDocumentManagement = await _lookup_documentManagementRepository.FirstOrDefaultAsync((int)output.DocumentProcess.DocumentManagementId);
                output.DocumentManagementDocumentName = _lookupDocumentManagement?.DocumentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentProcessDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentProcesses_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentProcessDto input)
         {
            var documentProcess = ObjectMapper.Map<DocumentProcess>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentProcess.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentProcessRepository.InsertAsync(documentProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentProcesses_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentProcessDto input)
         {
            var documentProcess = await _documentProcessRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentProcess);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentProcesses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentProcessRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentProcessesToExcel(GetAllDocumentProcessesForExcelInput input)
         {
			
			var filteredDocumentProcesses = _documentProcessRepository.GetAll()
						.Include( e => e.DocumentManagementFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ProcessName.Contains(input.Filter) || e.SectionNo.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ProcessNameFilter),  e => e.ProcessName == input.ProcessNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SectionNoFilter),  e => e.SectionNo == input.SectionNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentManagementDocumentNameFilter), e => e.DocumentManagementFk != null && e.DocumentManagementFk.DocumentName == input.DocumentManagementDocumentNameFilter);

			var query = (from o in filteredDocumentProcesses
                         join o1 in _lookup_documentManagementRepository.GetAll() on o.DocumentManagementId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetDocumentProcessForViewDto() { 
							DocumentProcess = new DocumentProcessDto
							{
                                ProcessName = o.ProcessName,
                                SectionNo = o.SectionNo,
                                Id = o.Id
							},
                         	DocumentManagementDocumentName = s1 == null || s1.DocumentName == null ? "" : s1.DocumentName.ToString()
						 });


            var documentProcessListDtos = await query.ToListAsync();

            return _documentProcessesExcelExporter.ExportToFile(documentProcessListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_DocumentProcesses)]
			public async Task<List<DocumentProcessDocumentManagementLookupTableDto>> GetAllDocumentManagementForTableDropdown()
			{
				return await _lookup_documentManagementRepository.GetAll()
					.Select(documentManagement => new DocumentProcessDocumentManagementLookupTableDto
					{
						Id = documentManagement.Id,
						DisplayName = documentManagement == null || documentManagement.DocumentName == null ? "" : documentManagement.DocumentName.ToString()
					}).ToListAsync();
			}
							
    }
}