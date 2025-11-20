

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.InternalAudit.Question.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Newtonsoft.Json;
using GRC.QMS.App.InternalAudit;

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

            // Determine the JSON structure type based on Type field
            // Type = 1 for Clause-based, Type = 2 for Process-based
            bool updated = false;

            if (planChecklist.Type == 1)
            {
                // Parse as clause-based structure (List<MastersDto>)
                var masters = JsonConvert.DeserializeObject<List<MastersDto>>(planChecklist.JsonData);
                updated = UpdateQuestionInClauseStructure(masters, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(masters);
                }
            }
            else if (planChecklist.Type == 2)
            {
                // Parse as process-based structure (List<OrganizationPDto>)
                var processes = JsonConvert.DeserializeObject<List<OrganizationPDto>>(planChecklist.JsonData);
                updated = UpdateQuestionInProcessStructure(processes, input);
                if (updated)
                {
                    planChecklist.JsonData = JsonConvert.SerializeObject(processes);
                }
            }

            if (!updated)
            {
                throw new Abp.UI.UserFriendlyException($"Question with GUID {input.QuestionGuid} not found in JSON structure");
            }

            // Return the QuestionGuid as the identifier for JSON-based questions
            return input.QuestionGuid;
        }

        /// <summary>
        /// Updates a question in clause-based JSON structure
        /// </summary>
        private bool UpdateQuestionInClauseStructure(List<MastersDto> masters, CreateOrEditAuditQuestionDto1 input)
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
                        question.FindingId = input.FindingId;
                        question.Description = input.Description;
                        question.FilePath = input.FilePath;
                        question.ReportFinding = input.ReportFinding;
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Updates a question in process-based JSON structure
        /// </summary>
        private bool UpdateQuestionInProcessStructure(List<OrganizationPDto> processes, CreateOrEditAuditQuestionDto1 input)
        {
            foreach (var process in processes)
            {
                if (process.SubClause == null) continue;

                foreach (var subClause in process.SubClause)
                {
                    if (subClause.Questions == null) continue;

                    var question = subClause.Questions.FirstOrDefault(q => q.QuestionGuid == input.QuestionGuid);
                    if (question != null)
                    {
                        // Update the audit answer data
                        question.FindingId = input.FindingId;
                        question.Description = input.Description;
                        question.FilePath = input.FilePath;
                        question.ReportFinding = input.ReportFinding;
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