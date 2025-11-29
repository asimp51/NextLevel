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
                if (Checklist.JsonData != null)
                {
                   ViewBag.Checklist = Checklist.JsonData;
                }
                else
                {
                    ViewBag.Checklist = null;
                }
                    ViewBag.Auditor = AuditTeam;
            }
          

            return View();
        }




        public class Percentage 
        {
            public string Percent { get; set; }

        }
       
    }
  
}
