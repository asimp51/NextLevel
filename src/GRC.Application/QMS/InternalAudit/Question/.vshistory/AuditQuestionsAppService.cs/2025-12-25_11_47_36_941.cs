

using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Timing;
using GRC.Authorization;
using GRC.Dto;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question.Dtos;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace GRC.QMS.InternalAudit.Question
{
    public class AuditQuestionsAppService : GRCAppServiceBase, IAuditQuestionsAppService
    {
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;


        public AuditQuestionsAppService(
            IRepository<AuditQuestion> auditQuestionRepository,
            IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository)
        {
            _auditQuestionRepository = auditQuestionRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
        }

        public async Task<PagedResultDto<GetAuditQuestionForViewDto>> GetAll(GetAllAuditQuestionsInput input)
        {

            var filteredAuditQuestions = _auditQuestionRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Description.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
                        .WhereIf(input.MinQuestionIdFilter != null, e => e.QuestionId >= input.MinQuestionIdFilter)
                        .WhereIf(input.MaxQuestionIdFilter != null, e => e.QuestionId <= input.MaxQuestionIdFilter)
                        .WhereIf(input.MinFindingIdFilter != null, e => e.FindingId >= input.MinFindingIdFilter)
                        .WhereIf(input.MaxFindingIdFilter != null, e => e.FindingId <= input.MaxFindingIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter), e => e.FilePath == input.FilePathFilter)
                        .WhereIf(input.ReportFindingFilter > -1, e => (input.ReportFindingFilter == 1 && e.ReportFinding) || (input.ReportFindingFilter == 0 && !e.ReportFinding))
                        .WhereIf(input.MinChecklistSubClauseIdFilter != null, e => e.ChecklistSubClauseId >= input.MinChecklistSubClauseIdFilter)
                        .WhereIf(input.MaxChecklistSubClauseIdFilter != null, e => e.ChecklistSubClauseId <= input.MaxChecklistSubClauseIdFilter);

            var pagedAndFilteredAuditQuestions = filteredAuditQuestions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var auditQuestions = from o in pagedAndFilteredAuditQuestions
                                 select new GetAuditQuestionForViewDto()
                                 {
                                     AuditQuestion = new AuditQuestionDto
                                     {
                                         QuestionId = o.QuestionId,
                                         FindingId = o.FindingId,
                                         Description = o.Description,
                                         FilePath = o.FilePath,
                                         ReportFinding = o.ReportFinding,
                                         InternalAuditPlanChecklistId = o.InternalAuditPlanChecklistId,
                                         ChecklistSubClauseId = o.ChecklistSubClauseId,
                                         Id = o.Id
                                     }
                                 };

            var totalCount = await filteredAuditQuestions.CountAsync();

            return new PagedResultDto<GetAuditQuestionForViewDto>(
                totalCount,
                await auditQuestions.ToListAsync()
            );
        }

        public async Task<GetAuditQuestionForViewDto> GetAuditQuestionForView(int id)
        {
            var auditQuestion = await _auditQuestionRepository.GetAsync(id);

            var output = new GetAuditQuestionForViewDto { AuditQuestion = ObjectMapper.Map<AuditQuestionDto>(auditQuestion) };

            return output;
        }

        public async Task<GetAuditQuestionForEditOutput> GetAuditQuestionForEdit(EntityDto input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetAuditQuestionForEditOutput { AuditQuestion = ObjectMapper.Map<CreateOrEditAuditQuestionDto>(auditQuestion) };

            return output;
        }

        public async Task<object> CreateOrEdit(CreateOrEditAuditQuestionDto1 input)
        {
            // Check if this is a JSON-based save
            if (input.SaveToJson && !string.IsNullOrEmpty(input.QuestionGuid) && input.InternalAuditPlanChecklistId.HasValue)
            {
                return await SaveToJsonAsync(input);
            }

            // Traditional database save
            int? id;
            if (input.Id == null)
            {
                id = await Create(input);
            }
            else
            {
                id = await Update(input);
            }
            return id;
        }

        /// <summary>
        /// Saves audit question answer data directly into the JSON structure in InternalAuditPlanChecklist
        /// </summary>
        private async Task<object> SaveToJsonAsync(CreateOrEditAuditQuestionDto1 input)
        {
            // Get the InternalAuditPlanChecklist that contains the JSON
            var planChecklist = await _internalAuditPlanChecklistRepository.FirstOrDefaultAsync(input.InternalAuditPlanChecklistId.Value);
            if (planChecklist == null)
            {
                throw new Abp.UI.UserFriendlyException("Audit plan checklist not found");
            }

            if (string.IsNullOrEmpty(planChecklist.JsonData))
            {
                throw new Abp.UI.UserFriendlyException("JSON data not found in audit plan checklist");
            }

            // Auto-detect JSON structure type by checking actual JSON content
            // Clause-based JSON is array of clauses, Process-based is array of departments
            bool updated = false;

            var jsonTrimmed = planChecklist.JsonData.Trim();
            bool isClauseBased = jsonTrimmed.Contains("\"mainClause\"") || jsonTrimmed.Contains("\"subClauses\"");
            bool isProcessBased = jsonTrimmed.Contains("\"departmentId\"") || jsonTrimmed.Contains("\"processes\"");

            if (isClauseBased)
            {
                // Parse as clause-based structure (List<MastersDto>) - Uses QuesDto which preserves Finding object
                var masters = JsonConvert.DeserializeObject<List<GRC.InternalAudit.Dtos.MastersDto>>(planChecklist.JsonData);
                updated = await UpdateQuestionInClauseStructure(masters, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (isProcessBased)
            {
                // Parse as process-based structure (List<DepartmentDto>)
                var departments = JsonConvert.DeserializeObject<List<GRC.InternalAudit.InternalAuditPlansAppService.DepartmentDto>>(planChecklist.JsonData);
                updated = await UpdateQuestionInDepartmentStructure(departments, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(departments);
                }
            }
            else
            {
                throw new Abp.UI.UserFriendlyException("Unable to determine JSON structure type. JSON must contain either clause or department/process data.");
            }

            if (!updated)
            {
                throw new Abp.UI.UserFriendlyException($"Question with GUID {input.QuestionGuid} not found in JSON structure");
            }

            // Return the QuestionGuid as the identifier for JSON-based questions
            return input.QuestionGuid;
        }

        /// <summary>
        /// Updates a question in clause-based JSON structure (MastersDto -> ClausesDto -> QuesDto)
        /// Uses QuesDto which preserves Finding object and all other properties
        /// </summary>
        private async Task<bool> UpdateQuestionInClauseStructure(List<GRC.InternalAudit.Dtos.MastersDto> masters, CreateOrEditAuditQuestionDto1 input)
        {
            foreach (var master in masters)
            {
                if (master.Clauses == null) continue;

                foreach (var clause in master.Clauses)
                {
                    if (clause.Questions == null) continue;

                    var question = clause.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question != null)
                    {
                        // Update the audit answer data
                        // QuesDto has Finding property, so it will be preserved during serialization
                        question.FindingId = input.FindingId;
                        question.Description = input.Description;
                        question.FilePath = input.FilePath;
                        question.ReportFinding = input.ReportFinding;

                        // Set audit trail for JSON-based question-level tracking
                        var currentUser = await _userManager.GetUserByIdAsync((long)AbpSession.UserId);
                        if (question.CreatedBy == null)
                        {
                            question.CreatedBy = AbpSession.UserId;
                            question.CreatedByName = currentUser.FullName;
                            question.CreatedOn = Clock.Now;
                        }
                        question.LastModifiedBy = AbpSession.UserId;
                        question.LastModifiedByName = currentUser.FullName;
                        question.LastModifiedOn = Clock.Now;

                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Updates a question in department/process-based JSON structure (DepartmentDto -> ProcessDto -> QuesDto)
        /// Uses QuesDto which preserves Finding object and all other properties
        /// </summary>
        private async Task<bool> UpdateQuestionInDepartmentStructure(List<GRC.InternalAudit.InternalAuditPlansAppService.DepartmentDto> departments, CreateOrEditAuditQuestionDto1 input)
        {
            foreach (var department in departments)
            {
                if (department.Processes == null) continue;

                foreach (var process in department.Processes)
                {
                    if (process.Questions == null) continue;

                    var question = process.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question != null)
                    {
                        // Update the audit answer data
                        // QuesDto has Finding property, so it will be preserved during serialization
                        question.FindingId = input.FindingId;
                        question.Description = input.Description;
                        question.FilePath = input.FilePath;
                        question.ReportFinding = input.ReportFinding;

                        // Set audit trail for JSON-based question-level tracking
                        var currentUser = await _userManager.GetUserByIdAsync((long)AbpSession.UserId);
                        if (question.CreatedBy == null)
                        {
                            question.CreatedBy = AbpSession.UserId;
                            question.CreatedByName = currentUser.FullName;
                            question.CreatedOn = Clock.Now;
                        }
                        question.LastModifiedBy = AbpSession.UserId;
                        question.LastModifiedByName = currentUser.FullName;
                        question.LastModifiedOn = Clock.Now;

                        return true;
                    }
                }
            }
            return false;
        }


        public async Task UpdateQuestion(CreateOrEditAuditQuestionDto2 input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, auditQuestion);
        }

        protected virtual async Task<int?> Create(CreateOrEditAuditQuestionDto1 input)
        {
            var auditQuestion = ObjectMapper.Map<AuditQuestion>(input);


            if (AbpSession.TenantId != null)
            {
                auditQuestion.TenantId = (int?)AbpSession.TenantId;
            }


           return await _auditQuestionRepository.InsertAndGetIdAsync(auditQuestion);
        }

        protected virtual async Task<int?> Update(CreateOrEditAuditQuestionDto1 input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, auditQuestion);
            return input.Id;
        }

        public async Task Delete(EntityDto input)
        {
            await _auditQuestionRepository.DeleteAsync(input.Id);
        }
    }
}