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

// ✅ REFACTORED: Now uses strongly-typed ByAuditViewModel instead of ViewBag dynamic types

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
        public async Task<IViewComponentResult> InvokeAsync(int auditPlanId, bool IsList, int Type)
        {
            // ✅ Create strongly-typed model instead of ViewBag
            var model = new ByAuditViewModel
            {
                IsList = IsList,
                Type = Type,
                AuditPlanId = auditPlanId,
                CompliantPercentage = 0,
                NonCompliantPercentage = 0
            };

            if (auditPlanId != 0)
            {
                List<object> data = await _internalAuditSchedulesAppService.GetByAudit(auditPlanId);

                if (data.Count == 2)
                {
                    // Use reflection to access properties
                    var compliantType = data[0].GetType();
                    var compliantPercentageProp = compliantType.GetProperty("Percentage");
                    var compliantFindingProp = compliantType.GetProperty("Finding");

                    var nonCompliantType = data[1].GetType();
                    var nonCompliantPercentageProp = nonCompliantType.GetProperty("Percentage");
                    var nonCompliantFindingProp = nonCompliantType.GetProperty("Finding");

                    if (compliantPercentageProp != null && nonCompliantPercentageProp != null)
                    {
                        model.CompliantPercentage = Convert.ToDecimal(compliantPercentageProp.GetValue(data[0]));
                        model.NonCompliantPercentage = Convert.ToDecimal(nonCompliantPercentageProp.GetValue(data[1]));
                        model.ChartDataJson = JsonConvert.SerializeObject(data);
                        model.AuditCountFieldJson = JsonConvert.SerializeObject(new[]
                        {
            compliantFindingProp?.GetValue(data[0])?.ToString(),
            nonCompliantFindingProp?.GetValue(data[1])?.ToString()
        });
                        model.AuditCountJson = JsonConvert.SerializeObject(new[]
                        {
            compliantPercentageProp.GetValue(data[0]),
            nonCompliantPercentageProp.GetValue(data[1])
        });
                    }
                }

                var Auditor = (from u in await _userRepository.GetAllListAsync()
                               join ur in await _internalAuditPlanAuditorRepository.GetAllListAsync() on u.Id equals ur.AuditorId
                               where ur.InternalAuditPlanId == auditPlanId
                               select u).FirstOrDefault();

                model.AuditTeam = (from o in await _userRepository.GetAllListAsync()
                                   join o1 in await _internalAuditPlanAuditTeamRepository.GetAllListAsync() on o.Id equals o1.AuditTeamId
                                   where o1.InternalAuditPlanId == auditPlanId
                                   select o).ToList();

                if (Auditor != null)
                {
                    model.AuditTeam.Add(Auditor);
                }

                var Checklist = (from cl in await _internalAuditPlanChecklistRepository.GetAllListAsync()
                                 where cl.InternalAuditPlanId == auditPlanId
                                 select cl).FirstOrDefault();

                model.InternalAuditPlanChecklistId = Checklist?.Id;

                if (Checklist?.JsonData != null)
                {
                    // Auto-detect JSON structure type
                    var checklistData = new ChecklistDataViewModel();
                    var jsonTrimmed = Checklist.JsonData.Trim();
                    bool isClauseBased = jsonTrimmed.Contains("\"mainClause\"") || jsonTrimmed.Contains("\"subClauses\"");
                    bool isProcessBased = jsonTrimmed.Contains("\"departmentId\"") || jsonTrimmed.Contains("\"processes\"");

                    if (isClauseBased)
                    {
                        // ✅ Strongly-typed deserialization - no dynamic!
                        checklistData.Clauses = JsonConvert.DeserializeObject<List<MastersDto>>(Checklist.JsonData);
                        model.ChecklistType = 1; // 1 = Clause-based
                    }
                    else if (isProcessBased)
                    {
                        // ✅ Strongly-typed deserialization - no dynamic!
                        checklistData.Departments = JsonConvert.DeserializeObject<List<DepartmentDto>>(Checklist.JsonData);
                        model.ChecklistType = 2; // 2 = Process-based
                    }

                    model.Checklist = checklistData;
                }
            }

            // ✅ Return strongly-typed model, not ViewBag
            return View(model);
        }
        // ✅ REMOVED: Obsolete internal classes
        // Now using strongly-typed ByAuditViewModel and ChecklistDataViewModel
        // from GRC.Web.Areas.App.Models.InternalAuditSchedules namespace
        //
        // Benefits:
        // - Compile-time type safety (no RuntimeBinderException)
        // - IntelliSense support
        // - LINQ extension methods work properly
        // - Easier to maintain and refactor
    }
}
