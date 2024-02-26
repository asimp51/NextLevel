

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

namespace GRC.QMS.InternalAudit.Question
{
    public class AuditQuestionsAppService : GRCAppServiceBase, IAuditQuestionsAppService
    {
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;


        public AuditQuestionsAppService(IRepository<AuditQuestion> auditQuestionRepository)
        {
            _auditQuestionRepository = auditQuestionRepository;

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

        public async Task<object> CreateOrEdit(CreateOrEditAuditQuestionDto input)
        {
            int? id;
            if (input.Id == null)
            {
                id=await Create(input);
            }
            else
            {
                id= await Update(input);
            }
            return id;
        }

        protected virtual async Task<int?> Create(CreateOrEditAuditQuestionDto input)
        {
            var auditQuestion = ObjectMapper.Map<AuditQuestion>(input);


            if (AbpSession.TenantId != null)
            {
                auditQuestion.TenantId = (int?)AbpSession.TenantId;
            }


           return await _auditQuestionRepository.InsertAndGetIdAsync(auditQuestion);
        }

        protected virtual async Task<int?> Update(CreateOrEditAuditQuestionDto input)
        {
            var auditQuestion = await _auditQuestionRepository.FirstOrDefaultAsync((int)input.Id);
            input.CreatorUserId = auditQuestion.CreatorUserId;
            input.CreationTime  = auditQuestion.CreationTime;
            input.FindingId = auditQuestion.FindingId;
            input.ReportFinding = auditQuestion.ReportFinding;
            input.ChecklistSubClauseId = auditQuestion.ChecklistSubClauseId;
            input.InternalAuditPlanChecklistId = auditQuestion.InternalAuditPlanChecklistId;
            input.QuestionId = auditQuestion.QuestionId;
            ObjectMapper.Map(input, auditQuestion);
            return input.Id;
        }

        public async Task Delete(EntityDto input)
        {
            await _auditQuestionRepository.DeleteAsync(input.Id);
        }
    }
}