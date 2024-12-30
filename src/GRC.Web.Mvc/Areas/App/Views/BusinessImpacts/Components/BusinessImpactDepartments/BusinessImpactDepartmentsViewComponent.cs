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

namespace GRC.Web.Areas.App.Views.BusinessImpacts.Components.BusinessImpactDepartments
{
    public class BusinessImpactDepartmentsViewComponent : GRCViewComponent
    {
        private readonly IBIDepartmentsAppService _biDepartmentsAppService;

        public BusinessImpactDepartmentsViewComponent(IBIDepartmentsAppService biDepartmentsAppService)
        {
            _biDepartmentsAppService = biDepartmentsAppService;

         

        }
        public async Task<IViewComponentResult> InvokeAsync(int? BusinessImpactId, string Departments)
        {
            GetBIDepartmentForEditOutput getBIDepartmentForEditOutput;


            getBIDepartmentForEditOutput = await _biDepartmentsAppService.GetBIDepartmentForEdit(BusinessImpactId);

            if (!string.IsNullOrEmpty(Departments))
            { 
                var departmentList = Departments.Split(',').Select(department => department.Trim()).ToList();
                var biDepartments = departmentList.Select(department => new CreateOrEditBIDepartmentDto { Department = department }).ToList();
                getBIDepartmentForEditOutput.BIDepartments.AddRange(biDepartments);
            }
            var model = new BusinessImpactsViewModel()
        {
            BIDepartments = getBIDepartmentForEditOutput.BIDepartments,

        };

            return await Task.FromResult((IViewComponentResult)View(model));
        }

      

	}
}


