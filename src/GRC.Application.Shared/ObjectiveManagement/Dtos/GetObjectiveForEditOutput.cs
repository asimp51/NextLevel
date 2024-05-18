using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.MultiTenancy.Dto;
using GRC.LookUps.Dtos;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveForEditOutput
    {
		public CreateOrEditObjectiveDto Objective { get; set; }

		public string ObjectiveLevelLevelName { get; set;}
        public string ObjectiveDescription { get; set; }
        public WeekdayDto[] WorkingDays { get; set; }

        public int? SpaceId { get; set; }

        public string OrganizationUnitDisplayName { get; set;}

        public string UserName { get; set; }

        public TenantEditStrategyDto Tenant { get; set;}

		public string TblTeamTeamName { get; set;}


    }
}