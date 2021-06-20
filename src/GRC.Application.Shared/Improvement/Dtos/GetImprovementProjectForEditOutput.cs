using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using GRC.MRM.Dtos;

namespace GRC.Improvement.Dtos
{
    public class GetImprovementProjectForEditOutput
    {
		public CreateOrEditImprovementProjectDto ImprovementProject { get; set; }

		public string TblTeamTeamName { get; set;}

		public string UserName { get; set;}

		public string UserName2 { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string UserName3 { get; set;}

		public string ProjectTypeName { get; set;}

		public string ProjectSubTypeName { get; set;}
		

	}
}