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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskActivity
{
    public class RiskActivityViewComponent : GRCViewComponent
    {
        private readonly IRiskActivitiesAppService _riskActivitiesAppService;
        private readonly IRepository<ContextIssue> _contextIssueRepository;
        private readonly IRepository<ContextImpact> _contextImpactRepository;


        public RiskActivityViewComponent(IRepository<ContextImpact> contextImpactRepository,IRepository<ContextIssue> contextIssueRepository,IRiskActivitiesAppService riskActivitiesAppService)
        {
            _riskActivitiesAppService = riskActivitiesAppService;
            _contextIssueRepository = contextIssueRepository;
            _contextImpactRepository = contextImpactRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? RiskId,int? TypeId,int? CategoryId,bool IsView=false)
        {
            GetRiskActivityForViewDto getRiskActivityForViewDto = new GetRiskActivityForViewDto();
            ViewBag.IsContext = false;
            if (RiskId == 0 && TypeId!=null && CategoryId!=null )
            {
                ViewBag.IsContext = true;
                var data =  (from cis in await _contextIssueRepository.GetAllListAsync()
                                          join cim in await _contextImpactRepository.GetAllListAsync() on cis.Id equals cim.ContextIssueId
                                          where cis.IssueTypeId == TypeId && cis.IssueCategoryId == CategoryId
                                          select new RiskActivityDto
                                          {
                                              Activity = cim.NegativeImpact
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
            else
            {
                getRiskActivityForViewDto = await _riskActivitiesAppService.GetRiskActivity(RiskId);

            }
            var model = new RiskActivityViewModel()
            {
                RiskActivities = getRiskActivityForViewDto.RiskActivities
               
            };
            ViewBag.IsView= IsView;
            return View(model);
        }
    }
}
