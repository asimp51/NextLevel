using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Nito.AsyncEx;
using GRC.KPIManagement.Dtos;
using GRC.Web.Areas.App.Models.KPIs;
using GRC.KPIManagement;

namespace GRC.Web.Areas.App.Views.Shared.Components.KPIData
{
    public class KPIDataViewComponent : GRCViewComponent
    {

        private readonly IKPIsAppService _kpIsAppService;

        public KPIDataViewComponent(IKPIsAppService kpIsAppService)
        {
            _kpIsAppService = kpIsAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId)
        {


            var viewModel = new CreateOrEditKPIModalViewModel()
            {
                KPI = getKPIForEditOutput.KPI,
                OrganizationUnitDisplayName = getKPIForEditOutput.OrganizationUnitDisplayName,
                KPIOrganizationUnitList = await _kpIsAppService.GetAllOrganizationUnitForTableDropdown(),
                KPIlistUserList = await _kpIsAppService.UserListWithDepartment(),
                KPICategoryList = await _kpIsAppService.GetAllKPICategoryForTableDropdown(),
            };
            return View(viewModel);
        }
    }
}
