using GRC.InternalAudit;
					using System.Collections.Generic;
using Abp.Organizations;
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
using GRC.QMS.InternalAudit.Question;
using GRC.LookUps;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_AuditFindings)]
    public class AuditFindingsAppService : GRCAppServiceBase, IAuditFindingsAppService
    {
		 private readonly IRepository<AuditFinding> _auditFindingRepository;
		 private readonly IAuditFindingsExcelExporter _auditFindingsExcelExporter;
		 private readonly IRepository<ChecklistQuestion,int> _lookup_checklistQuestionRepository;
		 private readonly IRepository<OrganizationProcess,int> _lookup_organizationProcessRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;

		private readonly IRepository<AuditQuestion> _auditQuestionRepository;

		public AuditFindingsAppService(IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<AuditQuestion> auditQuestionRepository ,IRepository<AuditFinding> auditFindingRepository, IAuditFindingsExcelExporter auditFindingsExcelExporter , IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository, IRepository<OrganizationProcess, int> lookup_organizationProcessRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository) 
		  {
			_auditFindingRepository = auditFindingRepository;
			_auditFindingsExcelExporter = auditFindingsExcelExporter;
			_lookup_checklistQuestionRepository = lookup_checklistQuestionRepository;
		_lookup_organizationProcessRepository = lookup_organizationProcessRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
			_auditQuestionRepository = auditQuestionRepository;
			_ltAuditCriteriaRepository = ltAuditCriteriaRepository;
		  }

		 public async Task<PagedResultDto<GetAuditFindingForViewDto>> GetAll(GetAllAuditFindingsInput input)
         {

			var filteredAuditFindings = _auditFindingRepository.GetAll()
						.Include(e => e.ChecklistQuestionFk)
						.Include(e => e.OrganizationProcessFk)
						.Include(e => e.OrganizationUnitFk)
						.Include(e => e.LTAuditCriteriaFk)
						//		.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Requirement.Contains(input.Filter) || e.Finding.Contains(input.Filter) || e.Evidence.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						//		.WhereIf(input.MinStandardFilter != null, e => e.Standard >= input.MinStandardFilter)
						//		.WhereIf(input.MaxStandardFilter != null, e => e.Standard <= input.MaxStandardFilter)
						//		.WhereIf(!string.IsNullOrWhiteSpace(input.RequirementFilter),  e => e.Requirement == input.RequirementFilter)
						//		.WhereIf(!string.IsNullOrWhiteSpace(input.FindingFilter),  e => e.Finding == input.FindingFilter)
						//		.WhereIf(!string.IsNullOrWhiteSpace(input.EvidenceFilter),  e => e.Evidence == input.EvidenceFilter)
						//		.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						//		.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
						//		.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId == input.MinInternalAuditPlanIdFilter);
					//	.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
				//		.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistQuestionQuestionFilter), e => e.ChecklistQuestionFk != null && e.ChecklistQuestionFk.Question == input.ChecklistQuestionQuestionFilter)
						//.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationProcessOrganizationProcessNameFilter), e => e.OrganizationProcessFk != null && e.OrganizationProcessFk.OrganizationProcessName == input.OrganizationProcessOrganizationProcessNameFilter)
						//.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

			var pagedAndFilteredAuditFindings = filteredAuditFindings
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var auditFindings = from o in pagedAndFilteredAuditFindings
                         join o1 in _lookup_checklistQuestionRepository.GetAll() on o.ChecklistQuestionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationProcessRepository.GetAll() on o.OrganizationProcessId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()

								join o4 in _ltAuditCriteriaRepository.GetAll() on o.Standard equals o4.Id into j4
								from s4 in j4.DefaultIfEmpty()

								select new GetAuditFindingForViewDto() {
							AuditFinding = new AuditFindingDto
							{
                                Standard = o.Standard,
                                Requirement = o.Requirement,
                                Finding = o.Finding,
                                Evidence = o.Evidence,
                                FilePath = o.FilePath,
                                Classification = o.Classification,
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                Id = o.Id
							},
                         	ChecklistQuestionQuestion = s1 == null || s1.Question == null ? "" : s1.Question.ToString(),
                         	OrganizationProcessOrganizationProcessName = s2 == null || s2.OrganizationProcessName == null ? "" : s2.OrganizationProcessName.ToString(),
                         	OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString(),
							 AuditCriteriaName = s4 == null || s4.AuditCriteriaName == null ? "" : s4.AuditCriteriaName.ToString()

							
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

		    if (output.AuditFinding.OrganizationProcessId != null)
            {
                var _lookupOrganizationProcess = await _lookup_organizationProcessRepository.FirstOrDefaultAsync((int)output.AuditFinding.OrganizationProcessId);
                output.OrganizationProcessOrganizationProcessName = _lookupOrganizationProcess?.OrganizationProcessName?.ToString();
            }

		    if (output.AuditFinding.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.AuditFinding.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AuditFindings_Edit)]
		 public async Task<GetAuditFindingForEditOutput> GetAuditFindingForEdit(EntityDto input,bool Isview)
         {
			var auditFinding = new AuditFinding();
			if (Isview)
            {
				 auditFinding = (from a in _auditFindingRepository.GetAll()
									where a.ChecklistQuestionId == input.Id
									select a).FirstOrDefault();
			}
            else
            {
				 auditFinding = await _auditFindingRepository.FirstOrDefaultAsync(input.Id);

			}

			var output = new GetAuditFindingForEditOutput {AuditFinding = ObjectMapper.Map<CreateOrEditAuditFindingDto>(auditFinding)};

		    if (output.AuditFinding.ChecklistQuestionId != null)
            {
                var _lookupChecklistQuestion = await _lookup_checklistQuestionRepository.FirstOrDefaultAsync((int)output.AuditFinding.ChecklistQuestionId);
                output.ChecklistQuestionQuestion = _lookupChecklistQuestion?.Question?.ToString();
            }

		    if (output.AuditFinding.OrganizationProcessId != null)
            {
                var _lookupOrganizationProcess = await _lookup_organizationProcessRepository.FirstOrDefaultAsync((int)output.AuditFinding.OrganizationProcessId);
                output.OrganizationProcessOrganizationProcessName = _lookupOrganizationProcess?.OrganizationProcessName?.ToString();
            }

		    if (output.AuditFinding.OrganizationUnitId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.AuditFinding.OrganizationUnitId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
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
			var auditQuestion =  (from a in _auditQuestionRepository.GetAll()
											where a.QuestionId == input.ChecklistQuestionId
											select a).FirstOrDefault();
			if(input.isReportRefresh==1)
            {
				auditQuestion.FindingId = 2;
				auditQuestion.ReportFinding = true;

			}
			else if(input.isReportRefresh == 2)
            {
				auditQuestion.FindingId = 1;
				auditQuestion.ReportFinding = false;
			}
            else
            {
				auditQuestion.ReportFinding = true;

			}
			var auditFinding = ObjectMapper.Map<AuditFinding>(input);

			if(auditQuestion.OrganizationProessId!=null)
            {
				auditFinding.OrganizationProcessId = auditQuestion.OrganizationProessId;

			}
			if (AbpSession.TenantId != null)
			{
				auditFinding.TenantId = (int?) AbpSession.TenantId;
			}
			auditFinding.Status = (int?)Status.ModuleStatusNames.Finding.Open;

            await _auditFindingRepository.InsertAsync(auditFinding);
			await _auditQuestionRepository.UpdateAsync(auditQuestion);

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
			var data = (from a in _auditFindingRepository.GetAll()
						where a.ChecklistQuestionId == input.Id
						select a).FirstOrDefault();
			if (data != null)
			{
				await _auditFindingRepository.DeleteAsync(data.Id);

				var auditQuestion = (from a in _auditQuestionRepository.GetAll()
									 where a.QuestionId == data.ChecklistQuestionId
									 select a).FirstOrDefault();
				auditQuestion.FindingId = 1;
				auditQuestion.ReportFinding = false;

				await _auditQuestionRepository.UpdateAsync(auditQuestion);
			}
            else
            {
				await _auditFindingRepository.DeleteAsync(input.Id);

			}
		} 

		public async Task<FileDto> GetAuditFindingsToExcel(GetAllAuditFindingsForExcelInput input)
         {
			
			var filteredAuditFindings = _auditFindingRepository.GetAll()
						.Include( e => e.ChecklistQuestionFk)
						.Include( e => e.OrganizationProcessFk)
						.Include( e => e.OrganizationUnitFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Requirement.Contains(input.Filter) || e.Finding.Contains(input.Filter) || e.Evidence.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(input.MinStandardFilter != null, e => e.Standard >= input.MinStandardFilter)
						.WhereIf(input.MaxStandardFilter != null, e => e.Standard <= input.MaxStandardFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RequirementFilter),  e => e.Requirement == input.RequirementFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FindingFilter),  e => e.Finding == input.FindingFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EvidenceFilter),  e => e.Evidence == input.EvidenceFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
						.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
						.WhereIf(input.MinInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId >= input.MinInternalAuditPlanIdFilter)
						.WhereIf(input.MaxInternalAuditPlanIdFilter != null, e => e.InternalAuditPlanId <= input.MaxInternalAuditPlanIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistQuestionQuestionFilter), e => e.ChecklistQuestionFk != null && e.ChecklistQuestionFk.Question == input.ChecklistQuestionQuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationProcessOrganizationProcessNameFilter), e => e.OrganizationProcessFk != null && e.OrganizationProcessFk.OrganizationProcessName == input.OrganizationProcessOrganizationProcessNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.OrganizationUnitFk != null && e.OrganizationUnitFk.DisplayName == input.OrganizationUnitDisplayNameFilter);

			var query = (from o in filteredAuditFindings
                         join o1 in _lookup_checklistQuestionRepository.GetAll() on o.ChecklistQuestionId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_organizationProcessRepository.GetAll() on o.OrganizationProcessId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         select new GetAuditFindingForViewDto() { 
							AuditFinding = new AuditFindingDto
							{
                                Standard = o.Standard,
                                Requirement = o.Requirement,
                                Finding = o.Finding,
                                Evidence = o.Evidence,
                                FilePath = o.FilePath,
                                Classification = o.Classification,
                                InternalAuditPlanId = o.InternalAuditPlanId,
                                Id = o.Id
							},
                         	ChecklistQuestionQuestion = s1 == null || s1.Question == null ? "" : s1.Question.ToString(),
                         	OrganizationProcessOrganizationProcessName = s2 == null || s2.OrganizationProcessName == null ? "" : s2.OrganizationProcessName.ToString(),
                         	OrganizationUnitDisplayName = s3 == null || s3.DisplayName == null ? "" : s3.DisplayName.ToString()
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
			public async Task<List<AuditFindingOrganizationProcessLookupTableDto>> GetAllOrganizationProcessForTableDropdown()
			{
				return await _lookup_organizationProcessRepository.GetAll()
					.Select(organizationProcess => new AuditFindingOrganizationProcessLookupTableDto
					{
						Id = organizationProcess.Id,
						DisplayName = organizationProcess == null || organizationProcess.OrganizationProcessName == null ? "" : organizationProcess.OrganizationProcessName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_AuditFindings)]
			public async Task<List<AuditFindingOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new AuditFindingOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}
							
    }
}