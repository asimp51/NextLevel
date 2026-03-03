using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.SalesVisitManager.Dtos
{
    public class CreateOrEditSalesCompanyDto : EntityDto<int?>
    {

        [Required]
        public string Name { get; set; }

        public string Address { get; set; }

        public string ContactPerson { get; set; }

        public string Designation { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public int? InterestLevel { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DateTime? LastVisitDate { get; set; }

        public string Notes { get; set; }

        public string WebAddress { get; set; }

        public string ContactsJson { get; set; }

        public bool IsActive { get; set; }

        public int? SalesAreaId { get; set; }

        public int? SalesCompanyTypeId { get; set; }

        public int? PipelineStatus { get; set; }

    }
}