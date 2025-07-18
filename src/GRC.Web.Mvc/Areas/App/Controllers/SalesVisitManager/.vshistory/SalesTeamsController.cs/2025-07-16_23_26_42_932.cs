using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using GRC.Web.Controllers;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dto;

namespace GRC.Web.Areas.App.Controllers.SalesVisitManager
{
    [Area("App")]
    [AbpMvcAuthorize]
    public class SalesTeamsController : GRCControllerBase
    {
        private readonly ISalesTeamsAppService _salesTeamsAppService;

        public SalesTeamsController(ISalesTeamsAppService salesTeamsAppService)
        {
            _salesTeamsAppService = salesTeamsAppService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> CreateOrEditModal(int? id)
        {
            var model = new CreateOrEditSalesTeamModalViewModel();
            
            if (id.HasValue)
            {
                model.SalesTeam = await _salesTeamsAppService.GetSalesTeam(id.Value);
            }
            else
            {
                model.SalesTeam = new SalesTeamDto();
            }

            return PartialView("_CreateOrEditModal", model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrEdit(SalesTeamDto input)
        {
            if (input.Id == 0)
            {
                await _salesTeamsAppService.CreateSalesTeam(input);
            }
            else
            {
                await _salesTeamsAppService.UpdateSalesTeam(input);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _salesTeamsAppService.DeleteSalesTeam(id);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> GetSalesTeams(PagedAndSortedResultRequestDto input)
        {
            var result = await _salesTeamsAppService.GetSalesTeams(input);
            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetSalesTeamsLookup()
        {
            var result = await _salesTeamsAppService.GetSalesTeamsLookup();
            return Json(result);
        }
    }

    public class CreateOrEditSalesTeamModalViewModel
    {
        public SalesTeamDto SalesTeam { get; set; }
    }
}