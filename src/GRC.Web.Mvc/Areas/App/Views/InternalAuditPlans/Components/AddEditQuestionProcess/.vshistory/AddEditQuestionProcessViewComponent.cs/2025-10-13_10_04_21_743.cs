//using Abp.Domain.Repositories;
//using GRC.Web.Views;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using System.Linq.Dynamic.Core;
//using GRC.InternalAudit;
//using GRC.InternalAudit.Dtos;
//using GRC.QMS.InternalAudit.Question;
//using GRC.Web.Areas.App.Models.AuditQuestions;

//namespace GRC.Web.Areas.App.Views.InternalAuditPlans.Components.AddEditQuestionProcess
//{
//    public class AddEditQuestionProcessViewComponent : GRCViewComponent
//    {
//        private readonly IInternalAuditPlansAppService _internalAuditPlansAppService;

//        public AddEditQuestionProcessViewComponent(IInternalAuditPlansAppService internalAuditPlansAppService)
//        {
//            _internalAuditPlansAppService=internalAuditPlansAppService;
//        }


//        public async Task<IViewComponentResult> InvokeAsync(int id, int OrganizationProcessId, int PlanId,
//    int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1)
//        {
//            // Initialize common variables
//            GetChecklistQuestionForEditOutput getChecklistQuestionForEditOutput;
//            getChecklistQuestionForEditOutput = await _internalAuditPlansAppService.AddEditQuestionByProcess(id, OrganizationProcessId, PlanId,
//                ChecklistSubClauseId, InternalAuditPlanChecklistId, flow, CLC);

//            // Prepare view model
//            var model = new CreateOrEditAuditQuestionViewModel()
//            {
//                AuditQuestion = getChecklistQuestionForEditOutput.AuditQuestion,
//                Question = getChecklistQuestionForEditOutput.ChecklistQuestion?.Question ?? string.Empty,
//                QuestionId = getChecklistQuestionForEditOutput.ChecklistQuestion?.Id ?? 0,
//                ChecklistSubClauseId = ChecklistSubClauseId,
//                InternalAuditPlanChecklistId = InternalAuditPlanChecklistId,
//                OrganizationProessId = OrganizationProcessId,
//                CLQ = 0, // These values weren't being set in the original code
//                AQ = 0   // except in some cases that were commented out
//            };


//            return View(model);


//        }
//    }


//}
