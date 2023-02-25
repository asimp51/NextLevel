using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskListing
{
    public class RiskListingViewComponent : GRCViewComponent
    {
        private readonly IRisksAppService _risksAppService;


        public RiskListingViewComponent(IRisksAppService risksAppService)
        {
            _risksAppService = risksAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int count)
        {
            GetAllRisksInput input = new GetAllRisksInput();
            var filteredRisks = await _risksAppService.GetAll(input);
           
            return View(filteredRisks);
        }
    }
}
