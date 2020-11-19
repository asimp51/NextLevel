using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;
using Abp.Organizations;
using GRC.Authorization.Users;
using GRC.LookUps.Dtos;
using System.Collections.Generic;
using GRC.LookUps;

namespace GRC.Web.Areas.App.Models.Objectives
{
    public class CreateOrEditObjectiveViewModel
    {
       public CreateOrEditObjectiveDto Objective { get; set; }
        public List<OrganizationUnit> Department { get; set; }
        public List<ObjectiveLevel> ObjectiveLevel { get; set; }

        public List<LTMonitoringFrequency> MonitoringFrequency { get; set; }

        public List<LTProcess> Process { get; set; }
        public List<ActionPlanDto> ActionPlans { get; set; }
        public List<FollowUpDto> FollowUps { get; set; }



        public List<User> Responsibility { get; set; }


        public bool IsEditMode => Objective.Id.HasValue;
    }
}