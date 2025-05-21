using System;
using System.Collections.Generic;
using System.Text;
using GRC.MRM.Dtos;
using GRC.RiskManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Organizations.Dto
{
    public class GetContextOrganizationReportDto
    {
        public List<RiskOrganizationUnitLookupTableDto> ContextOrganizationUnitList { get; set; }

        public Organizations.Dto.OrganizationUnitDto ContextOfOrganization { get; set; }
        public List<RiskHazardRiskTypeLookupTableDto> SectorsList { get; set; }
        public List<Organizations.Dto.Locations> LocationList { get; set; }
        public List<Organizations.Dto.Standards> StandardList { get; set; }
        public IEnumerable<Employee> ContextUserList { get; set; }
        public Factors FactorsList { get; set; }


    }
    public class FactorItem
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }

    public class Factors
    {
        public List<FactorItem> Strengths { get; set; }
        public List<FactorItem> Weaknesses { get; set; }
        public List<FactorItem> Opportunities { get; set; }
        public List<FactorItem> Threats { get; set; }
    }
}
