using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.CorrectiveActions;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using System.Linq;
using System.IO;
using Abp.Runtime.Session;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions)]
    public class CorrectiveActionsController : GRCControllerBase
    {
        private readonly ICorrectiveActionsAppService _correctiveActionsAppService;
        private readonly ICorrectiveActionFilesAppService _correctiveActionFilesAppService;
        private readonly IProposedActionCommunicatesAppService _proposedActionCommunicatesAppService;
		private readonly IRCAProposedPersonsAppService _rcaProposedPersonsAppService;
		private readonly UserManager _userManager;
		private readonly TenantManager _tenantManager;
		private readonly IHostEnvironment _env;

		public CorrectiveActionsController(ICorrectiveActionFilesAppService correctiveActionFilesAppService,TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRCAProposedPersonsAppService rcaProposedPersonsAppService,IProposedActionCommunicatesAppService proposedActionCommunicatesAppService,ICorrectiveActionsAppService correctiveActionsAppService)
        {
            _correctiveActionsAppService = correctiveActionsAppService;
			_proposedActionCommunicatesAppService = proposedActionCommunicatesAppService;
			_rcaProposedPersonsAppService = rcaProposedPersonsAppService;
			_env = env;
			_userManager = userManager;
			_tenantManager = tenantManager;
            _correctiveActionFilesAppService = correctiveActionFilesAppService;

        }

        public ActionResult Index()
        {
            var model = new CorrectiveActionsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{

			var model = new CorrectiveActionsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}
		[AbpMvcAuthorize(AppPermissions.Pages_CorrectiveActions_Create, AppPermissions.Pages_CorrectiveActions_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetCorrectiveActionForEditOutput getCorrectiveActionForEditOutput;

				if (id.HasValue){
					getCorrectiveActionForEditOutput = await _correctiveActionsAppService.GetCorrectiveActionForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getCorrectiveActionForEditOutput = new GetCorrectiveActionForEditOutput{
						CorrectiveAction = new CreateOrEditCorrectiveActionDto()
					};
				getCorrectiveActionForEditOutput.CorrectiveAction.ProductionDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.DateOfService = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.DateofProduct = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionDueDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionVerificationDueDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.InvestigationDueDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndApproveDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerificationDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectionImplementationDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.ReviewAndVerficationDate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.RCADate = DateTime.Now;
				getCorrectiveActionForEditOutput.CorrectiveAction.CorrectiveActionDate = DateTime.Now;
				}

				var viewModel = new CreateOrEditCorrectiveActionViewModel()
				{
					CorrectiveAction = getCorrectiveActionForEditOutput.CorrectiveAction,
					NCSourceName = getCorrectiveActionForEditOutput.NCSourceName,
					InternalAuditScheduleAuditPurpose = getCorrectiveActionForEditOutput.InternalAuditScheduleAuditPurpose,
					OrganizationUnitDisplayName = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName,
					DocumentManagementDocumentName = getCorrectiveActionForEditOutput.DocumentManagementDocumentName,
					OrganizationUnitDisplayName2 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName2,
					UserName = getCorrectiveActionForEditOutput.UserName,
					OrganizationUnitDisplayName3 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName3,
					UserName2 = getCorrectiveActionForEditOutput.UserName2,
					UserName3 = getCorrectiveActionForEditOutput.UserName3,
					UserName4 = getCorrectiveActionForEditOutput.UserName4,
					UserName5 = getCorrectiveActionForEditOutput.UserName5,
					UserName6 = getCorrectiveActionForEditOutput.UserName6,
					UserName7 = getCorrectiveActionForEditOutput.UserName7,
					UserName8 = getCorrectiveActionForEditOutput.UserName8,
					UserName9 = getCorrectiveActionForEditOutput.UserName9,
					UserName10 = getCorrectiveActionForEditOutput.UserName10,
					UserName11 = getCorrectiveActionForEditOutput.UserName11,
					UserName12 = getCorrectiveActionForEditOutput.UserName12,
					UserName13 = getCorrectiveActionForEditOutput.UserName13,
					UserName14 = getCorrectiveActionForEditOutput.UserName14,
					OrganizationUnitDisplayName4 = getCorrectiveActionForEditOutput.OrganizationUnitDisplayName4,
					CorrectiveActionNCSourceList = await _correctiveActionsAppService.GetAllNCSourceForTableDropdown(),
					CorrectiveActionInternalAuditScheduleList = await _correctiveActionsAppService.GetAllInternalAuditScheduleForTableDropdown(),
					CorrectiveActionOrganizationUnitList = await _correctiveActionsAppService.GetAllOrganizationUnitForTableDropdown(),
					CorrectiveActionDocumentManagementList = await _correctiveActionsAppService.GetAllDocumentManagementForTableDropdown(),
					CorrectiveActionUserList = await _correctiveActionsAppService.GetAllUserForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewCorrectiveAction(int id)
        {
			var getCorrectiveActionForViewDto = await _correctiveActionsAppService.GetCorrectiveActionForView(id);

            var model = new CorrectiveActionViewModel()
            {
                CorrectiveAction = getCorrectiveActionForViewDto.CorrectiveAction
                , NCSourceName = getCorrectiveActionForViewDto.NCSourceName 

                , InternalAuditScheduleAuditPurpose = getCorrectiveActionForViewDto.InternalAuditScheduleAuditPurpose 

                , OrganizationUnitDisplayName = getCorrectiveActionForViewDto.OrganizationUnitDisplayName 

                , DocumentManagementDocumentName = getCorrectiveActionForViewDto.DocumentManagementDocumentName 

                , OrganizationUnitDisplayName2 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName2 

                , UserName = getCorrectiveActionForViewDto.UserName 

                , OrganizationUnitDisplayName3 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName3 

                , UserName2 = getCorrectiveActionForViewDto.UserName2 

                , UserName3 = getCorrectiveActionForViewDto.UserName3 

                , UserName4 = getCorrectiveActionForViewDto.UserName4 

                , UserName5 = getCorrectiveActionForViewDto.UserName5 

                , UserName6 = getCorrectiveActionForViewDto.UserName6 

                , UserName7 = getCorrectiveActionForViewDto.UserName7 

                , UserName8 = getCorrectiveActionForViewDto.UserName8 

                , UserName9 = getCorrectiveActionForViewDto.UserName9 

                , UserName10 = getCorrectiveActionForViewDto.UserName10 

                , UserName11 = getCorrectiveActionForViewDto.UserName11 

                , UserName12 = getCorrectiveActionForViewDto.UserName12 

                , UserName13 = getCorrectiveActionForViewDto.UserName13 

                , UserName14 = getCorrectiveActionForViewDto.UserName14 

                , OrganizationUnitDisplayName4 = getCorrectiveActionForViewDto.OrganizationUnitDisplayName4 

            };

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditCorrectiveActionDto obj)
        {


            ///////////////////   Non AjaxBased      /////////////////
            //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
            //var dir = Path.Combine(_env.ContentRootPath, "Images");
            //if (!Directory.Exists(dir))
            //{
            //    Directory.CreateDirectory(dir);
            //}
            //var filePath = Path.Combine(dir, uniqueFileName);
            //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));


          var id=  await _correctiveActionsAppService.CreateOrEdit(obj);


            ////////////////////// AjaxBased ///////////////////////////////
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            string tenant = "Think ISO";

            if (AbpSession.TenantId != null)
            {
                tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            }

            string filePath = string.Empty;
            string DirPath = "/Clients/" + tenant + "/" + Username + "/Files";
            string DirPathWithFileName = string.Empty;
            string fileName = string.Empty;
            string fileExt = string.Empty;
            var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\" + "test" + "\\" + Username, "Files");

            if (Request.Form.Files.Count > 0)
            {
                CreateOrEditCorrectiveActionFileDto CorectiveFile = new CreateOrEditCorrectiveActionFileDto();
                CorectiveFile.CorrectiveActionId = (int)id;
                CorectiveFile.Status = obj.Status;

                var file = Request.Form.Files.First();
                var uniqueFileName = GetUniqueFileName(file.FileName);
                CorectiveFile.FilePath = DirPath;
                DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                filePath = Path.Combine(dir, uniqueFileName);
                fileName = Path.GetFileNameWithoutExtension(file.FileName);
                fileExt = Path.GetExtension(file.FileName);
                await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
                await _correctiveActionFilesAppService.CreateOrEdit(CorectiveFile);
            }

            return View();
        }

        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }


    }
}