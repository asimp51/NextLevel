using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using Chilkat;
using DevExpress.Office.Utils;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskHazards;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace GRC.Web.Areas.App.Views.RiskHazards.Components.Risk
{
    public class RiskViewComponent : GRCViewComponent
    {
        private readonly IRiskHazardsAppService _riskHazardsAppService;

        public RiskViewComponent(IRiskHazardsAppService riskHazardsAppService)
        {
            _riskHazardsAppService = riskHazardsAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int Id  , int Type ,bool IsRisk=false)
        {
            ViewBag.IsRisk = IsRisk;
            ViewBag.Type = Type;

            if (IsRisk)
            {
                if(Type==1)
                {
                    List<CreateOrEditRiskPostMitigationDto> getRiskHazardForEditOutput;
                    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskPostMitigation(Id, Type);

                    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                    {
                        RiskHazard = new CreateOrEditRiskHazardDto { Id= Id, Cause= getRiskHazardForEditOutput },

                                            
                    };
                    return View(viewModel);
                }
                else if (Type == 2)
                {
                    List<CreateOrEditRiskPostMitigationDto> getRiskHazardForEditOutput;
                    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskPostMitigation(Id, Type);

                    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                    {
                        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Consequence = getRiskHazardForEditOutput },

                    };
                    return View(viewModel);
                }
                else if (Type == 3)
                {
                    List<CreateOrEditRiskPostMitigationDto> getRiskHazardForEditOutput;
                    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskPostMitigation(Id, Type);

                    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                    {
                        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, PostMitigation = getRiskHazardForEditOutput },

                    };
                    return View(viewModel);
                }
                else if (Type == 4)
                {
                    List<CreateOrEditRiskControlDto> getRiskHazardForEditOutput;
                    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskControl(Id);

                    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                    {
                        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Control = getRiskHazardForEditOutput },

                    };
                    return View(viewModel);
                }
                else
                {
                    List<CreateOrEditRiskMitigationDto> getRiskHazardForEditOutput;
                    getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskMitigation(Id);

                    var viewModel = new CreateOrEditRiskHazardModalViewModel()
                    {
                        RiskHazard = new CreateOrEditRiskHazardDto { Id = Id, Mitigation = getRiskHazardForEditOutput },

                    };
                    return View(viewModel);
                }
            }
            else
            {
                GetRiskHazardForEditOutput getRiskHazardForEditOutput;
                getRiskHazardForEditOutput = await _riskHazardsAppService.GetRiskHazardForView(Id);

                var viewModel = new CreateOrEditRiskHazardModalViewModel()
                {
                    RiskHazard = getRiskHazardForEditOutput.RiskHazard,
                    RiskImpactTitle = getRiskHazardForEditOutput.RiskImpactTitle,
                    RiskTypeTitle = getRiskHazardForEditOutput.RiskHazard.RiskTypeTitle,
                   Currency = getRiskHazardForEditOutput.Currency,
                   ELVList = getRiskHazardForEditOutput.ELVList,
                   OrganizationUnitId = getRiskHazardForEditOutput.OrganizationUnitId,
                    RiskHazardRiskImpactList = await _riskHazardsAppService.GetAllRiskImpactForTableDropdown(),
                    RiskHazardRiskTypeList = await _riskHazardsAppService.GetAllRiskTypeForTableDropdown(getRiskHazardForEditOutput.RiskHazard.RiskActivityId),
                    Participant = await _riskHazardsAppService.UserListWithDepartment(),

                };
                return View(viewModel);
            }
            
        }
    }
}
