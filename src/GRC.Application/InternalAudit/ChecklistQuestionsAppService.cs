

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
	[AbpAuthorize(AppPermissions.Pages_ChecklistQuestions)]
    public class ChecklistQuestionsAppService : GRCAppServiceBase, IChecklistQuestionsAppService
    {
		 private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
		 private readonly IChecklistQuestionsExcelExporter _checklistQuestionsExcelExporter;
		 

		  public ChecklistQuestionsAppService(IRepository<ChecklistQuestion> checklistQuestionRepository, IChecklistQuestionsExcelExporter checklistQuestionsExcelExporter ) 
		  {
			_checklistQuestionRepository = checklistQuestionRepository;
			_checklistQuestionsExcelExporter = checklistQuestionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetChecklistQuestionForViewDto>> GetAll(GetAllChecklistQuestionsInput input)
         {
			
			var filteredChecklistQuestions = _checklistQuestionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.ClauseNo.Contains(input.Filter))
						.WhereIf(input.MinChecklistMasterIdFilter != null, e => e.ChecklistMasterId >= input.MinChecklistMasterIdFilter)
						.WhereIf(input.MaxChecklistMasterIdFilter != null, e => e.ChecklistMasterId <= input.MaxChecklistMasterIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ClauseNoFilter),  e => e.ClauseNo == input.ClauseNoFilter);

			var pagedAndFilteredChecklistQuestions = filteredChecklistQuestions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistQuestions = from o in pagedAndFilteredChecklistQuestions
                         select new GetChecklistQuestionForViewDto() {
							ChecklistQuestion = new ChecklistQuestionDto
							{
                                ChecklistMasterId = o.ChecklistMasterId,
                                Question = o.Question,
                                ClauseNo = o.ClauseNo,
                                Id = o.Id
							}
						};

            var totalCount = await filteredChecklistQuestions.CountAsync();

            return new PagedResultDto<GetChecklistQuestionForViewDto>(
                totalCount,
                await checklistQuestions.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistQuestionForViewDto> GetChecklistQuestionForView(int id)
         {
            var checklistQuestion = await _checklistQuestionRepository.GetAsync(id);

            var output = new GetChecklistQuestionForViewDto { ChecklistQuestion = ObjectMapper.Map<ChecklistQuestionDto>(checklistQuestion) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestions_Edit)]
		 public async Task<GetChecklistQuestionForEditOutput> GetChecklistQuestionForEdit(EntityDto input)
         {
            var checklistQuestion = await _checklistQuestionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistQuestionForEditOutput {ChecklistQuestion = ObjectMapper.Map<CreateOrEditChecklistQuestionDto>(checklistQuestion)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditChecklistQuestionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestions_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistQuestionDto input)
         {
            var checklistQuestion = ObjectMapper.Map<ChecklistQuestion>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistQuestion.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistQuestionRepository.InsertAsync(checklistQuestion);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestions_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistQuestionDto input)
         {
            var checklistQuestion = await _checklistQuestionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistQuestion);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistQuestions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _checklistQuestionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetChecklistQuestionsToExcel(GetAllChecklistQuestionsForExcelInput input)
         {
			
			var filteredChecklistQuestions = _checklistQuestionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.ClauseNo.Contains(input.Filter))
						.WhereIf(input.MinChecklistMasterIdFilter != null, e => e.ChecklistMasterId >= input.MinChecklistMasterIdFilter)
						.WhereIf(input.MaxChecklistMasterIdFilter != null, e => e.ChecklistMasterId <= input.MaxChecklistMasterIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ClauseNoFilter),  e => e.ClauseNo == input.ClauseNoFilter);

			var query = (from o in filteredChecklistQuestions
                         select new GetChecklistQuestionForViewDto() { 
							ChecklistQuestion = new ChecklistQuestionDto
							{
                                ChecklistMasterId = o.ChecklistMasterId,
                                Question = o.Question,
                                ClauseNo = o.ClauseNo,
                                Id = o.Id
							}
						 });


            var checklistQuestionListDtos = await query.ToListAsync();

            return _checklistQuestionsExcelExporter.ExportToFile(checklistQuestionListDtos);
         }


    }
}