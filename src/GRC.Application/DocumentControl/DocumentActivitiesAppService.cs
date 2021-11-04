using GRC.DocumentControl;
					using System.Collections.Generic;
using GRC.LookUps;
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
	[AbpAuthorize(AppPermissions.Pages_DocumentActivities)]
    public class DocumentActivitiesAppService : GRCAppServiceBase, IDocumentActivitiesAppService
    {
		 private readonly IRepository<DocumentActivity> _documentActivityRepository;
		 private readonly IDocumentActivitiesExcelExporter _documentActivitiesExcelExporter;
		 private readonly IRepository<DocumentProcess,int> _lookup_documentProcessRepository;
		 private readonly IRepository<LTDesignation,int> _lookup_ltDesignationRepository;
		 

		  public DocumentActivitiesAppService(IRepository<DocumentActivity> documentActivityRepository, IDocumentActivitiesExcelExporter documentActivitiesExcelExporter , IRepository<DocumentProcess, int> lookup_documentProcessRepository, IRepository<LTDesignation, int> lookup_ltDesignationRepository) 
		  {
			_documentActivityRepository = documentActivityRepository;
			_documentActivitiesExcelExporter = documentActivitiesExcelExporter;
			_lookup_documentProcessRepository = lookup_documentProcessRepository;
		_lookup_ltDesignationRepository = lookup_ltDesignationRepository;
		
		  }

		 public async Task<PagedResultDto<GetDocumentActivityForViewDto>> GetAll(GetAllDocumentActivitiesInput input)
         {
			
			var filteredDocumentActivities = _documentActivityRepository.GetAll()
						.Include( e => e.DocumentProcessFk)
						.Include( e => e.DesignationFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Activity.Contains(input.Filter) || e.ResponsibilityName.Contains(input.Filter) || e.Records.Contains(input.Filter) || e.Controls.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.SubSectionNo.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActivityFilter),  e => e.Activity == input.ActivityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResponsibilityNameFilter),  e => e.ResponsibilityName == input.ResponsibilityNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RecordsFilter),  e => e.Records == input.RecordsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ControlsFilter),  e => e.Controls == input.ControlsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SubSectionNoFilter),  e => e.SubSectionNo == input.SubSectionNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentProcessProcessNameFilter), e => e.DocumentProcessFk != null && e.DocumentProcessFk.ProcessName == input.DocumentProcessProcessNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.DesignationFk != null && e.DesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter);

			var pagedAndFilteredDocumentActivities = filteredDocumentActivities
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var documentActivities = from o in pagedAndFilteredDocumentActivities
                         join o1 in _lookup_documentProcessRepository.GetAll() on o.DocumentProcessId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_ltDesignationRepository.GetAll() on o.DesignationId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetDocumentActivityForViewDto() {
							DocumentActivity = new DocumentActivityDto
							{
                                Activity = o.Activity,
                                ResponsibilityName = o.ResponsibilityName,
                                Records = o.Records,
                                Controls = o.Controls,
                                FilePath = o.FilePath,
                                SubSectionNo = o.SubSectionNo,
                                Id = o.Id
							},
                         	DocumentProcessProcessName = s1 == null || s1.ProcessName == null ? "" : s1.ProcessName.ToString(),
                         	LTDesignationDesignationTitle = s2 == null || s2.DesignationTitle == null ? "" : s2.DesignationTitle.ToString()
						};

            var totalCount = await filteredDocumentActivities.CountAsync();

            return new PagedResultDto<GetDocumentActivityForViewDto>(
                totalCount,
                await documentActivities.ToListAsync()
            );
         }
		 
		 public async Task<GetDocumentActivityForViewDto> GetDocumentActivityForView(int id)
         {
            var documentActivity = await _documentActivityRepository.GetAsync(id);

            var output = new GetDocumentActivityForViewDto { DocumentActivity = ObjectMapper.Map<DocumentActivityDto>(documentActivity) };

		    if (output.DocumentActivity.DocumentProcessId != null)
            {
                var _lookupDocumentProcess = await _lookup_documentProcessRepository.FirstOrDefaultAsync((int)output.DocumentActivity.DocumentProcessId);
                output.DocumentProcessProcessName = _lookupDocumentProcess?.ProcessName?.ToString();
            }

		    if (output.DocumentActivity.DesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.DocumentActivity.DesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_DocumentActivities_Edit)]
		 public async Task<GetDocumentActivityForEditOutput> GetDocumentActivityForEdit(EntityDto input)
         {
            var documentActivity = await _documentActivityRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetDocumentActivityForEditOutput {DocumentActivity = ObjectMapper.Map<CreateOrEditDocumentActivityDto>(documentActivity)};

		    if (output.DocumentActivity.DocumentProcessId != null)
            {
                var _lookupDocumentProcess = await _lookup_documentProcessRepository.FirstOrDefaultAsync((int)output.DocumentActivity.DocumentProcessId);
                output.DocumentProcessProcessName = _lookupDocumentProcess?.ProcessName?.ToString();
            }

		    if (output.DocumentActivity.DesignationId != null)
            {
                var _lookupLTDesignation = await _lookup_ltDesignationRepository.FirstOrDefaultAsync((int)output.DocumentActivity.DesignationId);
                output.LTDesignationDesignationTitle = _lookupLTDesignation?.DesignationTitle?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditDocumentActivityDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentActivities_Create)]
		 protected virtual async Task Create(CreateOrEditDocumentActivityDto input)
         {
            var documentActivity = ObjectMapper.Map<DocumentActivity>(input);

			
			if (AbpSession.TenantId != null)
			{
				documentActivity.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _documentActivityRepository.InsertAsync(documentActivity);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentActivities_Edit)]
		 protected virtual async Task Update(CreateOrEditDocumentActivityDto input)
         {
            var documentActivity = await _documentActivityRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, documentActivity);
         }

		 [AbpAuthorize(AppPermissions.Pages_DocumentActivities_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _documentActivityRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetDocumentActivitiesToExcel(GetAllDocumentActivitiesForExcelInput input)
         {
			
			var filteredDocumentActivities = _documentActivityRepository.GetAll()
						.Include( e => e.DocumentProcessFk)
						.Include( e => e.DesignationFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Activity.Contains(input.Filter) || e.ResponsibilityName.Contains(input.Filter) || e.Records.Contains(input.Filter) || e.Controls.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.SubSectionNo.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActivityFilter),  e => e.Activity == input.ActivityFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResponsibilityNameFilter),  e => e.ResponsibilityName == input.ResponsibilityNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RecordsFilter),  e => e.Records == input.RecordsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ControlsFilter),  e => e.Controls == input.ControlsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.SubSectionNoFilter),  e => e.SubSectionNo == input.SubSectionNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentProcessProcessNameFilter), e => e.DocumentProcessFk != null && e.DocumentProcessFk.ProcessName == input.DocumentProcessProcessNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LTDesignationDesignationTitleFilter), e => e.DesignationFk != null && e.DesignationFk.DesignationTitle == input.LTDesignationDesignationTitleFilter);

			var query = (from o in filteredDocumentActivities
                         join o1 in _lookup_documentProcessRepository.GetAll() on o.DocumentProcessId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_ltDesignationRepository.GetAll() on o.DesignationId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetDocumentActivityForViewDto() { 
							DocumentActivity = new DocumentActivityDto
							{
                                Activity = o.Activity,
                                ResponsibilityName = o.ResponsibilityName,
                                Records = o.Records,
                                Controls = o.Controls,
                                FilePath = o.FilePath,
                                SubSectionNo = o.SubSectionNo,
                                Id = o.Id
							},
                         	DocumentProcessProcessName = s1 == null || s1.ProcessName == null ? "" : s1.ProcessName.ToString(),
                         	LTDesignationDesignationTitle = s2 == null || s2.DesignationTitle == null ? "" : s2.DesignationTitle.ToString()
						 });


            var documentActivityListDtos = await query.ToListAsync();

            return _documentActivitiesExcelExporter.ExportToFile(documentActivityListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_DocumentActivities)]
			public async Task<List<DocumentActivityDocumentProcessLookupTableDto>> GetAllDocumentProcessForTableDropdown()
			{
				return await _lookup_documentProcessRepository.GetAll()
					.Select(documentProcess => new DocumentActivityDocumentProcessLookupTableDto
					{
						Id = documentProcess.Id,
						DisplayName = documentProcess == null || documentProcess.ProcessName == null ? "" : documentProcess.ProcessName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_DocumentActivities)]
			public async Task<List<DocumentActivityLTDesignationLookupTableDto>> GetAllLTDesignationForTableDropdown()
			{
				return await _lookup_ltDesignationRepository.GetAll()
					.Select(ltDesignation => new DocumentActivityLTDesignationLookupTableDto
					{
						Id = ltDesignation.Id,
						DisplayName = ltDesignation == null || ltDesignation.DesignationTitle == null ? "" : ltDesignation.DesignationTitle.ToString()
					}).ToListAsync();
			}
							
    }
}