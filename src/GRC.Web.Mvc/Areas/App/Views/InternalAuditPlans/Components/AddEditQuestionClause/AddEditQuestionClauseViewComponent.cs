using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.AuditQuestions;

namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.AddEditQuestionClause
{
    public class AddEditQuestionClauseViewComponent : GRCViewComponent
    {
        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;

        public AddEditQuestionClauseViewComponent(IInternalAuditPlansAppService internalAuditPlansAppService)
        {
            _internalAuditPlansAppService=internalAuditPlansAppService;
        }


        public async Task<IViewComponentResult> InvokeAsync(int id, int ChecklistSubClauseId, int PlanId,
      int ChecklistMasterClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
        {


            // Initialize variables
            //ChecklistQuestion getChecklistQuestionForEditOutput;
            //CreateOrEditAuditQuestionDto auditQ;
            GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;
                getChecklistQuestionForEditOutput = await _internalAuditPlansAppService.AddEditQuestion(id, ChecklistSubClauseId, PlanId,
                     InternalAuditPlanChecklistId, flow, CLC);

                // Create and return the view model
                var model = new CreateOrEditAuditQuestionViewModel()
                {
                    AuditQuestion = getChecklistQuestionForEditOutput.AuditQuestion,
                    Question = getChecklistQuestionForEditOutput.ChecklistQuestion.Question,
                    QuestionId = (int)getChecklistQuestionForEditOutput.ChecklistQuestion.Id,
                    ChecklistSubClauseId = getChecklistQuestionForEditOutput.ChecklistQuestion.ChecklistSubClauseId,
                    InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
                    QuestionGuid = getChecklistQuestionForEditOutput.AuditQuestion?.QuestionGuid
                };


                return View(model);


        }
    }


}
