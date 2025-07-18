using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesServiceDto : EntityDto
    {
        [Required]
        public string Name { get; set; }

        public string Category { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}