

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
	[AbpAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsAppService : GRCAppServiceBase, IDocumentManagementsAppService
    {
		 private readonly IRepository<DocumentManagement> _documentManagementRepository;
		 private readonly IDocumentManagementsExcelExporter _documentManagementsExcelExporter;
		 

		  public DocumentManagementsAppService(IRepository<DocumentManagement> documentManagementRepository, IDocumentManagementsExcelExporter documentManagementsExcelExporter ) 
		  {
			_documentManagementRepository = documentManagementRepository;
			_documentManagementsExcelExporter = documentManagementsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetDocumentManagementForViewDto>> GetAll(GetAllDocumentManagementsInput input)
         {
			
			var filteredDocumentManagements = _documentManagementRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentName.Contains(input.Filter) || e.DocumentFreeStyle.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.RecordLocation.Contains(input.Filter))
						.WhereIf(input.MinDocumentTypeIdFilter != null, e => e.DocumentTypeId >= input.MinDocumentTypeIdFilter)
						.WhereIf(input.MaxDocumentTypeIdFilter != null, e => e.DocumentTypeId <= input.MaxDocumentTypeIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter),  e => e.DocumentName == input.DocumentNameFilter)
						.WhereIf(input.MinDocumentCategoryIdFilter != null, e => e.DocumentCategoryId >= input.MinDocumentCategoryIdFilter)
						.WhereIf(input.MaxDocumentCategoryIdFilter != null, e => e.DocumentCategoryId <= input.MaxDocumentCategoryIdFilter)
						.WhereIf(input.MinDepartmentIdFilter != null, e => e.DepartmentId >= input.MinDepartmentIdFilter)
						.WhereIf(input.MaxDepartmentIdFilter != null, e => e.DepartmentId <= input.MaxDepartmentIdFilter)
						.WhereIf(input.MinAuthorFilter != null, e => e.Author >= input.MinAuthorFilter)
						.WhereIf(input.MaxAuthorFilter != null, e => e.Author <= input.MaxAuthorFilter)
						.WhereIf(input.MinReviewerFilter != null, e => e.Reviewer >= input.MinReviewerFilter)
						.WhereIf(input.MaxReviewerFilter != null, e => e.Reviewer <= input.MaxReviewerFilter)
						.WhereIf(input.MinApproverFilter != null, e => e.Approver >= input.MinApproverFilter)
						.WhereIf(input.MaxApproverFilter != null, e => e.Approver <= input.MaxApproverFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentFreeStyleFilter),  e => e.DocumentFreeStyle == input.DocumentFreeStyleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RecordLocationFilter),  e => e.RecordLocation == input.RecordLocationFilter)
						.WhereIf(input.MinRetentionFilter != null, e => e.Retention >= input.MinRetentionFilter)
						.WhereIf(input.MaxRetentionFilter != null, e => e.Retention <= input.MaxRetentionFilter)
						.WhereIf(input.MinMediaTypeIdFilter != null, e => e.MediaTypeId >= input.MinMediaTypeIdFilter)
						.WhereIf(input.MaxMediaTypeIdFilter != null, e => e.MediaTypeId <= input.MaxMediaTypeIdFilter);

			var pagedAndFilteredDocumentManagements = filteredDocumentManagements
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentManagements = from o in pagedAndFilteredDocumentManagements
                         select new GetDocumentManagementForViewDto() {
							DocumentManagement = new DocumentManagementDto
							{
                                DocumentTypeId = o.DocumentTypeId,
                                DocumentName = o.DocumentName,
                                DocumentCategoryId = o.DocumentCategoryId,
                                DepartmentId = o.DepartmentId,
                                Author = o.Author,
                                Reviewer = o.Reviewer,
                                Approver = o.Approver,
                                DocumentFreeStyle = o.DocumentFreeStyle,
                                FilePath = o.FilePath,
                                RecordLocation = o.RecordLocation,
                                Retention = o.Retention,
                                MediaTypeId = o.MediaTypeId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredDocumentManagements.CountAsync();

            return new PagedResultDto<GetDocumentManagementForViewDto>(
                totalCount,
                await documentManagements.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentManagementForViewDto> GetDocumentManagementForView(int id)
         {
            var documentManagement = await _documentManagementRepository.GetAsync(id);

            var output = new GetDocumentManagementForViewDto { DocumentManagement = ObjectMapper.Map<DocumentManagementDto>(documentManagement) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Edit)]
		 public async Task<GetDocumentManagementForEditOutput> GetDocumentManagementForEdit(EntityDto input)
         {
            var documentManagement = await _documentManagementRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentManagementForEditOutput {DocumentManagement = ObjectMapper.Map<CreateOrEditDocumentManagementDto>(documentManagement)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentManagementDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentManagementDto input)
         {
            var documentManagement = ObjectMapper.Map<DocumentManagement>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentManagement.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentManagementRepository.InsertAsync(documentManagement);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentManagementDto input)
         {
            var documentManagement = await _documentManagementRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentManagement);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentManagements_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentManagementRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentManagementsToExcel(GetAllDocumentManagementsForExcelInput input)
         {
			
			var filteredDocumentManagements = _documentManagementRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentName.Contains(input.Filter) || e.DocumentFreeStyle.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.RecordLocation.Contains(input.Filter))
						.WhereIf(input.MinDocumentTypeIdFilter != null, e => e.DocumentTypeId >= input.MinDocumentTypeIdFilter)
						.WhereIf(input.MaxDocumentTypeIdFilter != null, e => e.DocumentTypeId <= input.MaxDocumentTypeIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentNameFilter),  e => e.DocumentName == input.DocumentNameFilter)
						.WhereIf(input.MinDocumentCategoryIdFilter != null, e => e.DocumentCategoryId >= input.MinDocumentCategoryIdFilter)
						.WhereIf(input.MaxDocumentCategoryIdFilter != null, e => e.DocumentCategoryId <= input.MaxDocumentCategoryIdFilter)
						.WhereIf(input.MinDepartmentIdFilter != null, e => e.DepartmentId >= input.MinDepartmentIdFilter)
						.WhereIf(input.MaxDepartmentIdFilter != null, e => e.DepartmentId <= input.MaxDepartmentIdFilter)
						.WhereIf(input.MinAuthorFilter != null, e => e.Author >= input.MinAuthorFilter)
						.WhereIf(input.MaxAuthorFilter != null, e => e.Author <= input.MaxAuthorFilter)
						.WhereIf(input.MinReviewerFilter != null, e => e.Reviewer >= input.MinReviewerFilter)
						.WhereIf(input.MaxReviewerFilter != null, e => e.Reviewer <= input.MaxReviewerFilter)
						.WhereIf(input.MinApproverFilter != null, e => e.Approver >= input.MinApproverFilter)
						.WhereIf(input.MaxApproverFilter != null, e => e.Approver <= input.MaxApproverFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentFreeStyleFilter),  e => e.DocumentFreeStyle == input.DocumentFreeStyleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RecordLocationFilter),  e => e.RecordLocation == input.RecordLocationFilter)
						.WhereIf(input.MinRetentionFilter != null, e => e.Retention >= input.MinRetentionFilter)
						.WhereIf(input.MaxRetentionFilter != null, e => e.Retention <= input.MaxRetentionFilter)
						.WhereIf(input.MinMediaTypeIdFilter != null, e => e.MediaTypeId >= input.MinMediaTypeIdFilter)
						.WhereIf(input.MaxMediaTypeIdFilter != null, e => e.MediaTypeId <= input.MaxMediaTypeIdFilter);

			var query = (from o in filteredDocumentManagements
                         select new GetDocumentManagementForViewDto() { 
							DocumentManagement = new DocumentManagementDto
							{
                                DocumentTypeId = o.DocumentTypeId,
                                DocumentName = o.DocumentName,
                                DocumentCategoryId = o.DocumentCategoryId,
                                DepartmentId = o.DepartmentId,
                                Author = o.Author,
                                Reviewer = o.Reviewer,
                                Approver = o.Approver,
                                DocumentFreeStyle = o.DocumentFreeStyle,
                                FilePath = o.FilePath,
                                RecordLocation = o.RecordLocation,
                                Retention = o.Retention,
                                MediaTypeId = o.MediaTypeId,
                                Id = o.Id
							}
						 });


            var documentManagementListDtos = await query.ToListAsync();

            return _documentManagementsExcelExporter.ExportToFile(documentManagementListDtos);
         }


    }
}