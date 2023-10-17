
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskActivityDto : EntityDto
    {
		public string Activity { get; set; }

		public int? ActiviyType { get; set; }

		public string Impact { get; set; }

        public int? RiskTypeId { get; set; }

        public int? RiskId { get; set; }
		public int? TaskCount { get; set; }

        public virtual string AutoCode { get; set; }

        public List<RiskHazardDto> RiskHazards { get; set; }



	}

    public class RiskProjectType
    {

        public int ProjectId { get; set; }

        public string Title { get; set; }



        public int? RiskTypeId { get; set; }



        public List<ProjectRiskView> ProjectRisks { get; set; }




    }

    public class  ProjectRiskView
    {

        public string Risk { get; set; }

        public int? RiskTypeId { get; set; }
       



    }



}