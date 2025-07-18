using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager;

namespace GRC.SalesVisitManager.Dto
{
    public class SalesCompanyDto : EntityDto
    {
        [Required]
        public string Name { get; set; }

        public int? SalesAreaId { get; set; }

        public string SalesAreaName { get; set; }

        public int? SalesCompanyTypeId { get; set; }

        public string SalesCompanyTypeName { get; set; }

        public string Address { get; set; }

        public string ContactPerson { get; set; }

        public string Designation { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public int InterestLevel { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DateTime? LastVisitDate { get; set; }

        public bool IsActive { get; set; }

        public string Notes { get; set; }

        public int TotalVisits { get; set; }

        public string InterestLevelText { get; set; }
    }
}