using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class CompanyCardDto : EntityDto
    {
        public string Name { get; set; }

        public string SectorName { get; set; }

        public string AreaName { get; set; }

        public string Address { get; set; }

        public string Phone { get; set; }

        public string ContactPerson { get; set; }

        public string Designation { get; set; }

        public int? SalesAreaId { get; set; }

        public int? SalesCompanyTypeId { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public DateTime? LastVisitDate { get; set; }
    }
}
