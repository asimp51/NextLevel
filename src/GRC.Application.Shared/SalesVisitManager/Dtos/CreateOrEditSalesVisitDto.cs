using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesVisitDto : EntityDto<int?>
    {

        public DateTime? VisitDate { get; set; }

        public int? VisitType { get; set; }

        public int? Outcome { get; set; }

        public string Notes { get; set; }

        public long? UserId { get; set; }

        public int? SalesCompanyId { get; set; }

        public int? ParentId { get; set; }

        public List<int> ServiceIds { get; set; }

        public string ActionsJson { get; set; }

        public string ServicesJson { get; set; }

        public int? CompanyPipelineStatus { get; set; }

        public bool CouldNotMeet { get; set; }

        public decimal? EstimatedValue { get; set; }

        public int? Currency { get; set; }

        public int? PipelineStatus { get; set; }

        public string ContactsJson { get; set; }

    }
}