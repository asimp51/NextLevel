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
using GRC.Web.Areas.App.Models.BCMatrixes;
using DevExpress.XtraSpreadsheet.Model;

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
                if (Type == 1)
                {
                    List<CreateOrEditBIVendorDto> getBIVendorForEditOutput;
                    getBIVendorForEditOutput = await _biGeneralsAppService.GetVendors(Id);

                    var viewModel = new CreateOrEditBIProcessModalViewModel()
                    {
                        BIProcess = new CreateOrEditBIProcessDto { Id = Id, Vendor = getBIVendorForEditOutput },

                        BIVendorVendorList = await _biGeneralsAppService.GetAllVendorForTableDropdown(),

                    };
                    return View(viewModel);
                }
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
                var headers = await _biGeneralsAppService.GetAllBCCriticality();
                var Matrix = JsonConvert.DeserializeObject<List<MatrixData>>(await _biGeneralsAppService.GetBCMatrix());
                int numberOfColumns = headers.Count; // Based on the number of columns in your result table  

                var data = Matrix
            .GroupBy(c => c.Consequences)
            .Select(g => new MatrixData
            {
                Consequences = g.Key,
                Scores = g.OrderBy(c => c.Score).Select(c => c.Score).ToList()
            })
            .ToList();
                var result = data
           .SelectMany(md => md.Consequences.Select(c => new { c.ConsequenceType, Score = md.Scores.FirstOrDefault() }))
           .GroupBy(x => x.ConsequenceType)
           .Select(g => new ResultData
           {
               ConsequenceType = g.Key.Trim(),
               Scores = g.OrderBy(x => x.Score).Select(x => (int)x.Score).ToList(),
               Scores1 = g.OrderBy(x => x.Score).Select(x => (int)x.Score).ToList()
           })
           .ToList();

                var result1 = result.Select(d => new ResultData
                {
                    ConsequenceType = d.ConsequenceType,
                    Scores = Enumerable.Repeat(1, numberOfColumns).ToList(),
                    Scores1=d.Scores1
                }).ToList();
                var colorMapping = Matrix
           .Select(c => new { c.Score, c.Color })
           .Distinct()
           .ToDictionary(c => c.Score, c => c.Color);
                var jsonData = JsonConvert.SerializeObject(result1);
                var jsonHeaders = JsonConvert.SerializeObject(headers);
                var jsonColorMapping = JsonConvert.SerializeObject(colorMapping);

                ViewBag.Data = jsonData;
                ViewBag.Headers = jsonHeaders;
                ViewBag.ColorMapping = jsonColorMapping;
                var viewModel = new CreateOrEditBIProcessModalViewModel()
                {
                    BIProcess = getBIProcessForEditOutput.BIProcess,
                    BIGeneral = await _biGeneralsAppService.GetBIGeneralForEdit(Id) ,
                    BIGeneralUserList = await _biGeneralsAppService.GetAllUserForTableDropdown(),
                    BIGeneralTeamList = await _biGeneralsAppService.GetAllTblTeamForTableDropdown(),
                    BIVendorVendorList = await _biGeneralsAppService.GetAllVendorForTableDropdown(),
                    BusinessImpactOrganizationUnitList = await _biGeneralsAppService.GetAllOrganizationUnitForTableDropdown(),
                    BCResources = await _biGeneralsAppService.GetBCAllResource(),


                };
                return View(viewModel);
            }
        }

      

	}
}


