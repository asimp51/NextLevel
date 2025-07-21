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
        
        public List<AnalysisModel> Analyses { get; set; } = new List<AnalysisModel>();
        public List<PestelAnalysisModel> PestelAnalyses { get; set; } = new List<PestelAnalysisModel>();
        public string SectorName { get; set; }      
       
        public List<SwotPairSWDto> SwotSWPairs { get; set; }
        public List<SwotPairOTDto> SwotOTPairs { get; set; }
        public List<PestelPairPEDto> PestelPairPE { get; set; }
        public List<PestelPairSTDto> PestelPairST { get; set; }
        public List<PestelPairELDto> PestelPairEL { get; set; }
        public virtual string Stakeholders { get; set; }
        public List<RiskOrganizationUnitLookupTableDto> DepartmentWithKeyProcess { get; set; }
        public DateTime? swotUpdateDate { get; set; }
        public DateTime? PestelUpdateDate { get; set; }
    }
   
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
    //sss
    public class PestelContext
    {
        public string OrgName { get; set; }
        public string Industry { get; set; }
        public string Date { get; set; }
        public string Team { get; set; }
        public string Description { get; set; }
    }

    public class PestelFactorItem
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }

    public class PestelFactors
    {
        public List<PestelFactorItem> Political { get; set; } = new List<PestelFactorItem>();
        public List<PestelFactorItem> Economic { get; set; } = new List<PestelFactorItem>();
        public List<PestelFactorItem> Social { get; set; } = new List<PestelFactorItem>();
        public List<PestelFactorItem> Technological { get; set; } = new List<PestelFactorItem>();
        public List<PestelFactorItem> Environmental { get; set; } = new List<PestelFactorItem>();
        public List<PestelFactorItem> Legal { get; set; } = new List<PestelFactorItem>();
    }

    public class PestelConversationMessage
    {
        public string Sender { get; set; }
        public string Text { get; set; }
        public string Timestamp { get; set; }
    }

    public class PestelAnalysisModel
    {
        public string Id { get; set; }
        public PestelContext  PestelContext { get; set; } = new PestelContext();
        public PestelFactors Factors { get; set; } = new PestelFactors();
        public List<PestelConversationMessage> Conversation { get; set; } = new List<PestelConversationMessage>();
        public string CreatedAt { get; set; }
        public string UpdatedAt { get; set; }
        public string pesteluser { get; set; }
    }


    public class SwotfactorsList
    {
        public List<FactorItem> SwotStrength { get; set; }
        public List<FactorItem> SwotWeakness { get; set; }
        public List<FactorItem> SwotOpportunites { get; set; }
        public List<FactorItem> SwotThreats { get; set; }
    }
   
    public class SwotPairSWDto
    {
        public string Strength { get; set; }
        public string Weakness { get; set; }
        public DateTime SwotLastUpdated { get; set; }
    }
    public class SwotPairOTDto
    {
        public string Opportunites { get; set; }
        public string Threats { get; set; }
    }
    public class PestelPairPEDto
    {
        public string Political { get; set; }
        public string Economic { get; set; }
        public DateTime PestelLastUpdated { get; set; }

    }
    public class PestelPairSTDto
    {
        public string Social { get; set; }
        public string Technological { get; set; }
    }
    public class PestelPairELDto
    {
        public string Environmental { get; set; }
        public string Legel { get; set; }
    }
}
