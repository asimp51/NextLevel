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
        //public Factors FactorsList { get; set; }
        public List<AnalysisModel> Analyses { get; set; } = new List<AnalysisModel>();

    }
    //public class FactorItem
    //{
    //    public string Id { get; set; }
    //    public string Text { get; set; }
    //}

    //public class Factors
    //{
    //    public List<FactorItem> Strengths { get; set; }
    //    public List<FactorItem> Weaknesses { get; set; }
    //    public List<FactorItem> Opportunities { get; set; }
    //    public List<FactorItem> Threats { get; set; }
    //}
    //public class FactorItemPestel
    //{
    //    public string Id { get; set; }
    //    public string Text { get; set; }
    //}

    //public class PestelFactors
    //{
    //    public List<FactorItemPestel> Political { get; set; }
    //    public List<FactorItemPestel> Economic { get; set; }
    //    public List<FactorItemPestel> Social { get; set; }
    //    public List<FactorItemPestel> Technological { get; set; }
    //}
    public class Context
    {
        public string OrgName { get; set; }
        public string Industry { get; set; }
        public string Date { get; set; }
        public string Team { get; set; }
        public string Description { get; set; }
    }

    public class FactorItem
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }

    public class Factors
    {
        public List<FactorItem> Strengths { get; set; } = new List<FactorItem>();
        public List<FactorItem> Weaknesses { get; set; } = new List<FactorItem>();
        public List<FactorItem> Opportunities { get; set; } = new List<FactorItem>();
        public List<FactorItem> Threats { get; set; } = new List<FactorItem>();
    }

    public class ConversationMessage
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public string Timestamp { get; set; }
    }

    public class AnalysisModel
    {
        public string Id { get; set; }
        public Context Context { get; set; } = new Context();
        public Factors Factors { get; set; } = new Factors();
        public List<ConversationMessage> Conversation { get; set; } = new List<ConversationMessage>();
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
        public string Swotuser { get; set; }
    }

    
}
