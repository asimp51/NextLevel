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
using System.Data.Entity.Core.Metadata.Edm;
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
            ViewBag.Type = Type;
            ViewBag.PlanId = auditPlanId;
            ViewBag.InternalAuditPlanCLId = null;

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
                               where cl.InternalAuditPlanId == auditPlanId 
                               select cl).FirstOrDefault();
                ViewBag.InternalAuditPlanCLId = Checklist.Id;
                if (Checklist?.JsonData != null)
                {
                    // Auto-detect JSON structure type (segregated arrays, not wrapper object)
                    var checklistData = new ChecklistData();
                    var jsonTrimmed = Checklist.JsonData.Trim();
                    bool isClauseBased = jsonTrimmed.Contains("\"mainClause\"") || jsonTrimmed.Contains("\"subClauses\"");
                    bool isProcessBased = jsonTrimmed.Contains("\"departmentId\"") || jsonTrimmed.Contains("\"processes\"");

                    if (isClauseBased)
                    {
                        // JSON is array of clauses only
                        checklistData.Clauses = JsonConvert.DeserializeObject<List<Clause>>(Checklist.JsonData);
                        checklistData.Departments = new List<Department>();
                    }
                    else if (isProcessBased)
                    {
                        // JSON is array of departments only
                        checklistData.Departments = JsonConvert.DeserializeObject<List<Department>>(Checklist.JsonData);
                        checklistData.Clauses = new List<Clause>();
                    }

                    ViewBag.Checklist = checklistData;
                    ViewBag.ChecklistType = isClauseBased ? "clause" : "department";
                }
                else
                {
                    ViewBag.Checklist = null;
                    ViewBag.ChecklistType = null;
                }
                ViewBag.Auditor = AuditTeam;
            }
          

            return View();
        }




        public class Percentage 
        {
            public string Percent { get; set; }

        }

        public class ChecklistData
        {
            [JsonProperty("clauses")]
            public List<Clause> Clauses { get; set; } = new List<Clause>();

            [JsonProperty("departments")]
            public List<Department> Departments { get; set; } = new List<Department>();
        }

        public class Clause
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("mainClause")]
            public string MainClause { get; set; }

            [JsonProperty("subClauses")]
            public List<SubClause> SubClauses { get; set; } = new List<SubClause>();
        }

        public class SubClause
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("subClause")]
            public string SubClauseText { get; set; }

            [JsonProperty("questions")]
            public List<Question> Questions { get; set; } = new List<Question>();
        }

        public class Question
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("question")]
            public string QuestionText { get; set; }

            [JsonProperty("isClauseSelected")]
            public bool IsClauseSelected { get; set; }
        }

        public class Department
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

            [JsonProperty("departmentId")]
            public int DepartmentId { get; set; }

            [JsonProperty("departmentName")]
            public string DepartmentName { get; set; }

            [JsonProperty("processes")]
            public List<Process> Processes { get; set; } = new List<Process>();
        }

        public class Process
        {
            [JsonProperty("id")]
            public int? NumericId { get; set; }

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
            public int? NumericId { get; set; }

            [JsonProperty("guid")]
            public string Id { get; set; }

            [JsonProperty("question")]
            public string QuestionText { get; set; }
        }

    }
  
}
