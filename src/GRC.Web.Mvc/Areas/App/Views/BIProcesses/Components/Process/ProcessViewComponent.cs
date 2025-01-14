using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using Newtonsoft.Json;
using System.Data;
using GRC.DocumentControl;
using GRC.BCM.Dtos;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.BCM;
using GRC.Web.Areas.App.Models.BusinessImpacts;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Areas.App.Models.BIProcesses;

namespace GRC.Web.Areas.App.Views.BIProcesses.Components.Process
{
    public class ProcessViewComponent : GRCViewComponent
    {
        private readonly IBIGeneralsAppService _biGeneralsAppService;
        private readonly IBIProcessesAppService _biProcessesAppService;

        public ProcessViewComponent(IBIProcessesAppService biProcessesAppService,IBIGeneralsAppService biGeneralsAppService)
        {
            _biGeneralsAppService = biGeneralsAppService;
            _biProcessesAppService = biProcessesAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int Id, int Type, bool IsRisk = false)
        {


            ViewBag.IsRisk = IsRisk;
            ViewBag.Type = Type;

            if (IsRisk)
            {
                //if (Type == 1)
                //{
                //    List<CreateOrEditRiskPostMitigationDto> getRiskHazardForEditOutput;
                //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskPostMitigation(Id, Type);

                //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                //    {
                //        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Cause = getRiskHazardForEditOutput },


                //    };
                //    return View(viewModel);
                //}
                //else if (Type == 2)
                //{
                //    List<CreateOrEditRiskPostMitigationDto> getRiskHazardForEditOutput;
                //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskPostMitigation(Id, Type);

                //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                //    {
                //        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Consequence = getRiskHazardForEditOutput },

                //    };
                //    return View(viewModel);
                //}
                //else if (Type == 3)
                //{
                //    List<CreateOrEditRiskPostMitigationDto> getRiskHazardForEditOutput;
                //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskPostMitigation(Id, Type);

                //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                //    {
                //        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, PostMitigation = getRiskHazardForEditOutput },

                //    };
                //    return View(viewModel);
                //}
                //else if (Type == 4)
                //{
                //    List<CreateOrEditRiskControlDto> getRiskHazardForEditOutput;
                //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskControl(Id);

                //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                //    {
                //        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Control = getRiskHazardForEditOutput },

                //    };
                //    return View(viewModel);
                //}
                //else
                //{
                //    List<CreateOrEditRiskMitigationDto> getRiskHazardForEditOutput;
                //    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskMitigation(Id);

                //    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                //    {
                //        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Mitigation = getRiskHazardForEditOutput },

                //    };
                    return View();
                //}
            }
            else
            {
                GetBIProcessForEditOutput getBIProcessForEditOutput;
                getBIProcessForEditOutput = await _biProcessesAppService.GetProcessForView(Id);

                var viewModel = new CreateOrEditBIProcessModalViewModel()
                {
                    BIProcess = getBIProcessForEditOutput.BIProcess,

                };
                return View(viewModel);
            }
        }

      

	}
}


