using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditReport
{
    public class AuditStatsViewComponent : GRCViewComponent
    {
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;
        private readonly IPerRequestSessionCache _sessionCache;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<AuditQuestion> _auditQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

        private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
        private readonly IRepository<InternalAuditScheduleDepartments> _internalAuditScheduleDepartmentsRepository;
        private readonly IRepository<InternalAuditScheduleAuditCriterias> _internalAuditScheduleAuditCriteriasRepository;
        private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTAuditCriteria> _ltAuditCriteriaRepository;
        private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<AuditFinding> _auditFindingRepository;

        public AuditStatsViewComponent(IRepository<AuditFinding> auditFindingRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository, IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlan> internalAuditPlanRepository, IRepository<LTAuditCriteria> ltAuditCriteriaRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<LTAuditType> ltAuditTypeRepository, IRepository<InternalAuditScheduleAuditCriterias> internalAuditScheduleAuditCriteriasRepository, IRepository<InternalAuditScheduleDepartments> internalAuditScheduleDepartmentsRepository, IRepository<InternalAuditSchedule> internalAuditScheduleRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<AuditQuestion> auditQuestionRepository, IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository, IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository)
        {
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanRepository = internalAuditPlanRepository;
            _ltAuditCriteriaRepository = ltAuditCriteriaRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _ltAuditTypeRepository = ltAuditTypeRepository;
            _internalAuditScheduleAuditCriteriasRepository = internalAuditScheduleAuditCriteriasRepository;
            _internalAuditScheduleDepartmentsRepository = internalAuditScheduleDepartmentsRepository;
            _internalAuditScheduleRepository = internalAuditScheduleRepository;
            _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistDetailRepository = checklistDetailRepository;
            _auditQuestionRepository = auditQuestionRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _userRepository = userRepository;
            _sessionCache = sessionCache;
            _auditFindingRepository = auditFindingRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewBag.Major = 0;
            ViewBag.Minor = 0;
            ViewBag.Active = 0;
            ViewBag.Completed = 0;
            ViewBag.Supplier = 0;
            ViewBag.Customer = 0;
            ViewBag.Internal = 0;
            ViewBag.Operational = 0;
            ViewBag.Financial = 0;
            ViewBag.External = 0;
            Chart chart = new Chart();
            Data datalist = new Data();
            var Classification = (from acl in await _auditFindingRepository.GetAllListAsync()
                                  where acl.CreationTime <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                                  group acl by acl.Classification into bGroup
                                  orderby bGroup.Key
                                  select new
                                  {
                                      Count = bGroup.Count(),
                                      Classification = bGroup.Key
                                  }).ToList();
            if (Classification.Count != 0)
            {
                ViewBag.Major = Classification[0].Count;//Classification.Where(c => c.Classification == 1 || c.Classification == 2).Select(c => c.Count);
                ViewBag.Minor = Classification[1].Count;
            }

            var AuditData = (from acl in await _internalAuditScheduleRepository.GetAllListAsync()
                                 // where acl.CreationTime <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                             group acl by new { acl.Status, acl.AuditTypeId, acl.Date.Month } into bGroup
                             //    orderby bGroup.Key
                             select new
                             {
                                 Count = bGroup.Count(),
                                 Status = bGroup.Key.Status,
                                 Type = bGroup.Key.AuditTypeId,
                                 Month = bGroup.Key.Month
                             }).ToList();
            if (AuditData.Count != 0)
            {
                ViewBag.Active = AuditData.Where(c => c.Status != 6).Select(c => c.Count).Count();
                ViewBag.Completed = AuditData.Where(c => c.Status == 6).Select(c => c.Count).Count();
                ViewBag.Supplier = AuditData.Where(c => c.Type == 4).Select(c => c.Count).Count();
                ViewBag.Customer = AuditData.Where(c => c.Type == 5 || c.Type == 6).Select(c => c.Count).Count();
                ViewBag.Internal = AuditData.Where(c => c.Type == 1).Select(c => c.Count).Count();
                ViewBag.Operational = AuditData.Where(c => c.Type == 2).Select(c => c.Count).Count();
                ViewBag.Financial = AuditData.Where(c => c.Type == 3).Select(c => c.Count).Count();
                ViewBag.External = AuditData.Where(c => c.Type == 6).Select(c => c.Count).Count();
              
                chart.Type = Enums.ChartType.Bar;
                string[] Type = { "Internal Audit", "Operational Audit", "Financial Audit", "Supply Chain Audit", "Customer Audit", "External Audit" };


                
                var labels = new List<KeyValuePair<int, string>> {
                    new KeyValuePair<int,string>(1,"January"),
                    new KeyValuePair<int,string>(2,"February"),
                    new KeyValuePair<int,string>(3,"March"),
                    new KeyValuePair<int,string>(4,"April"),
                    new KeyValuePair<int,string>(5,"May"),
                    new KeyValuePair<int,string>(6,"June"),
                    new KeyValuePair<int,string>(7,"July"),
                    new KeyValuePair<int,string>(8,"August"),
                    new KeyValuePair<int,string>(9,"September"),
                    new KeyValuePair<int,string>(10,"October"),
                    new KeyValuePair<int,string>(11,"November"),
                    new KeyValuePair<int,string>(12,"December")
                };
                datalist.Labels = new List<string>() { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
                datalist.Datasets = new List<Dataset>();
                int i = 1;
                foreach (var itmt in Type)
                {
                    var data = new List<double?>();

                    foreach (var itm in labels)
                    {


                        var month = AuditData.Where(x => x.Month == itm.Key && x.Type == i).FirstOrDefault();
                        if (month != null)
                        {
                            var totalData = AuditData.Where(x => x.Month == itm.Key && x.Type == i).FirstOrDefault().Count;
                            data.Add(totalData);
                        }
                        else
                        {
                            data.Add(0);
                        }
                      

                    }
                    if (i == 1)
                    {
                        BarDataset dataset = new BarDataset()
                        {
                            Label = itmt,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                {
                    ChartColor.FromRgba(54, 162, 235, 0.2),
                  
                },
                            BorderColor = new List<ChartColor>
                {
                    ChartColor.FromRgb(54, 162, 235),
                   
                },
                            BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    else if (i == 2)
                    {
                        BarDataset dataset = new BarDataset()
                        {
                            Label = itmt,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                {
                    ChartColor.FromRgba(255, 99, 132, 0.2),
                  
                },
                            BorderColor = new List<ChartColor>
                {
                    ChartColor.FromRgb(255, 99, 132),
                   
                },
                            BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    else if (i == 3)
                    {
                        BarDataset dataset = new BarDataset()
                        {
                            Label = itmt,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                {
                    
                    ChartColor.FromRgba(255, 206, 86, 0.2),
                  
                },
                            BorderColor = new List<ChartColor>
                {
                 
                    ChartColor.FromRgb(255, 206, 86),
                   
                },
                            BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    else if (i == 4)
                    {
                        BarDataset dataset = new BarDataset()
                        {
                            Label = itmt,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                {
                   
                    ChartColor.FromRgba(75, 192, 192, 0.2),
                 
                },
                            BorderColor = new List<ChartColor>
                {
                   
                    ChartColor.FromRgb(75, 192, 192),
                   
                },
                            BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    else if (i == 5)
                    {
                        BarDataset dataset = new BarDataset()
                        {
                            Label = itmt,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                {
                   
                    ChartColor.FromRgba(153, 102, 255, 0.2),
                },
                            BorderColor = new List<ChartColor>
                {
                   
                    ChartColor.FromRgb(153, 102, 255),
                },
                            BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    else 
                    {
                        BarDataset dataset = new BarDataset()
                        {
                            Label = itmt,
                            Data = new List<double?>(data.ToArray()),
                            BackgroundColor = new List<ChartColor>
                {
                   
                    ChartColor.FromRgba(255, 159, 64, 0.2)
                },
                            BorderColor = new List<ChartColor>
                {
                  
                    ChartColor.FromRgb(255, 159, 64)
                },
                            BorderWidth = new List<int>() { 1 }
                        };
                        datalist.Datasets.Add(dataset);

                    }
                    i++;
                }
            }
       
          
              chart.Data = datalist;
         

            var options = new Options
            {
                Scales = new Scales()
            };

            var scales = new Scales
            {
                YAxes = new List<Scale>
                {
                    new CartesianScale
                    {
                        Ticks = new CartesianLinearTick
                        {
                            BeginAtZero = true
                        }
                    }
                },
                XAxes = new List<Scale>
                {
                    new BarScale
                    {
                        BarPercentage = 0.5,
                        BarThickness = 6,
                        MaxBarThickness = 8,
                        MinBarLength = 2,
                        GridLines = new GridLine()
                        {
                            OffsetGridLines = true
                        }
                    }
                }
            };

            options.Scales = scales;

            chart.Options = options;

            chart.Options.Layout = new Layout
            {
                Padding = new Padding
                {
                    PaddingObject = new PaddingObject
                    {
                        Left = 10,
                        Right = 12
                    }
                }
            };

            ViewData["BarChart"] = chart;

            return await Task.FromResult((IViewComponentResult)View());
        }

    }
      
 }


