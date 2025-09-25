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
        private readonly IBCResourcesAppService _bcResourcesAppService;

        public ProcessViewComponent(IBIProcessesAppService biProcessesAppService, IBIGeneralsAppService biGeneralsAppService, IBCResourcesAppService bcResourcesAppService)
        {
            _biGeneralsAppService = biGeneralsAppService;
            _biProcessesAppService = biProcessesAppService;
            _bcResourcesAppService = bcResourcesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int Id, int Type, bool IsRisk = false)
        {


            ViewBag.IsRisk = IsRisk;
            ViewBag.Type = Type;

                GetBIProcessForEditOutput getBIProcessForEditOutput;
                getBIProcessForEditOutput = await _biProcessesAppService.GetProcessForView(Id);
                var headers = await _biGeneralsAppService.GetAllBCCriticality();
                var Matrix = JsonConvert.DeserializeObject<List<MatrixData>>(await _biGeneralsAppService.GetBCMatrix());
                int numberOfColumns = headers.Count; // Based on the number of columns in your result table  

                // Find the RTO level (the level where RTO = true)
                var rtoLevel = Matrix.FirstOrDefault(m => m.RTO);
                int rtoScore = rtoLevel?.Score ?? 0;

                var data = Matrix
            .GroupBy(c => c.Consequences)
            .Select(g => new MatrixData
            {
                Consequences = g.Key,
                Scores = g.OrderBy(c => c.Score).Select(c => c.Score).ToList(),
                RTO = g.Any(c => c.RTO) // Mark if this group contains the RTO level
            })
            .ToList();
                var result = data
           .SelectMany(md => md.Consequences.Select(c => new { c.ConsequenceType, Score = md.Scores.FirstOrDefault(), HasRTO = md.RTO }))
           .GroupBy(x => x.ConsequenceType)
           .Select(g => new ResultData
           {
               ConsequenceType = g.Key.Trim(),
               Scores = g.OrderBy(x => x.Score).Select(x => (int)x.Score).ToList(),
               Scores1 = g.OrderBy(x => x.Score).Select(x => (int)x.Score).ToList(),
               HasRTO = g.Any(x => x.HasRTO)
           })
           .ToList();

                var result1 = result.Select(d => new ResultData
                {
                    ConsequenceType = d.ConsequenceType,
                    Scores = Enumerable.Repeat(1, numberOfColumns).ToList(),
                    Scores1=d.Scores1,
                    HasRTO = d.HasRTO
                }).ToList();
                var colorMapping = Matrix
           .Select(c => new { c.Score, c.Color })
           .Distinct()
           .ToDictionary(c => c.Score, c => c.Color);
                
                // Add RTO information to ViewBag
                var rtoInfo = new { Score = rtoScore, Level = rtoLevel?.Level ?? "", HasRTO = rtoLevel != null };
                
                var jsonData = JsonConvert.SerializeObject(result1);
                var jsonHeaders = JsonConvert.SerializeObject(headers);
                var jsonColorMapping = JsonConvert.SerializeObject(colorMapping);
                var jsonRtoInfo = JsonConvert.SerializeObject(rtoInfo);

                ViewBag.Data = jsonData;
                ViewBag.Headers = jsonHeaders;
                ViewBag.ColorMapping = jsonColorMapping;
                ViewBag.RTOInfo = jsonRtoInfo;
                
                // Get BIGeneral data for edit mode
                var biGeneralData = await _biGeneralsAppService.GetBIGeneralForEdit(Id);
                
                // Check if we have existing ResourcesJson data (edit mode) or need to load subcategories (new mode)
                if (!string.IsNullOrEmpty(biGeneralData.ResourcesJson))
                {
                    try
                    {
                        // Validate and properly escape JSON for HTML rendering
                        var testParse = JsonConvert.DeserializeObject(biGeneralData.ResourcesJson);

                        // Use proper JSON serialization to ensure safe HTML rendering
                        ViewBag.ResourcesJsonData = JsonConvert.SerializeObject(testParse);
                        ViewBag.IsEditMode = true;
                    }
                    catch (JsonException ex)
                    {
                        // Invalid JSON, fall back to new mode
                        ViewBag.IsEditMode = false;
                        // Log the error for debugging
                        Logger.Warn($"Invalid ResourcesJson for BIProcess {Id}: {ex.Message}");
                    }
                }
                else
                {
                    // New mode: Get subcategories for all resource categories
                    var bcResources = await _biGeneralsAppService.GetBCAllResource();
                    var allResourceSubcategories = new Dictionary<string, List<string>>();
                    
                    foreach (var resource in bcResources)
                    {
                        if (!string.IsNullOrEmpty(resource.ResourceCategory))
                        {
                            var subcategories = await _bcResourcesAppService.GetSubcategoriesByResourceCategory(resource.ResourceCategory);
                            allResourceSubcategories[resource.ResourceCategory] = subcategories;
                        }
                    }
                    
                    ViewBag.AllResourceSubcategories = JsonConvert.SerializeObject(allResourceSubcategories);
                    ViewBag.IsEditMode = false;
                }
                
                var viewModel = new CreateOrEditBIProcessModalViewModel()
                {
                    BIProcess = getBIProcessForEditOutput.BIProcess,
                    BIGeneral = biGeneralData,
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


