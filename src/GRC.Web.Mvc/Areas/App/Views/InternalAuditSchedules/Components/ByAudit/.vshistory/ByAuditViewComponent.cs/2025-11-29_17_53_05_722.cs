using Abp.Domain.Repositories;
using DevExpress.Web.FilterControl;
using GRC.Authorization.Users;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.ByAudit
{
    public class ByAuditViewComponent : GRCViewComponent
    {

        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;
        private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;

        private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
        private readonly IRepository<User, long> _userRepository;

        public ByAuditViewComponent(IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository,IRepository<User, long> userRepository,IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository ,IInternalAuditSchedulesAppService internalAuditSchedulesAppService)
        {
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;
            _internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
            _internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
            _userRepository = userRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId,bool IsList,int Type)
        {
            ViewBag.IsList = IsList;
            ViewBag.C = 0;
            ViewBag.N = 0;
            ViewData["PieChart"] = null;
            ViewBag.data = null;
            List<User> AuditTeam = null;

            if (auditPlanId != 0)
            {
                List<dynamic> data = await _internalAuditSchedulesAppService.GetByAudit(auditPlanId);


                if (data.Count() != 0 && data.Count() == 2)
                {
                    ViewBag.C = data.Select(c=>c.Percentage).FirstOrDefault();
                    ViewBag.N = data.Select(c => c.Percentage).LastOrDefault();
                    ViewBag.data = JsonConvert.SerializeObject(data);//(SP.FirstOrDefault(), Formatting.Indented);
                    ViewBag.AuditCountField = JsonConvert.SerializeObject(data.Select(c => c.Finding).ToArray());
                    ViewBag.AuditCount = JsonConvert.SerializeObject(data.Select(c => c.Percentage).ToArray());


                }
                var Auditor = (from u in await _userRepository.GetAllListAsync()
                               join ur in await _internalAuditPlanAuditorRepository.GetAllListAsync() on u.Id equals ur.AuditorId
                               where ur.InternalAuditPlanId == auditPlanId
                               select u).FirstOrDefault();
                AuditTeam = (from o in await _userRepository.GetAllListAsync()
                             join o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync() on o.Id equals o1.AuditTeamId
                             where  o1.InternalAuditPlanId == auditPlanId
                             select o).ToList();
                AuditTeam.Add(Auditor);

                var Checklist= (from cl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                               where cl.InternalAuditPlanId == auditPlanId && cl.Type== Type
                               select cl).FirstOrDefault();

                var clausesData = JsonConvert.DeserializeObject<ClausesData>(Checklist.JsonData);
                var model = new ChecklistTreeViewModel();
                 if (Type==1)
                {

                    model.ClauseTree = BuildTreeModel(clausesData, 1);
                   
                }
                else
                {
                    model.DepartmentTree = BuildTreeModel(clausesData, 2);

                }


                ViewBag.Checklist = Checklist;
                ViewBag.Auditor = AuditTeam;
            }
          

            return View();
        }




        private UnifiedTreeViewModel BuildTreeModel(ClausesData data, int type)
        {
            var model = new UnifiedTreeViewModel
            {
                Type = type
            };

            if (type == 1) // Clauses mode
            {
                model.RootText = "ISO Clauses";

                foreach (var clause in data.Clauses)
                {
                    var mainNode = new MainNode
                    {
                        Id = clause.Id,
                        Text = clause.MainClause
                    };

                    foreach (var subClause in clause.SubClauses)
                    {
                        var subNode = new SubNode
                        {
                            Id = subClause.Id,
                            Text = subClause.SubClauseText
                        };

                        foreach (var question in subClause.Questions)
                        {
                            subNode.Children.Add(new QuestionNode
                            {
                                Id = question.Id,
                                Text = question.QuestionText,
                                IsSelected = question.IsClauseSelected,
                                QuestionGuid = question.Id
                            });
                        }

                        mainNode.Children.Add(subNode);
                    }

                    model.Nodes.Add(mainNode);
                }
            }
            else // Departments/Processes mode (Type = 2)
            {
                model.RootText = "Departments & Processes";

                foreach (var department in data.Departments)
                {
                    var mainNode = new MainNode
                    {
                        Id = department.DepartmentId.ToString(),
                        Text = department.DepartmentName
                    };

                    foreach (var process in department.Processes)
                    {
                        var subNode = new SubNode
                        {
                            Id = process.ProcessId.ToString(),
                            Text = process.ProcessName
                        };

                        foreach (var question in process.Questions)
                        {
                            subNode.Children.Add(new QuestionNode
                            {
                                Id = question.Id,
                                Text = question.QuestionText,
                                IsSelected = false,
                                QuestionGuid = question.Id
                            });
                        }

                        mainNode.Children.Add(subNode);
                    }

                    model.Nodes.Add(mainNode);
                }
            }

            return model;
        }
        public class Percentage 
        {
            public string Percent { get; set; }

        }
        public class ChecklistTreeViewModel
        {
            public List<JsTreeNode> Nodes { get; set; } = new List<JsTreeNode>();
            public int TreeType { get; set; } // "clause" or "department"
        }

        public class JsTreeNode
        {
            public string id { get; set; }
            public string text { get; set; }
            public string type { get; set; } // "default", "question"
            public string questionGuid { get; set; }
            public State state { get; set; }
            public List<JsTreeNode> children { get; set; } = new List<JsTreeNode>();
        }

        public class State
        {
            public bool selected { get; set; }
            public bool opened { get; set; }
        }

        public class SelectedQuestionsRequest
        {
            public List<string> QuestionIds { get; set; } = new List<string>();
            public string TreeType { get; set; }
        }

        public class SelectedQuestionsResponse
        {
            public int TotalSelected { get; set; }
            public List<QuestionInfo> Questions { get; set; } = new List<QuestionInfo>();
        }

        public class QuestionInfo
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public string QuestionGuid { get; set; }
        }
        public class UnifiedTreeViewModel
        {
            public int Type { get; set; } // 1 for Clauses, 2 for Departments/Processes
            public string RootText { get; set; }
            public List<MainNode> Nodes { get; set; } = new List<MainNode>();
        }

        public class MainNode
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public List<SubNode> Children { get; set; } = new List<SubNode>();
        }

        public class SubNode
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public List<QuestionNode> Children { get; set; } = new List<QuestionNode>();
        }

        public class QuestionNode
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public bool IsSelected { get; set; }
            public string QuestionGuid { get; set; }
        }

        public class DualTreeViewModel
        {
            public UnifiedTreeViewModel ClauseTree { get; set; }
            public UnifiedTreeViewModel DepartmentTree { get; set; }
        }

        // JSON Data Models
        public class ClausesData
        {
            [JsonProperty("clauses")]
            public List<Clause> Clauses { get; set; } = new List<Clause>();

            [JsonProperty("departments")]
            public List<Department> Departments { get; set; } = new List<Department>();
        }

        public class Clause
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("mainClause")]
            public string MainClause { get; set; }

            [JsonProperty("subClauses")]
            public List<SubClause> SubClauses { get; set; } = new List<SubClause>();
        }

        public class SubClause
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("subClause")]
            public string SubClauseText { get; set; }

            [JsonProperty("questions")]
            public List<ClauseQuestion> Questions { get; set; } = new List<ClauseQuestion>();
        }

        public class ClauseQuestion
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("question")]
            public string QuestionText { get; set; }

            [JsonProperty("isClauseSelected")]
            public bool IsClauseSelected { get; set; }
        }

        public class Department
        {
            [JsonProperty("departmentId")]
            public int DepartmentId { get; set; }

            [JsonProperty("departmentName")]
            public string DepartmentName { get; set; }

            [JsonProperty("processes")]
            public List<Process> Processes { get; set; } = new List<Process>();
        }

        public class Process
        {
            [JsonProperty("processId")]
            public int ProcessId { get; set; }

            [JsonProperty("processName")]
            public string ProcessName { get; set; }

            [JsonProperty("questions")]
            public List<ProcessQuestion> Questions { get; set; } = new List<ProcessQuestion>();
        }

        public class ProcessQuestion
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("question")]
            public string QuestionText { get; set; }
        }

        public class SelectedQuestionsModel
        {
            public List<QuestionSelection> ClauseQuestions { get; set; } = new List<QuestionSelection>();
            public List<QuestionSelection> ProcessQuestions { get; set; } = new List<QuestionSelection>();
        }

        public class QuestionSelection
        {
            public string Id { get; set; }
            public string Text { get; set; }
            public string QuestionGuid { get; set; }
            public string Type { get; set; }
        }
    }
  
}
