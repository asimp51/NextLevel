//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.AuditQuestions;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.QMS.InternalAudit.Question;
//using GRC.QMS.InternalAudit.Question.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_AuditQuestions)]
//    public class AuditQuestionsController : GRCControllerBase
//    {
//        private readonly IAuditQuestionsAppService _auditQuestionsAppService;

//        public AuditQuestionsController(IAuditQuestionsAppService auditQuestionsAppService)
//        {
//            _auditQuestionsAppService = auditQuestionsAppService;
//        }

//        public ActionResult Index()
//        {
//            var model = new AuditQuestionsViewModel
//			{
//				FilterText = ""
//			};

//            return View(model);
//        } 
       
//[AbpMvcAuthorize(AppPermissions.Pages_AuditQuestions_Create, AppPermissions.Pages_AuditQuestions_Edit)]
//			public async Task<ActionResult> CreateOrEdit(int? id)
//			{
//				GetAuditQuestionForEditOutput getAuditQuestionForEditOutput;

//				if (id.HasValue){
//					getAuditQuestionForEditOutput = await _auditQuestionsAppService.GetAuditQuestionForEdit(new EntityDto { Id = (int) id });
//				}
//				else {
//					getAuditQuestionForEditOutput = new GetAuditQuestionForEditOutput{
//						AuditQuestion = new CreateOrEditAuditQuestionDto()
//					};
//				}

//				var viewModel = new CreateOrEditAuditQuestionViewModel()
//				{
//					AuditQuestion = getAuditQuestionForEditOutput.AuditQuestion,                
//				};

//				return View(viewModel);
//			}


//		public async Task<ActionResult> AddEditQuestion(int? id)
//		{
//			GetAuditQuestionForEditOutput getAuditQuestionForEditOutput;

//			if (id.HasValue)
//			{
//				getAuditQuestionForEditOutput = await _auditQuestionsAppService.GetAuditQuestionForEdit(new EntityDto { Id = (int)id });
//			}
//			else
//			{
//				getAuditQuestionForEditOutput = new GetAuditQuestionForEditOutput
//				{
//					AuditQuestion = new CreateOrEditAuditQuestionDto()
//				};
//			}

//			var viewModel = new CreateOrEditAuditQuestionViewModel()
//			{
//				AuditQuestion = getAuditQuestionForEditOutput.AuditQuestion,
//			};

//			return View(viewModel);
//		}



//		public async Task<ActionResult> ViewAuditQuestion(int id)
//        {
//			var getAuditQuestionForViewDto = await _auditQuestionsAppService.GetAuditQuestionForView(id);

//            var model = new AuditQuestionViewModel()
//            {
//                AuditQuestion = getAuditQuestionForViewDto.AuditQuestion
//            };

//            return View(model);
//        }


//    }
//}