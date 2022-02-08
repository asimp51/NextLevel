using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.OrganizationalCharts;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Text;
using Newtonsoft.Json;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using GRC.MultiTenancy;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Web.Areas.App.Models.Users;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_OrganizationalCharts)]
    public class OrganizationalChartsController : GRCControllerBase
    {
        private readonly IOrganizationalChartsAppService _organizationalChartsAppService;
        private readonly TenantManager _tenantManager;
        private readonly IUserAppService _userAppService;

        public OrganizationalChartsController(IUserAppService userAppService,TenantManager tenantManager,IOrganizationalChartsAppService organizationalChartsAppService)
        {
            _organizationalChartsAppService = organizationalChartsAppService;
            _tenantManager = tenantManager;
            _userAppService = userAppService;
        }

        public ActionResult Index()
        {
            if (AbpSession.TenantId != null)
            {
                ViewBag.tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            }
            else
            {
                ViewBag.tenant = "Think Prox W.L.L";
            }
            var model = new OrganizationalChartsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_OrganizationalCharts_Create, AppPermissions.Pages_OrganizationalCharts_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetOrganizationalChartForEditOutput getOrganizationalChartForEditOutput;

				if (id.HasValue){
					getOrganizationalChartForEditOutput = await _organizationalChartsAppService.GetOrganizationalChartForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getOrganizationalChartForEditOutput = new GetOrganizationalChartForEditOutput{
						OrganizationalChart = new CreateOrEditOrganizationalChartDto()
					};
				}

				var viewModel = new CreateOrEditOrganizationalChartViewModel()
				{
					OrganizationalChart = getOrganizationalChartForEditOutput.OrganizationalChart,
					UserName = getOrganizationalChartForEditOutput.UserName,
					OrganizationalChartUserList = await _organizationalChartsAppService.GetAllUserForTableDropdown(),                
				};
           
				return View(viewModel);
			}

        public async Task<PartialViewResult> ViewDetail(long? id)
        {
            var output = await _userAppService.GetUserForEdit(new NullableIdDto<long> { Id = id });
            var viewModel = ObjectMapper.Map<CreateOrEditUserModalViewModel>(output);
           // viewModel.DesignationList = await _userAppService.GetAllDesignationForTableDropdown();
           // viewModel.PasswordComplexitySetting = await _passwordComplexitySettingStore.GetSettingsAsync();

            return PartialView("_ViewDetail", viewModel);
        }
        public async Task<PartialViewResult> CreateOrEditModal(int? id, int? parentId)
        {
            GetOrganizationalChartForEditOutput getOrganizationalChartForEditOutput;

            if (id.HasValue)
            {
                getOrganizationalChartForEditOutput = await _organizationalChartsAppService.GetOrganizationalChartForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getOrganizationalChartForEditOutput = new GetOrganizationalChartForEditOutput
                {
                    OrganizationalChart = new CreateOrEditOrganizationalChartDto()
                };
            }

            var viewModel = new CreateOrEditOrganizationalChartViewModel()
            {
                OrganizationalChart = getOrganizationalChartForEditOutput.OrganizationalChart,
                UserName = getOrganizationalChartForEditOutput.UserName,
                OrganizationalChartUserList = await _organizationalChartsAppService.GetAllUserForTableDropdown(),
            };
            ViewBag.parentId = parentId;
            return PartialView("_CreateOrEditModal", viewModel);
        }
        public async Task<JsonResult> ViewOrganizationalChart()
        {
            StringBuilder sb = new StringBuilder();
            string html = string.Empty;


            var fw = await _organizationalChartsAppService.GetOrganizationalChartForView();//await _organizationalChartsAppService.GetAllList();
            //var SP = GetProblemHierachy(fw.AsEnumerable(), null);


            //   ViewBag.data = JsonConvert.SerializeObject(_organizationalChartsAppService.GetOrganizationalChartForView());//(SP.FirstOrDefault(), Formatting.Indented);


            return Json(fw);


        }

        public IEnumerable<Parent> GetProblemHierachy(IEnumerable<OrganizationalChartDto> allEmployees, OrganizationalChartDto parentEmployee)
        {
            int? parentEmployeeId = null;

            if (parentEmployee != null)
                parentEmployeeId = parentEmployee.Id;

            var childEmployees = allEmployees.Where(e => e.ParentId == parentEmployeeId);

            Collection<Parent> hierarchy = new Collection<Parent>();

            foreach (var emp in childEmployees)
                hierarchy.Add(new Parent() { UserId = emp.UserId, children = GetProblemHierachy(allEmployees, emp) });

            return hierarchy;
        }
        public class Parent
        {


            public long? UserId { get; set; }
            public IEnumerable<Parent> children { get; set; }

        }

    }


}
