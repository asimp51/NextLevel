using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesVisitDto : EntityDto
    {
        public const int MaxVisitTypeLength = 50;
        [Required]
        public DateTime VisitDate { get; set; }

        public int SalesUserId { get; set; }

        public string SalesUserName { get; set; }

        public int SalesCompanyId { get; set; }

        public string SalesCompanyName { get; set; }

        public string SalesAreaName { get; set; }

        [Required]
        public string VisitType { get; set; }

        public int Outcome { get; set; }

        public string OutcomeText { get; set; }

        public string Notes { get; set; }

        public List<SalesServiceDto> Services { get; set; }

        public List<int> ServiceIds { get; set; }

        public SalesVisitDto()
        {
            Services = new List<SalesServiceDto>();
            ServiceIds = new List<int>();
        }
    }
}