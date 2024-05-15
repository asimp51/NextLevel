using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.MultiTenancy.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveForEditOutput
    {
		public CreateOrEditObjectiveDto Objective { get; set; }

		public string ObjectiveLevelLevelName { get; set;}
        public string ObjectiveDescription { get; set; }

        
        public string OrganizationUnitDisplayName { get; set;}

        public string UserName { get; set; }

        public TenantEditStrategyDto Tenant { get; set;}

		public string TblTeamTeamName { get; set;}


    }
}