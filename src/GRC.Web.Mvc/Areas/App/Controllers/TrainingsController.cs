using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Trainings;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using GRC.Web.Areas.App.Models.Risks;
using DevExpress.DashboardWeb;
using Microsoft.AspNetCore.Http;
using System.Collections;
using System.Linq;


namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Trainings)]
    public class TrainingsController : GRCControllerBase
    {
        private readonly ITrainingsAppService _trainingsAppService;

        public TrainingsController(ITrainingsAppService trainingsAppService)
        {
            _trainingsAppService = trainingsAppService;

        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Training");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }
        public async Task<ActionResult> Index()
        {
            var model = new TrainingsViewModel
            {
                FilterText = "",
                OrganizationUnits = await _trainingsAppService.GetAllCompaniesForTableDropdown(),

            };

            return View(model);
        }

        public async Task<ActionResult> Setup()
        {

            var model = new TrainingsViewModel
            {
                FilterText = "",
                OrganizationUnits = await _trainingsAppService.GetAllCompaniesForTableDropdown(),

            };

            return View(model);
        }
        
             public async Task<PartialViewResult> GetTrainingsList(int Id)
             {
            var data = await _trainingsAppService.GetTrainingList(Id);
            //var model = new TrainingsViewModel
            //{
            //    FilterText = ""
            //};

            return PartialView("GetTrainigsList", data);
        }

        public async Task<PartialViewResult> GetDesignationTrainingsList(int Id)
        {
            var data = await _trainingsAppService.GetDesignationTrainingList(Id);

            return PartialView("_GetDesignationTrainigsList",data);
        }

        public async Task<PartialViewResult> GetDepartmentTrainingsList(int Id)
        {
            var data = await _trainingsAppService.GetDepartmentTrainingList(Id);

            return PartialView("_GetDepartmentTrainigsList", data);
        }

        public async Task<PartialViewResult> GetTrainigsMatrix(long?[] UserIds, int?[] SkillSetIds, long?[] DepartmentIds, DateTime? From, DateTime? To, bool IsSelf=true)
		{
			var data = await _trainingsAppService.GetTrainingMatrix(UserIds, SkillSetIds, DepartmentIds);
            var model = new TrainingsViewModel
            {
                FilterText = "",
                SkillSetData = data,
                IsSelf=IsSelf,
                OrganizationUnitList = await _trainingsAppService.GetAllOrganizationUnitForTableDropdown(),
                SkillSetList = await _trainingsAppService.GetAllSkillSetForTableDropdown(),
         //       TrainingList = await _trainingsAppService.GetAllTrainingForTableDropdown(),
                UserList = await _trainingsAppService.UserListWithDepartment(),
            };
            //var data1= data.Select(c => c.SkillSetRoleList);
            //foreach (var item in data1.Select(c=>c.Key).GroupBy(c=>c.))
            //{
            //    foreach (var item1 in item.GroupBy(c=>c.SkillSetRoleList.g))
            //    {
            //        item1.Key;
            //    }
            //}
            return PartialView("GetTrainigsMatrix", model);
		}


		[AbpMvcAuthorize(AppPermissions.Pages_Trainings_Create, AppPermissions.Pages_Trainings_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetTrainingForEditOutput getTrainingForEditOutput;

            if (id.HasValue)
            {
                getTrainingForEditOutput = await _trainingsAppService.GetTrainingForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getTrainingForEditOutput = new GetTrainingForEditOutput
                {
                    Training = new CreateOrEditTrainingDto()
                };
            }

            var viewModel = new CreateOrEditTrainingModalViewModel()
            {
                Training = getTrainingForEditOutput.Training,
                OrganizationUnitList = await _trainingsAppService.GetAllCompaniesForTableDropdown(),
                CompaniesList = getTrainingForEditOutput.Training.Companies != null ? getTrainingForEditOutput.Training.Companies.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,

            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

        public async Task<PartialViewResult> ViewTrainingModal(int id)
        {
            var getTrainingForViewDto = await _trainingsAppService.GetTrainingForView(id);

            var model = new TrainingViewModel()
            {
                Training = getTrainingForViewDto.Training
            };

            return PartialView("_ViewTrainingModal", model);
        }

    }
}