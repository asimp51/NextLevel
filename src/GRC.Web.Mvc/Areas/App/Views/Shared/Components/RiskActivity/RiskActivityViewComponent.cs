using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.OrganizationContext;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Areas.App.Models.Risks;
using GRC.ObjectiveManagement;
using System.Text.RegularExpressions;
using System;
using GRC.Improvement;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.BCM.Dtos;
using GRC.BCM;

namespace GRC.Web.Areas.App.Views.Shared.Components.RiskActivity
{
    public class RiskActivityViewComponent : GRCViewComponent
    {
        private readonly IRiskActivitiesAppService _riskActivitiesAppService;
        private readonly IRepository<ContextIssue> _contextIssueRepository;
        private readonly IRepository<ContextImpact> _contextImpactRepository;
        private readonly IRisksAppService _risksAppService;
        private readonly IObjectivesAppService _objectivesAppService;
        private readonly IRiskTypesAppService _riskTypesAppService;
        private readonly IProjectSubTypesAppService _projectSubTypesAppService;
        private readonly IBIProcessesAppService _biProcessesAppService;


        public RiskActivityViewComponent(IBIProcessesAppService biProcessesAppService,IProjectSubTypesAppService projectSubTypesAppService,IRiskTypesAppService riskTypesAppService, IObjectivesAppService objectivesAppService,IRisksAppService risksAppService,IRepository<ContextImpact> contextImpactRepository,IRepository<ContextIssue> contextIssueRepository,IRiskActivitiesAppService riskActivitiesAppService)
        {
            _riskActivitiesAppService = riskActivitiesAppService;
            _contextIssueRepository = contextIssueRepository;
            _contextImpactRepository = contextImpactRepository;
            _risksAppService = risksAppService;
            _objectivesAppService = objectivesAppService;
            _riskTypesAppService = riskTypesAppService;
            _projectSubTypesAppService = projectSubTypesAppService;
            _biProcessesAppService = biProcessesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? RiskId,int? TypeId,string RiskCode, int? CategoryId, int? DepartmentId=null, int?[] ObjectiveId=null,int?[] ImpactId=null, int?[] RiskTypeId=null, int? RiskProjectId = null, bool IsSelected=false,bool IsView=false, bool IsTree = false)
        {
            GetRiskActivityForViewDto getRiskActivityForViewDto = new GetRiskActivityForViewDto();
            ViewBag.IsContext = false;
            ViewBag.Id = RiskId;
            ViewBag.Json = string.Empty;
            ViewBag.IsView = IsView;
            ViewBag.IsTree = IsTree;
            ViewBag.RiskCode = RiskCode;
            ViewBag.IsProcess = false;

            if (RiskId == 0 && TypeId!=null && CategoryId!=null )
            {
                ViewBag.IsContext = true;
                var data =  (from cis in await _contextIssueRepository.GetAllListAsync()
                                          join cim in await _contextImpactRepository.GetAllListAsync() on cis.Id equals cim.ContextIssueId
                                          where cis.IssueTypeId == TypeId && cis.IssueCategoryId == CategoryId
                                          select new RiskActivityDto
                                          {
                                              Activity = cim.PositiveImapct
                                          }).ToList();
                if(data.Count>0)
                {
                    getRiskActivityForViewDto.RiskActivities = data;
                }
                else
                {
                    getRiskActivityForViewDto = await _riskActivitiesAppService.GetRiskActivity(RiskId);

                }

            }
            else if (DepartmentId != null)
            {
                ViewBag.IsProcess = true;
                GetBIProcessForEditOutput getBIProcessForEditOutput;
                long[] departmentArray = { (long)DepartmentId };
                getBIProcessForEditOutput = await _biProcessesAppService.GetAllBIProcess(departmentArray, null); 
                var data = (from o in getBIProcessForEditOutput.BIProcesses
                            select new RiskActivityDto
                            {
                                Activity = StripHTML(o.Title)
                            }).ToList();
                getRiskActivityForViewDto.RiskActivities = data;

            }
            else if (IsSelected && ImpactId !=null || ObjectiveId != null || RiskTypeId!=null)
            {
                ViewBag.IsContext = true;
                getRiskActivityForViewDto.RiskActivities = new List<RiskActivityDto>();
                if (ObjectiveId.Length >0)
                {
                    var getObjectiveForViewDto = await _objectivesAppService.LinkedObjective(ObjectiveId);
                    var data = (from o in getObjectiveForViewDto.Objectives
                                select new RiskActivityDto
                                {
                                    Activity = StripHTML(o.Description),
                                    RiskTypeId=2
                                }).ToList();
                    getRiskActivityForViewDto.RiskActivities.AddRange(data);
                }
               else if(ImpactId.Length > 0)
                { 
                var data = (from cim in await _contextImpactRepository.GetAllListAsync() 
                            where ImpactId.Contains(cim.Id) 
                          select new RiskActivityDto
                            {
                                Activity = cim.PositiveImapct,
                                RiskTypeId=3
                            }).ToList();
                
                    getRiskActivityForViewDto.RiskActivities.AddRange(data);
                }
               else if (RiskTypeId.Length > 0)
                {
                    var data = await _riskTypesAppService.GetAllType(RiskTypeId);
                                    

                        getRiskActivityForViewDto.RiskActivities.AddRange(data);
                    
                   
                }

                else if (RiskProjectId !=null)
                {


                    var data = await _projectSubTypesAppService.GetAllProject(RiskProjectId);


                    getRiskActivityForViewDto.RiskActivities.AddRange(data);

                }

                //else
                //{
                //    getRiskActivityForViewDto = await _riskActivitiesAppService.GetRiskActivity(RiskId);

                //}

            }

            //else if(IsView)
            // {
            //     var getRiskActivityForViewDto1 = await _risksAppService.RiskRegister(new int[] { (int)RiskId });
            //     //Parent pr = new Parent();

            //     //foreach (var itm in getRiskActivityForViewDto1.Risks)
            //     //{
            //     //    pr.name = itm.Title;
            //     //    pr.children = new List<Parent>();
            //     //    foreach (var itm1 in itm.RiskActivities)
            //     //    {
            //     //        Parent ac = new Parent();
            //     //        ac.name = itm1.Activity;
            //     //        pr.children.Add(ac);
            //     //        ac.children = new List<Parent>();
            //     //        foreach (var itm2 in itm1.RiskHazards)
            //     //        {
            //     //            Parent rh = new Parent();
            //     //            rh.name = itm2.Description;
            //     //            ac.children.Add(rh);
            //     //            rh.children = new List<Parent>();
            //     //            foreach (var itm3 in itm2.RiskControls)
            //     //            {
            //     //                Parent rc = new Parent();
            //     //                rc.name = itm3.Description;
            //     //                rh.children.Add(rc);
            //     //            }
            //     //        }
            //     //    }

            //     //}
            //     //ViewBag.Json = JsonConvert.SerializeObject(pr, Formatting.Indented);
            // }
            else if(IsTree)
            {
                var getRiskActivityForViewDto1 = await _risksAppService.RiskRegister(new int[] { (int)RiskId });
                // Build flat array for Highcharts treegraph: [{id, parent, name, level}]
                var nodes = new List<TreeNode>();
                int nodeId = 0;

                foreach (var itm in getRiskActivityForViewDto1.Risks)
                {
                    var riskNodeId = "r_" + (nodeId++);
                    nodes.Add(new TreeNode { id = riskNodeId, parent = "", name = itm.Title ?? "", level = 0 });

                    foreach (var itm1 in itm.RiskActivities)
                    {
                        var actNodeId = "a_" + (nodeId++);
                        nodes.Add(new TreeNode { id = actNodeId, parent = riskNodeId, name = itm1.Activity ?? "", level = 1 });

                        foreach (var itm2 in itm1.RiskHazards)
                        {
                            var hazNodeId = "h_" + (nodeId++);
                            nodes.Add(new TreeNode { id = hazNodeId, parent = actNodeId, name = itm2.Description ?? "", level = 2 });

                            foreach (var itm3 in itm2.RiskControls)
                            {
                                var ctrlNodeId = "c_" + (nodeId++);
                                nodes.Add(new TreeNode { id = ctrlNodeId, parent = hazNodeId, name = itm3.Description ?? "", level = 3 });
                            }
                        }
                    }
                }
                ViewBag.Json = JsonConvert.SerializeObject(nodes, Formatting.Indented);
            }
            
            else
            {
                getRiskActivityForViewDto = await _riskActivitiesAppService.GetRiskActivity(RiskId);

            }
            var model = new RiskActivityViewModel()
            {
                RiskActivities = getRiskActivityForViewDto.RiskActivities

            };
            return View(model);
        }
        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }
        public class Parent
        {
            public string name { get; set; }
            public List<Parent> children { get; set; }
        }

        public class TreeNode
        {
            public string id { get; set; }
            public string parent { get; set; }
            public string name { get; set; }
            public int level { get; set; }
        }
    }
}
