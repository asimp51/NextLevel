using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.MRM.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.Web.Areas.App.Models.KeyResults;
using Nito.AsyncEx;
using GRC.Web.Areas.App.Models.Objectives;

namespace GRC.Web.Areas.App.Views.Shared.Components.KeyResults
{
    public class KeyResultsViewComponent : GRCViewComponent
    {
        private readonly IKeyResultsAppService _keyResultsAppService;
        private readonly IObjectivesAppService _objectivesAppService;


        public KeyResultsViewComponent(IKeyResultsAppService keyResultsAppService, IObjectivesAppService objectivesAppService)
        {
            _keyResultsAppService = keyResultsAppService;
            _objectivesAppService = objectivesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId)
        {
            var KR = await _objectivesAppService.GetKeyResults(MasterRecordId);
            ViewBag.MasterRecordId = MasterRecordId;
            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = new CreateOrEditObjectiveDto(),
                KeyResultUserList = await _keyResultsAppService.UserListWithDepartment(),
                KeyResults = KR.ToList(),
            };
           

            return View(viewModel);
        }
    }
}
