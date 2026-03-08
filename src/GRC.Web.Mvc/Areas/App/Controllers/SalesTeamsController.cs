using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using GRC.Web.Areas.App.Models.SalesTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using GRC.LookUps;
using Abp.Application.Services.Dto;
using Abp.Extensions;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesTeams)]
    public class SalesTeamsController : GRCControllerBase
    {
        private readonly ISalesTeamsAppService _salesTeamsAppService;
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesTeamMember> _salesTeamMemberRepository;
        private readonly ITblTeamsAppService _tblTeamsAppService;

        public SalesTeamsController(
            ISalesTeamsAppService salesTeamsAppService,
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesTeamMember> salesTeamMemberRepository,
            ITblTeamsAppService tblTeamsAppService)
        {
            _salesTeamsAppService = salesTeamsAppService;
            _salesAreaRepository = salesAreaRepository;
            _salesTeamMemberRepository = salesTeamMemberRepository;
            _tblTeamsAppService = tblTeamsAppService;
        }

        public ActionResult Index()
        {
            var model = new SalesTeamsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesTeams_Create, AppPermissions.Pages_SalesTeams_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id, bool? isTeam = null)
        {
            GetSalesTeamForEditOutput getSalesTeamForEditOutput;

            if (id.HasValue)
            {
                getSalesTeamForEditOutput = await _salesTeamsAppService.GetSalesTeamForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesTeamForEditOutput = new GetSalesTeamForEditOutput
                {
                    SalesTeam = new CreateOrEditSalesTeamDto
                    {
                        IsTeam = isTeam ?? false
                    }
                };
            }

            var salesAreas = await _salesAreaRepository.GetAll()
                .Include(a => a.CountryFk)
                .Select(a => new SalesTeamAreaLookupDto
                {
                    Id = a.Id,
                    DisplayName = a.Name,
                    CountryId = a.CountryId,
                    CountryName = a.CountryFk != null ? a.CountryFk.name : null
                })
                .OrderBy(a => a.DisplayName)
                .ToListAsync();

            var countries = salesAreas
                .Where(a => a.CountryId.HasValue && a.CountryName != null)
                .Select(a => new SalesTeamCountryLookupDto { Id = a.CountryId.Value, DisplayName = a.CountryName })
                .GroupBy(c => c.Id)
                .Select(g => g.First())
                .OrderBy(c => c.DisplayName)
                .ToList();

            var selectedMemberIds = new List<long>();
            if (id.HasValue)
            {
                selectedMemberIds = await _salesTeamMemberRepository.GetAll()
                    .Where(m => m.SalesTeamId == id.Value)
                    .Select(m => m.UserId)
                    .ToListAsync();
            }

            var viewModel = new CreateOrEditSalesTeamModalViewModel()
            {
                SalesTeam = getSalesTeamForEditOutput.SalesTeam,
                UserName = getSalesTeamForEditOutput.UserName,
                SalesTeamUserList = await _salesTeamsAppService.GetAllUserForTableDropdown(),
                SalesAreaList = salesAreas,
                CountryList = countries,
                SelectedMemberIdsJson = JsonConvert.SerializeObject(selectedMemberIds),
                Manager = await _tblTeamsAppService.UserListWithDepartment(),
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}
