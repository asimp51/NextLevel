using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    [AutoMapFrom(typeof(SalesArea))]
    public class SalesAreaDto : FullAuditedEntityDto
    {
        [Required]
        [StringLength(SalesArea.MaxNameLength)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int CompanyCount { get; set; }
    }
}