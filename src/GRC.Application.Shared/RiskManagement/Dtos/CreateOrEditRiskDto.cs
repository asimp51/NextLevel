
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditRiskDto : EntityDto<int?>
    {

		public string Title { get; set; }

        public string AutoCode { get; set; }


        public virtual DateTime? NextRiskDate { get; set; }

		public string Description { get; set; }
		public string RiskCode { get; set; }

		public  int? RiskMatrixToolId { get; set; }

		public int? RiskType { get; set; }

        public List<int> Team { get; set; }

        public int? RiskScope { get; set; }

		public int? Progress { get; set; }

		public DateTime? DueDate { get; set; }
        public virtual string RiskTeam { get; set; }

        public long? ApprovalId { get; set; }

		public long? OrganizationUnitId { get; set; }

		public List<RiskActivityDto> Activity { get; set; }
        public virtual int? MasterRecordId { get; set; }

        public virtual string ModuleName { get; set; }

        public virtual int? ModuleId { get; set; }

    }
}