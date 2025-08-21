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
using GRC.Organizations.Dto;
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

namespace GRC.Web.Areas.App.Views.BusinessImpacts.Components.BusinessImpactDepartments
{
    public class BusinessImpactDepartmentsViewComponent : GRCViewComponent
    {
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;

        public BusinessImpactDepartmentsViewComponent(IRepository<OrganizationUnit, long> organizationUnitRepository)
        {
            _organizationUnitRepository = organizationUnitRepository;

         

        }
        public async Task<IViewComponentResult> InvokeAsync(long[] Departments,int? businessImpactId)
        {


            var OrganizationUnits = ObjectMapper.Map<List<RiskOrganizationUnitLookupTableDto>>(await _organizationUnitRepository.GetAllListAsync(c => Departments.Contains(c.Id)));

            
            var model = new BusinessImpactsViewModel()
        {
                OrganizationUnits = OrganizationUnits,
                BusinessImpactId = businessImpactId

        };

            return await Task.FromResult((IViewComponentResult)View(model));
        }

      

	}
}


