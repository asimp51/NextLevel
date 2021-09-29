using GRC.InternalAudit;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_AuditFindings)]
    public class AuditFindingsAppService : GRCAppServiceBase, IAuditFindingsAppService
    {
		 private readonly IRepository<AuditFinding> _auditFindingRepository;
		 private readonly IAuditFindingsExcelExporter _auditFindingsExcelExporter;
		 private readonly IRepository<ChecklistQuestion,int> _lookup_checklistQuestionRepository;
		 private readonly IRepository<InternalAuditSchedule,int> _lookup_internalAuditScheduleRepository;
		 

		  public AuditFindingsAppService(IRepository<AuditFinding> auditFindingRepository, IAuditFindingsExcelExporter auditFindingsExcelExporter , IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository, IRepository<InternalAuditSchedule, int> lookup_internalAuditScheduleRepository) 
		  {
			_auditFindingRepository = auditFindingRepository;
			_auditFindingsExcelExporter = auditFindingsExcelExporter;
			_lookup_checklistQuestionRepository = lookup_checklistQuestionRepository;
		_lookup_internalAuditScheduleRepository = lookup_internalAuditScheduleRepository;
		
		  }

		 public async Task<PagedResultDto<GetAuditFindingForViewDto>> GetAll(GetAllAuditFindingsInput input)
         {
			
			var filteredAuditFindings = _auditFindingRepository.GetAll()
						.Include( e => e.ChecklistQuestionFk)
						.Include( e => e.InternalAuditScheduleFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Standard.Contains(input.Filter) || e.Requirement.Contains(input.Filter) || e.Finding.Contains(input.Filter) || e.Evidence.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.StandardFilter),  e => e.Standard == input.StandardFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RequirementFilter),  e => e.Requirement == input.RequirementFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FindingFilter),  e => e.Finding == input.FindingFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EvidenceFilter),  e => e.Evidence == input.EvidenceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
						.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistQuestionQuestionFilter), e => e.ChecklistQuestionFk != null && e.ChecklistQuestionFk.Question == input.ChecklistQuestionQuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditScheduleAuditPurposeFilter), e => e.InternalAuditScheduleFk != null && e.InternalAuditScheduleFk.AuditPurpose == input.InternalAuditScheduleAuditPurposeFilter);

			var pagedAndFilteredAuditFindings = filteredAuditFindings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var auditFindings = from o in pagedAndFilteredAuditFindings
                         join o1 in _lookup_checklistQuestionRepository.GetAll() on o.ChecklistQuestionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAuditFindingForViewDto() {
							AuditFinding = new AuditFindingDto
							{
                                Standard = o.Standard,
                                Requirement = o.Requirement,
                                Finding = o.Finding,
                                Evidence = o.Evidence,
                                FilePath = o.FilePath,
                                Classification = o.Classification,
                                Id = o.Id
							},
                         	ChecklistQuestionQuestion = s1 == null || s1.Question == null ? "" : s1.Question.ToString(),
                         	InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString()
						};

            var totalCount = await filteredAuditFindings.CountAsync();

            return new PagedResultDto<GetAuditFindingForViewDto>(
                totalCount,
                await auditFindings.ToListAsync()
            );
         }
		 
		 public async Task<GetAuditFindingForViewDto> GetAuditFindingForView(int id)
         {
            var auditFinding = await _auditFindingRepository.GetAsync(id);

            var output = new GetAuditFindingForViewDto { AuditFinding = ObjectMapper.Map<AuditFindingDto>(auditFinding) };

		    if (output.AuditFinding.ChecklistQuestionId != null)
            {
                var _lookupChecklistQuestion = await _lookup_checklistQuestionRepository.FirstOrDefaultAsync((int)output.AuditFinding.ChecklistQuestionId);
                output.ChecklistQuestionQuestion = _lookupChecklistQuestion?.Question?.ToString();
            }

		    if (output.AuditFinding.InternalAuditScheduleId != null)
            {
                var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.AuditFinding.InternalAuditScheduleId);
                output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AuditPurpose?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AuditFindings_Edit)]
		 public async Task<GetAuditFindingForEditOutput> GetAuditFindingForEdit(EntityDto input)
         {
            var auditFinding = await _auditFindingRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAuditFindingForEditOutput {AuditFinding = ObjectMapper.Map<CreateOrEditAuditFindingDto>(auditFinding)};

		    if (output.AuditFinding.ChecklistQuestionId != null)
            {
                var _lookupChecklistQuestion = await _lookup_checklistQuestionRepository.FirstOrDefaultAsync((int)output.AuditFinding.ChecklistQuestionId);
                output.ChecklistQuestionQuestion = _lookupChecklistQuestion?.Question?.ToString();
            }

		    if (output.AuditFinding.InternalAuditScheduleId != null)
            {
                var _lookupInternalAuditSchedule = await _lookup_internalAuditScheduleRepository.FirstOrDefaultAsync((int)output.AuditFinding.InternalAuditScheduleId);
                output.InternalAuditScheduleAuditPurpose = _lookupInternalAuditSchedule?.AuditPurpose?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditAuditFindingDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_AuditFindings_Create)]
		 protected virtual async Task Create(CreateOrEditAuditFindingDto input)
         {
            var auditFinding = ObjectMapper.Map<AuditFinding>(input);

			
			if (AbpSession.TenantId != null)
			{
				auditFinding.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _auditFindingRepository.InsertAsync(auditFinding);
         }

		 [AbpAuthorize(AppPermissions.Pages_AuditFindings_Edit)]
		 protected virtual async Task Update(CreateOrEditAuditFindingDto input)
         {
            var auditFinding = await _auditFindingRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, auditFinding);
         }

		 [AbpAuthorize(AppPermissions.Pages_AuditFindings_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _auditFindingRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAuditFindingsToExcel(GetAllAuditFindingsForExcelInput input)
         {
			
			var filteredAuditFindings = _auditFindingRepository.GetAll()
						.Include( e => e.ChecklistQuestionFk)
						.Include( e => e.InternalAuditScheduleFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Standard.Contains(input.Filter) || e.Requirement.Contains(input.Filter) || e.Finding.Contains(input.Filter) || e.Evidence.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.StandardFilter),  e => e.Standard == input.StandardFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RequirementFilter),  e => e.Requirement == input.RequirementFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FindingFilter),  e => e.Finding == input.FindingFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EvidenceFilter),  e => e.Evidence == input.EvidenceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
						.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistQuestionQuestionFilter), e => e.ChecklistQuestionFk != null && e.ChecklistQuestionFk.Question == input.ChecklistQuestionQuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.InternalAuditScheduleAuditPurposeFilter), e => e.InternalAuditScheduleFk != null && e.InternalAuditScheduleFk.AuditPurpose == input.InternalAuditScheduleAuditPurposeFilter);

			var query = (from o in filteredAuditFindings
                         join o1 in _lookup_checklistQuestionRepository.GetAll() on o.ChecklistQuestionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_internalAuditScheduleRepository.GetAll() on o.InternalAuditScheduleId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetAuditFindingForViewDto() { 
							AuditFinding = new AuditFindingDto
							{
                                Standard = o.Standard,
                                Requirement = o.Requirement,
                                Finding = o.Finding,
                                Evidence = o.Evidence,
                                FilePath = o.FilePath,
                                Classification = o.Classification,
                                Id = o.Id
							},
                         	ChecklistQuestionQuestion = s1 == null || s1.Question == null ? "" : s1.Question.ToString(),
                         	InternalAuditScheduleAuditPurpose = s2 == null || s2.AuditPurpose == null ? "" : s2.AuditPurpose.ToString()
						 });


            var auditFindingListDtos = await query.ToListAsync();

            return _auditFindingsExcelExporter.ExportToFile(auditFindingListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_AuditFindings)]
			public async Task<List<AuditFindingChecklistQuestionLookupTableDto>> GetAllChecklistQuestionForTableDropdown()
			{
				return await _lookup_checklistQuestionRepository.GetAll()
					.Select(checklistQuestion => new AuditFindingChecklistQuestionLookupTableDto
					{
						Id = checklistQuestion.Id,
						DisplayName = checklistQuestion == null || checklistQuestion.Question == null ? "" : checklistQuestion.Question.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_AuditFindings)]
			public async Task<List<AuditFindingInternalAuditScheduleLookupTableDto>> GetAllInternalAuditScheduleForTableDropdown()
			{
				return await _lookup_internalAuditScheduleRepository.GetAll()
					.Select(internalAuditSchedule => new AuditFindingInternalAuditScheduleLookupTableDto
					{
						Id = internalAuditSchedule.Id,
						DisplayName = internalAuditSchedule == null || internalAuditSchedule.AuditPurpose == null ? "" : internalAuditSchedule.AuditPurpose.ToString()
					}).ToListAsync();
			}
							
    }
}