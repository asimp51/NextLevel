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
using GRC.Inspection;
using Abp.Timing;
using GRC.Inspection.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;
using GRC.QMS.App.InternalAudit;
using Newtonsoft.Json;
using Abp.UI;

namespace GRC.InternalAudit
{
    public class AuditFindingsAppService : GRCAppServiceBase, IAuditFindingsAppService
    {
		 private readonly IRepository<AuditFinding> _auditFindingRepository;
		 private readonly IAuditFindingsExcelExporter _auditFindingsExcelExporter;
		 private readonly IRepository<ChecklistQuestion,int> _lookup_checklistQuestionRepository;
		 private readonly IRepository<OrganizationProcess,int> _lookup_organizationProcessRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IBlobMethods _blobMethods;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;

		public AuditFindingsAppService(IBlobMethods blobMethods,IRepository<LTAuditCriteria> ltAuditCriteriaRepository,IRepository<AuditQuestion> auditQuestionRepository ,IRepository<AuditFinding> auditFindingRepository, IAuditFindingsExcelExporter auditFindingsExcelExporter , IRepository<ChecklistQuestion, int> lookup_checklistQuestionRepository, IRepository<OrganizationProcess, int> lookup_organizationProcessRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository)
		  {
			_auditFindingRepository = auditFindingRepository;
			_auditFindingsExcelExporter = auditFindingsExcelExporter;
			_lookup_checklistQuestionRepository = lookup_checklistQuestionRepository;
		_lookup_organizationProcessRepository = lookup_organizationProcessRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
			_auditQuestionRepository = auditQuestionRepository;
			_ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _blobMethods = blobMethods;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;

          }

		 public async Task<PagedResultDto<GetAuditFindingForViewDto>> GetAll(GetAllAuditFindingsInput input)
         {
            List<GetAuditFindingForViewDto> allFindings = new List<GetAuditFindingForViewDto>();
            int totalCount = 0;

            // Check if this is a JSON-based checklist
            var planChecklist = input.MinInternalAuditPlanIdFilter != null
                ? await _internalAuditPlanChecklistRepository.GetAll()
                    .FirstOrDefaultAsync(x => x.InternalAuditPlanId == input.MinInternalAuditPlanIdFilter)
                : null;

            bool hasJsonData = planChecklist != null && !string.IsNullOrWhiteSpace(planChecklist.JsonData);

            // Get JSON-based findings if available
            bool jsonFindingsLoaded = false;
            if (hasJsonData)
            {
                try
                {
                    var jsonFindings = await GetFindingsFromJson(planChecklist, input.MinInternalAuditPlanIdFilter.Value);
                    allFindings.AddRange(jsonFindings);
                    jsonFindingsLoaded = true; // Successfully loaded from JSON
                }
                catch
                {
                    // If JSON parsing fails, continue to database findings
                    jsonFindingsLoaded = false;
                }
            }

            // Get database-based findings ONLY if this is NOT a JSON-based checklist
            // For JSON-based checklists, all findings are in the JSON, not in the database
            if (!jsonFindingsLoaded)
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

            var queryResult = (from o in pagedAndFilteredAuditFindings
                               join o1 in _lookup_checklistQuestionRepository.GetAll() on o.ChecklistQuestionId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()
                               join o2 in _lookup_organizationProcessRepository.GetAll() on o.OrganizationProcessId equals o2.Id into j2
                               from s2 in j2.DefaultIfEmpty()
                               join o3 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o3.Id into j3
                               from s3 in j3.DefaultIfEmpty()
                               join o4 in _ltAuditCriteriaRepository.GetAll() on o.Standard equals o4.Id into j4
                               from s4 in j4.DefaultIfEmpty()
                               select new
                               {
                                   o,
                                   s1,
                                   s2,
                                   s3,
                                   s4
                               }).ToList();

            // Create a list of tasks to fetch files asynchronously
            var tasks = queryResult.Select(async x => new GetAuditFindingForViewDto
            {
                AuditFinding = new AuditFindingDto
                {
                    Standard = x.o.Standard,
                    Requirement = x.o.Requirement,
                    Finding = x.o.Finding,
                    Evidence = x.o.Evidence,
                    FilePath = x.o.FilePath,
                    Classification = x.o.Classification,
                    InternalAuditPlanId = x.o.InternalAuditPlanId,
                    Id = x.o.Id
                },
                ChecklistQuestionQuestion = x.s1?.Question ?? "",
                OrganizationProcessOrganizationProcessName = x.s2?.OrganizationProcessName ?? "",
                OrganizationUnitDisplayName = x.s3?.DisplayName ?? "",
                AuditCriteriaName = x.s4?.AuditCriteriaName ?? "",
            //    MyFiles = await GetFilesInSubfolder("AuditPlan/" + x.o.InternalAuditPlanId + "/" + x.o.ChecklistQuestionId)
            }).ToList();

            // Wait for all tasks to complete and gather results
            var dbFindings = await Task.WhenAll(tasks);
            allFindings.AddRange(dbFindings);
            } // End of if (!jsonFindingsLoaded)

            // Calculate total count
            totalCount = allFindings.Count;

            // Apply pagination manually to results
            var pagedFindings = allFindings
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToList();

            return new PagedResultDto<GetAuditFindingForViewDto>(
                totalCount,
                pagedFindings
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
		 
		 public async Task<GetAuditFindingForEditOutput> GetAuditFindingForEdit(EntityDto input,int? planId, bool Isview)
         {
			AuditFinding auditFinding = null;
			if (Isview)
            {
				 auditFinding = (from a in _auditFindingRepository.GetAll()
									where a.ChecklistQuestionId == input.Id && a.InternalAuditPlanId== planId
                                 select a).FirstOrDefault();
			}
            else
            {
				 auditFinding = await _auditFindingRepository.FirstOrDefaultAsync(input.Id);
			}

			// ✅ Handle case where no finding exists (reportFinding=true but finding was never saved)
			if (auditFinding == null)
			{
				// Return empty finding DTO for creating new finding
				return new GetAuditFindingForEditOutput
				{
					AuditFinding = new CreateOrEditAuditFindingDto
					{
						InternalAuditPlanId = planId,
						ChecklistQuestionId = input.Id,
						Classification = 2 // Default to Non-Compliant
					}
				};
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

			output.MyFiles = await GetFilesInSubfolder("AuditPlan/" + output.AuditFinding.InternalAuditPlanId + "/" + output.AuditFinding.ChecklistQuestionId);


			return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditAuditFindingDto input, string questionGuid = null)
         {
            // Check if this is a JSON-based checklist
            var isJsonBased = await IsJsonBasedChecklist(input.InternalAuditPlanId);

            if (isJsonBased)
            {
                // Route to JSON-based finding save
                if (string.IsNullOrEmpty(questionGuid))
                {
                    throw new UserFriendlyException("QuestionGuid is required for JSON-based findings");
                }
                return await CreateOrEditJsonBasedFinding(input, questionGuid);
            }
            else
            {
                // Route to database-based finding save (existing logic)
                if(input.Id == null){
                    return await Create(input);
                }
                else{
                    return await Update(input);
                }
            }
         }

		 protected virtual async Task<object> Create(CreateOrEditAuditFindingDto input)
         {
            if(input.OrganizationProcessId==null)
            {
                var auditQuestion = (from a in _auditQuestionRepository.GetAll()
                                     where a.QuestionId == input.ChecklistQuestionId 
                                     && a.InternalAuditPlanChecklistId == input.InternalAuditChecklistId
                                     select a).FirstOrDefault();
                if (input.isReportRefresh == 1)
                {
                    auditQuestion.FindingId = 2;
                    auditQuestion.ReportFinding = true;

                }
                else if (input.isReportRefresh == 2)
                {
                    auditQuestion.FindingId = 1;
                    auditQuestion.ReportFinding = false;
                }
                else
                {
                    auditQuestion.ReportFinding = true;

                }
                var auditFinding = ObjectMapper.Map<AuditFinding>(input);

                if (auditQuestion.OrganizationProessId != null)
                {
                    auditFinding.OrganizationProcessId = auditQuestion.OrganizationProessId;

                }
                if (AbpSession.TenantId != null)
                {
                    auditFinding.TenantId = (int?)AbpSession.TenantId;
                }
                auditFinding.Status = (int?)Status.ModuleStatusNames.Finding.Open;

                await _auditFindingRepository.InsertAsync(auditFinding);
                await _auditQuestionRepository.UpdateAsync(auditQuestion);
                return auditFinding;

            }
            else
            {
                var auditQuestion = (from a in _auditQuestionRepository.GetAll()
                                     where a.QuestionId == input.ChecklistQuestionId 
                                     && a.InternalAuditPlanChecklistId == input.InternalAuditChecklistId
                                     && a.OrganizationProessId == input.OrganizationProcessId
                                     select a).FirstOrDefault();
                if (input.isReportRefresh == 1)
                {
                    auditQuestion.FindingId = 2;
                    auditQuestion.ReportFinding = true;

                }
                else if (input.isReportRefresh == 2)
                {
                    auditQuestion.FindingId = 1;
                    auditQuestion.ReportFinding = false;
                }
                else
                {
                    auditQuestion.ReportFinding = true;

                }
                var auditFinding = ObjectMapper.Map<AuditFinding>(input);

                if (auditQuestion.OrganizationProessId != null)
                {
                    auditFinding.OrganizationProcessId = auditQuestion.OrganizationProessId;

                }
                if (AbpSession.TenantId != null)
                {
                    auditFinding.TenantId = (int?)AbpSession.TenantId;
                }
                auditFinding.Status = (int?)Status.ModuleStatusNames.Finding.Open;

                await _auditFindingRepository.InsertAsync(auditFinding);
                await _auditQuestionRepository.UpdateAsync(auditQuestion);
                return auditFinding;
            }
            


        }

        protected virtual async Task<object> Update(CreateOrEditAuditFindingDto input)
         {
            var auditFinding = await _auditFindingRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, auditFinding);

            return auditFinding;

        }

        // ========================================================================
        // JSON-BASED FINDING SUPPORT - Added for Option 2 implementation
        // ========================================================================

        /// <summary>
        /// Check if a checklist is JSON-based (stores findings in JsonData) or database-based
        /// Accepts either checklistId or planId to find the checklist
        /// </summary>
        public virtual async Task<bool> IsJsonBasedChecklist(int? planId)
        {
            if (!planId.HasValue || planId.Value <= 0)
            {
                return false;
            }

            var checklist = await _internalAuditPlanChecklistRepository
                .FirstOrDefaultAsync(c => c.InternalAuditPlanId == planId.Value);

            if (checklist == null)
            {
                return false;
            }

            // If JsonData field is populated, it's JSON-based
            return !string.IsNullOrWhiteSpace(checklist.JsonData);
        }

        /// <summary>
        /// Load finding from JSON checklist for viewing/editing
        /// Uses QuestionGuid for JSON-based lookups
        /// Supports both clause-based (Type 1) and process-based (Type 2) checklists
        /// </summary>
        public virtual async Task<GetAuditFindingForEditOutput> GetJsonBasedFindingForEdit(
            string questionGuid,
            int? planId,
            int? checklistId)
        {
            // Step 1: Load checklist from database - try by checklistId first, then by planId
            InternalAuditPlanChecklist checklist = null;

            if (checklistId.HasValue && checklistId.Value > 0)
            {
                checklist = await _internalAuditPlanChecklistRepository
                    .FirstOrDefaultAsync(c => c.Id == checklistId.Value);
            }
            else if (planId.HasValue && planId.Value > 0)
            {
                checklist = await _internalAuditPlanChecklistRepository
                    .FirstOrDefaultAsync(c => c.InternalAuditPlanId == planId.Value);
            }

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                throw new UserFriendlyException("Checklist not found or not JSON-based");
            }

            // Step 2: Find the question with this QuestionGuid based on checklist type
            AuditFindingDataDto findingData = null;
            QuesDto foundQuestion = null;

            // Type 1 = Clause-based (List<MastersDto>), Type 2 = Process-based (List<OrganizationPDto>)
            if (checklist.Type == 1)
            {
                // Clause-based: Deserialize as List<MastersDto>
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);

                foreach (var master in masters)
                {
                    if (master.Clauses == null) continue;

                    foreach (var clause in master.Clauses)
                    {
                        if (clause.Questions == null) continue;

                        foreach (var question in clause.Questions)
                        {
                            // ✅ Compare by QuestionGuid
                            if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                                question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                            {
                                // Found the question!
                                foundQuestion = question;
                                findingData = question.Finding; // May be null for old data with reportFinding=true but no finding
                                break;
                            }
                        }
                        if (foundQuestion != null) break; // ✅ Break when question found (not when finding found)
                    }
                    if (foundQuestion != null) break; // ✅ Break when question found (not when finding found)
                }
            }
            else if (checklist.Type == 2)
            {
                // Process-based: Deserialize as List<OrganizationPDto>
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);

                foreach (var dept in departments)
                {
                    if (dept.Processes == null) continue;

                    foreach (var process in dept.Processes)
                    {
                        if (dept.Processes == null) continue;

                        foreach (var question in process.Questions)
                        {
                            // ✅ Compare by QuestionGuid
                            if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                                question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                            {
                                // Found the question!
                                foundQuestion = question;
                                findingData = question.Finding; // May be null for old data with reportFinding=true but no finding
                                break;
                            }
                        }
                        if (foundQuestion != null) break; // ✅ Break when question found (not when finding found)
                    }
                    if (foundQuestion != null) break; // ✅ Break when question found (not when finding found)
                }
            }
            else
            {
                throw new UserFriendlyException("Unknown checklist type: " + checklist.Type);
            }

            // Check if question was found
            if (foundQuestion == null)
            {
                throw new UserFriendlyException("Question not found in JSON checklist for GUID: " + questionGuid);
            }

            // If finding data doesn't exist yet, create an empty one for new finding creation
            if (findingData == null)
            {
                findingData = new AuditFindingDataDto
                {
                    FindingGuid = Guid.NewGuid().ToString(),
                    Standard = null,
                    Requirement = null,
                    NCStatement = null,
                    Finding = null,
                    OrganizationUnitId = null,
                    Evidence = null,
                    Classification = 2, // Default to Non-Compliant
                    FilePath = null
                };
            }

            // Step 3: Map JSON finding to DTO format (same as database)
            var output = new GetAuditFindingForEditOutput
            {
                AuditFinding = new CreateOrEditAuditFindingDto
                {
                    Id = null, // JSON findings don't have database ID
                    FindingGuid = findingData.FindingGuid,
                    Standard = findingData.Standard,
                    Requirement = findingData.Requirement,
                    NCStatement = findingData.NCStatement,  // ✅ NCStatement from JSON
                    Finding = findingData.Finding,
                    OrganizationUnitId = findingData.OrganizationUnitId,
                    Evidence = findingData.Evidence,
                    Classification = findingData.Classification,
                    InternalAuditPlanId = planId,
                    ChecklistQuestionId = foundQuestion.QId,  // Keep QId for compatibility
                    InternalAuditChecklistId = checklistId
                }
            };

            return output;
        }

        /// <summary>
        /// Save or update finding in JSON checklist
        /// Uses QuestionGuid for JSON-based lookups
        /// Supports both clause-based (Type 1) and process-based (Type 2) checklists
        /// </summary>
        public virtual async Task<object> CreateOrEditJsonBasedFinding(CreateOrEditAuditFindingDto input, string questionGuid)
        {
            // Load checklist
            var checklist = await _internalAuditPlanChecklistRepository
                .FirstOrDefaultAsync(c => c.Id == input.InternalAuditChecklistId);

            if (checklist == null || string.IsNullOrWhiteSpace(checklist.JsonData))
            {
                throw new UserFriendlyException("Checklist not found or not JSON-based");
            }

            // Find question and update finding using QuestionGuid based on checklist type
            bool found = false;

            // Type 1 = Clause-based (List<MastersDto>), Type 2 = Process-based (List<OrganizationPDto>)
            if (checklist.Type == 1)
            {
                // Clause-based: Deserialize as List<MastersDto>
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(checklist.JsonData);

                foreach (var master in masters)
                {
                    if (master.Clauses == null) continue;

                    foreach (var clause in master.Clauses)
                    {
                        if (clause.Questions == null) continue;

                        foreach (var question in clause.Questions)
                        {
                            // ✅ Compare by QuestionGuid
                            if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                                question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                            {
                                // Update finding in JSON - preserves existing properties
                                if (question.Finding == null)
                                {
                                    // Create new finding object
                                    question.Finding = new AuditFindingDataDto
                                    {
                                        FindingGuid = Guid.NewGuid().ToString(),
                                        CreatedDate = Clock.Now,
                                        CreatedUserId = AbpSession.UserId,
                                        CreatedByName = UserManager.GetUserById((long)AbpSession.UserId).FullName
                                    };
                                }

                                // Update individual properties (preserves any other properties not listed here)
                                question.Finding.Standard = input.Standard;
                                question.Finding.Requirement = input.Requirement;
                                question.Finding.NCStatement = input.NCStatement;
                                question.Finding.Finding = input.Finding;
                                question.Finding.Evidence = input.Evidence;
                                question.Finding.OrganizationUnitId = input.OrganizationUnitId;
                                question.Finding.Classification = input.Classification;
                                question.Finding.StatusId = (int?)Status.ModuleStatusNames.Finding.Open;
                                question.Finding.StatusName = "Open";
                                question.Finding.LastModifiedDate = Clock.Now;
                                question.Finding.LastModifiedUserId = AbpSession.UserId;
                                question.Finding.LastModifiedByName = UserManager.GetUserById((long)AbpSession.UserId).FullName;

                                question.ReportFinding = true;
                                question.FindingId = 2;  // Non-Compliant
                                found = true;
                                break;
                            }
                        }
                        if (found) break;
                    }
                    if (found) break;
                }

                if (!found)
                {
                    throw new UserFriendlyException("Question not found in JSON checklist with GUID: " + questionGuid);
                }

                // Serialize back and save
                checklist.JsonData = JsonConvert.SerializeObject(masters);
            }
            else if (checklist.Type == 2)
            {
                // Process-based: Deserialize as List<OrganizationPDto>
                var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(checklist.JsonData);

                foreach (var dept in departments)
                {
                    if (dept.Processes == null) continue;

                    foreach (var process in dept.Processes)
                    {
                        if (process.Questions == null) continue;

                        foreach (var question in process.Questions)
                        {
                            // ✅ Compare by QuestionGuid
                            if (!string.IsNullOrEmpty(question.QuestionGuid) &&
                                question.QuestionGuid.Equals(questionGuid, StringComparison.OrdinalIgnoreCase))
                            {
                                // Update finding in JSON - preserves existing properties
                                if (question.Finding == null)
                                {
                                    // Create new finding object
                                    question.Finding = new AuditFindingDataDto
                                    {
                                        FindingGuid = Guid.NewGuid().ToString(),
                                        CreatedDate = Clock.Now,
                                        CreatedUserId = AbpSession.UserId,
                                        CreatedByName = UserManager.GetUserById((long)AbpSession.UserId).FullName
                                    };
                                }

                                // Update individual properties (preserves any other properties not listed here)
                                question.Finding.Standard = input.Standard;
                                question.Finding.Requirement = input.Requirement;
                                question.Finding.NCStatement = input.NCStatement;
                                question.Finding.Finding = input.Finding;
                                question.Finding.Evidence = input.Evidence;
                                question.Finding.OrganizationUnitId = input.OrganizationUnitId;
                                question.Finding.Classification = input.Classification;
                                question.Finding.StatusId = (int?)Status.ModuleStatusNames.Finding.Open;
                                question.Finding.StatusName = "Open";
                                question.Finding.LastModifiedDate = Clock.Now;
                                question.Finding.LastModifiedUserId = AbpSession.UserId;
                                question.Finding.LastModifiedByName = UserManager.GetUserById((long)AbpSession.UserId).FullName;

                                question.ReportFinding = true;
                                question.FindingId = 2;  // Non-Compliant
                                found = true;
                                break;
                            }
                        }
                        if (found) break;
                    }
                    if (found) break;
                }

                if (!found)
                {
                    throw new UserFriendlyException("Question not found in JSON checklist with GUID: " + questionGuid);
                }

                // Serialize back and save
                checklist.JsonData = JsonConvert.SerializeObject(departments);
            }
            else
            {
                throw new UserFriendlyException("Unknown checklist type: " + checklist.Type);
            }

            await _internalAuditPlanChecklistRepository.UpdateAsync(checklist);

            return input;
        }

        // ========================================================================
        // END JSON-BASED FINDING SUPPORT
        // ========================================================================

        public async Task<string> UploadDocument(IFormFile files, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            if (files.Length > 0)
            {
                //process file
                using (var ms = new MemoryStream())
                {
                    var FileName = files.FileName;
                    //take out the timestamp
                    //  var Timestamp = FindTextBetween(FileName, "[", "]");
                    //   FileName = FileName.Replace("[" + Timestamp + "]", "");

                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);
                    //put the timestamp back in
                    //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

                    FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = files.ContentType;

                    files.CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(fileBytes, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
                }
            }
            return URL;
        }

        public async Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
            var model = new List<IncidentFileDto>();

            foreach (IListBlobItem blobItem in blobs)
            {
                CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                await blob.FetchAttributesAsync();
                var obj = new IncidentFileDto();

                obj.URL = blob.Uri.ToString();
                obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
                obj.FileExtension = Path.GetExtension(blob.Name);
                model.Add(obj);

            }

            return model;
        }

        public async Task<Tuple<Byte[], string>> DownloadDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DownloadToByteArray(container, url);


            return blob;
        }

        public async Task<bool> DeleteDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DeleteBlob(container, url);


            return blob;
        }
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
                                NCStatement=o.NCStatement,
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


			public async Task<List<AuditFindingChecklistQuestionLookupTableDto>> GetAllChecklistQuestionForTableDropdown()
			{
				return await _lookup_checklistQuestionRepository.GetAll()
					.Select(checklistQuestion => new AuditFindingChecklistQuestionLookupTableDto
					{
						Id = checklistQuestion.Id,
						DisplayName = checklistQuestion == null || checklistQuestion.Question == null ? "" : checklistQuestion.Question.ToString()
					}).ToListAsync();
			}
							
			public async Task<List<AuditFindingOrganizationProcessLookupTableDto>> GetAllOrganizationProcessForTableDropdown()
			{
				return await _lookup_organizationProcessRepository.GetAll()
					.Select(organizationProcess => new AuditFindingOrganizationProcessLookupTableDto
					{
						Id = organizationProcess.Id,
						DisplayName = organizationProcess == null || organizationProcess.OrganizationProcessName == null ? "" : organizationProcess.OrganizationProcessName.ToString()
					}).ToListAsync();
			}
							
			public async Task<List<AuditFindingOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown()
			{
				return await _lookup_organizationUnitRepository.GetAll()
					.Select(organizationUnit => new AuditFindingOrganizationUnitLookupTableDto
					{
						Id = organizationUnit.Id,
						DisplayName = organizationUnit == null || organizationUnit.DisplayName == null ? "" : organizationUnit.DisplayName.ToString()
					}).ToListAsync();
			}

        /// <summary>
        /// Extract audit findings from JSON-based checklist data
        /// </summary>
        private async Task<List<GetAuditFindingForViewDto>> GetFindingsFromJson(InternalAuditPlanChecklist planChecklist, int auditPlanId)
        {
            var findings = new List<GetAuditFindingForViewDto>();

            // Pre-load organization units for lookup (needed for clause-based findings)
            var allOrgUnits = await _lookup_organizationUnitRepository.GetAllListAsync();
            var orgUnitDict = allOrgUnits.ToDictionary(x => x.Id);

            try
            {
                // Determine checklist type (1 = Clause-based, 2 = Process-based)
                if (planChecklist.Type == 1)
                {
                    // Clause-based checklist - Deserialize to List<MastersDto>
                    var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                    if (masters != null)
                    {
                        foreach (var master in masters)
                        {
                            string mainClauseName = master.MasterName ?? "";
                            int? standardId = master.MasterId;

                            if (master.Clauses != null)
                            {
                                foreach (var subClause in master.Clauses)
                                {
                                    string subClauseName = subClause.ClauseName ?? "";

                                    if (subClause.Questions != null)
                                    {
                                        foreach (var question in subClause.Questions)
                                        {
                                            // Only include questions that have findings to report
                                            bool reportFinding = question.ReportFinding;
                                            int? findingId = question.FindingId;

                                            // Include if marked for reporting OR has non-compliant finding
                                            if (reportFinding || (findingId != null && findingId == 2))
                                            {
                                                string questionText = question.Question ?? "";

                                                // Get findings list - support both old (finding) and new (findings) structure
                                                var findingsList = new List<AuditFindingDataDto>();
                                                if (question.Findings != null && question.Findings.Any())
                                                {
                                                    findingsList.AddRange(question.Findings);
                                                }
                                                else if (question.Finding != null)
                                                {
                                                    findingsList.Add(question.Finding);
                                                }

                                                // If no finding data exists but ReportFinding is true, create placeholder
                                                if (findingsList.Count == 0)
                                                {
                                                    findings.Add(new GetAuditFindingForViewDto
                                                    {
                                                        AuditFinding = new AuditFindingDto
                                                        {
                                                            Standard = standardId,
                                                            Requirement = subClauseName,
                                                            NCStatement = "",
                                                            Finding = question.Description ?? "",
                                                            Evidence = "",
                                                            Classification = 2,
                                                            InternalAuditPlanId = auditPlanId,
                                                            Id = 0
                                                        },
                                                        ChecklistQuestionQuestion = questionText,
                                                        AuditCriteriaName = mainClauseName,
                                                        OrganizationUnitDisplayName = "", // No department for placeholder
                                                        QuestionGuid = question.QuestionGuid
                                                    });
                                                }
                                                else
                                                {
                                                    // Process each finding
                                                    foreach (var findingData in findingsList)
                                                    {
                                                        // Look up OrganizationUnit display name
                                                        string orgUnitDisplayName = "";
                                                        if (findingData.OrganizationUnitId.HasValue && orgUnitDict.ContainsKey(findingData.OrganizationUnitId.Value))
                                                        {
                                                            orgUnitDisplayName = orgUnitDict[findingData.OrganizationUnitId.Value].DisplayName ?? "";
                                                        }

                                                        findings.Add(new GetAuditFindingForViewDto
                                                        {
                                                            AuditFinding = new AuditFindingDto
                                                            {
                                                                Standard = findingData.Standard ?? standardId,
                                                                Requirement = findingData.Requirement ?? subClauseName,
                                                                NCStatement = findingData.NCStatement ?? "",
                                                                Finding = findingData.Finding ?? question.Description ?? "",
                                                                Evidence = findingData.Evidence ?? "",
                                                                Classification = findingData.Classification ?? 2,
                                                                InternalAuditPlanId = auditPlanId,
                                                                OrganizationUnitId = findingData.OrganizationUnitId ?? 0,
                                                                Id = 0
                                                            },
                                                            ChecklistQuestionQuestion = questionText,
                                                            AuditCriteriaName = mainClauseName,
                                                            OrganizationUnitDisplayName = orgUnitDisplayName,
                                                            QuestionGuid = question.QuestionGuid
                                                        });
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else if (planChecklist.Type == 2)
                {
                    // Process-based checklist - Deserialize to List<DepartmentDto>
                    var departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(planChecklist.JsonData);
                    if (departments != null)
                    {
                        foreach (var dept in departments)
                        {
                            string deptName = dept.DepartmentName ?? "";
                            int? deptId = dept.DepartmentId;

                            if (dept.Processes != null)
                            {
                                foreach (var process in dept.Processes)
                                {
                                    string processName = process.ProcessName ?? "";
                                    int? processId = process.ProcessId;

                                    if (process.Questions != null)
                                    {
                                        foreach (var question in process.Questions)
                                        {
                                            // Only include questions that have findings to report
                                            bool reportFinding = question.ReportFinding;
                                            int? findingId = question.FindingId;

                                            // Include if marked for reporting OR has non-compliant finding
                                            if (reportFinding || (findingId != null && findingId == 2))
                                            {
                                                string questionText = question.Question ?? "";

                                                // Get findings list - support both old (finding) and new (findings) structure
                                                var findingsList = new List<AuditFindingDataDto>();
                                                if (question.Findings != null && question.Findings.Any())
                                                {
                                                    findingsList.AddRange(question.Findings);
                                                }
                                                else if (question.Finding != null)
                                                {
                                                    findingsList.Add(question.Finding);
                                                }

                                                // If no finding data exists but ReportFinding is true, create placeholder
                                                if (findingsList.Count == 0)
                                                {
                                                    findings.Add(new GetAuditFindingForViewDto
                                                    {
                                                        AuditFinding = new AuditFindingDto
                                                        {
                                                            Requirement = processName,
                                                            NCStatement = "",
                                                            Finding = question.Description ?? "",
                                                            Evidence = "",
                                                            Classification = 2,
                                                            InternalAuditPlanId = auditPlanId,
                                                            OrganizationProcessId = processId,
                                                            OrganizationUnitId = deptId,
                                                            Id = 0
                                                        },
                                                        ChecklistQuestionQuestion = questionText,
                                                        OrganizationProcessOrganizationProcessName = processName,
                                                        OrganizationUnitDisplayName = deptName,
                                                        QuestionGuid = question.QuestionGuid
                                                    });
                                                }
                                                else
                                                {
                                                    // Process each finding
                                                    foreach (var findingData in findingsList)
                                                    {
                                                        findings.Add(new GetAuditFindingForViewDto
                                                        {
                                                            AuditFinding = new AuditFindingDto
                                                            {
                                                                Standard = findingData.Standard,
                                                                Requirement = findingData.Requirement ?? processName,
                                                                NCStatement = findingData.NCStatement ?? "",
                                                                Finding = findingData.Finding ?? question.Description ?? "",
                                                                Evidence = findingData.Evidence ?? "",
                                                                Classification = findingData.Classification ?? 2,
                                                                InternalAuditPlanId = auditPlanId,
                                                                OrganizationProcessId = processId,
                                                                OrganizationUnitId = deptId,
                                                                Id = 0
                                                            },
                                                            ChecklistQuestionQuestion = questionText,
                                                            OrganizationProcessOrganizationProcessName = processName,
                                                            OrganizationUnitDisplayName = deptName,
                                                            QuestionGuid = question.QuestionGuid
                                                        });
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Return empty list if JSON parsing fails
                return new List<GetAuditFindingForViewDto>();
            }

            return findings;
        }

    }
}