using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ContextOfOrganizations;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using Abp.Organizations;
using System.Linq;
using GRC.Web.Areas.App.Models.RiskAppetites;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.BCM.Dtos;
using GRC.Web.Areas.App.Models.BIProcesses;
using GRC.Web.Areas.App.Models.OrganizationUnits;
using GRC.Organizations.Dto;
using GRC.Common;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations)]
    public class ContextOfOrganizationsController : GRCControllerBase
    {
        private readonly IRepository<ContextOfOrganization> _contextOfOrganizationRepository;
        private readonly IRepository<InterestedParty> _interestedPartyRepository;
        private readonly IRepository<InterestedPartyIssue> _interestedPartyIssueRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly IRepository<ContextIssue> _contextIssueRepository;
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IContextIssuesAppService _contextIssuesAppService;
        private readonly ISectorsAppService _sectorsAppService;

        public ContextOfOrganizationsController(ISectorsAppService sectorsAppService,IRepository<ContextImpact> contextImpactRepository,IRepository<ContextIssue> contextIssueRepository,IRepository<InterestedPartyIssue> interestedPartyIssueRepository,IRepository<InterestedParty> interestedPartyRepository,IContextIssuesAppService contextIssuesAppService,IRepository<OrganizationUnit, long> lookup_organizationUnitRepository,IRepository<ContextOfOrganization> contextOfOrganizationRepository)
        {
            _sectorsAppService = sectorsAppService;
            _contextOfOrganizationRepository = contextOfOrganizationRepository;
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _contextIssuesAppService = contextIssuesAppService;
            _interestedPartyRepository = interestedPartyRepository;
            _interestedPartyIssueRepository = interestedPartyIssueRepository;
            _contextIssueRepository = contextIssueRepository;
            _contextImpactRepository = contextImpactRepository;
        }
        [AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create, AppPermissions.Pages_ContextOfOrganizations_Edit)]
        public async Task<ActionResult> Index()
        {
            var viewModel = new CreateOrEditContextOfOrganizationViewModel()
            {
                //ContextOfOrganization = ContextOfOrganization,
                ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitForTableDropdown(),
            };


            return View(viewModel);
		}

        public async Task<PartialViewResult> GetDepartments(long Id)
        {
            var viewModel = new CreateOrEditContextOfOrganizationViewModel()
            {
                //ContextOfOrganization = ContextOfOrganization,
                ContextOrganizationUnitList = await _contextIssuesAppService.GetAllOrganizationUnitDepartmentsForTableDropdown(Id),
            };

            return PartialView("_GetDepartments", viewModel);
        }

        public async Task<PartialViewResult> GetCompanyInfo(long Id)
        {
            GetOrganizationUnitForEditOutput getOrganizationUnitForEditOutput;
            getOrganizationUnitForEditOutput = await _contextIssuesAppService.GetContextOfOrganization(Id);
            var viewModel = new CreateOrEditOrganizationUnitViewModel()
            {
                ContextOfOrganization = getOrganizationUnitForEditOutput.ContextOfOrganization,
                SectorsList= await _contextIssuesAppService.GetAllSector(),
            };

            return PartialView("_GetCompanyInfo", viewModel);
        }
        public async Task<PartialViewResult> ContextBook(int? id)
        {
            //ViewBag.Issue = (from ci in  _contextIssueRepository.GetAll()
            //             where ci.OrganizationUnitId == id
            //             let Impact =(from cm in  _contextImpactRepository.GetAll() where cm.ContextIssueId==ci.Id select cm).ToList()
            //             select new CreateOrEditContextIssueDto
            //             { 
            //             IssueTypeId=ci.IssueTypeId,
            //             ContextImpactList= ObjectMapper.Map<List<ContextImpactDto>>(Impact)

            //             }).ToList();
            //ViewBag.Parties = (from ci in _interestedPartyRepository.GetAll()
            //               where ci.OrganizationUnitId == id

            //             let Impact = (from cm in _interestedPartyIssueRepository.GetAll() where cm.InterestedPartyId == ci.Id select cm).ToList()
            //               select new CreateOrEditInterestedPartyDto
            //             {
            //                 InterestedPartyName = ci.InterestedPartyName,
            //                 InterestedPartyIssueList = ObjectMapper.Map<List<InterestedPartyIssueDto>>(Impact)

            //             }).ToList();
            //               if(ViewBag.Parties.Count==0)
            //{
            //    ViewBag.Parties = (from ci in _interestedPartyRepository.GetAll()

            //     let Impact = (from cm in _interestedPartyIssueRepository.GetAll() where cm.InterestedPartyId == ci.Id select cm).ToList()
            //     select new CreateOrEditInterestedPartyDto
            //     {
            //         InterestedPartyName = ci.InterestedPartyName,
            //         InterestedPartyIssueList = ObjectMapper.Map<List<InterestedPartyIssueDto>>(Impact)

            //     }).ToList();
            //}

            GetBIProcessForEditOutput getBIProcessForEditOutput;

            getBIProcessForEditOutput = await _contextIssuesAppService.GetAllBIProcess(id);

            var viewModel = new CreateOrEditBIProcessModalViewModel()
            {
                BIProcesses = getBIProcessForEditOutput.BIProcesses,
                RiskActivityId = id,
             //   RiskActivityActivity = Activityname,
            };


            return PartialView("_ContextBook", viewModel);
        }

        public ActionResult Setup()
        {

            var model = new ContextOfOrganizationViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        //[AbpMvcAuthorize(AppPermissions.Pages_ContextOfOrganizations_Create, AppPermissions.Pages_ContextOfOrganizations_Edit)]
        //			public async Task<ActionResult> CreateOrEdit(int? id)
        //			{
        //				GetContextOfOrganizationForEditOutput getContextOfOrganizationForEditOutput;

        //				if (id.HasValue){
        //					getContextOfOrganizationForEditOutput = await _contextOfOrganizationsAppService.GetContextOfOrganizationForEdit(new EntityDto { Id = (int) id });
        //				}
        //				else {
        //					getContextOfOrganizationForEditOutput = new GetContextOfOrganizationForEditOutput{
        //						ContextOfOrganization = new CreateOrEditContextOfOrganizationDto()
        //					};
        //				}

        //				var viewModel = new CreateOrEditContextOfOrganizationViewModel()
        //				{
        //					ContextOfOrganization = getContextOfOrganizationForEditOutput.ContextOfOrganization,                
        //				};

        //				return View(viewModel);
        //			}


        //     public async Task<ActionResult> ViewContextOfOrganization(int id)
        //     {
        //var getContextOfOrganizationForViewDto = await _contextOfOrganizationsAppService.GetContextOfOrganizationForView(id);

        //         var model = new ContextOfOrganizationViewModel()
        //         {
        //             ContextOfOrganization = getContextOfOrganizationForViewDto.ContextOfOrganization
        //         };

        //         return View(model);
        //     }


    }
}