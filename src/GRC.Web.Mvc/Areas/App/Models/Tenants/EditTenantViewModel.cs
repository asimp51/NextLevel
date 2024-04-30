using System.Collections.Generic;
using GRC.Editions.Dto;
using GRC.MultiTenancy.Dto;
using GRC.RiskManagement.Dtos;

namespace GRC.Web.Areas.App.Models.Tenants
{
    public class EditTenantViewModel
    {
        public TenantEditDto Tenant { get; set; }
        
       public TenantEditStrategyDto TenantStrategy { get; set; }
        public List<RiskHazardRiskTypeLookupTableDto> SectorList { get; set; }

        public IReadOnlyList<SubscribableEditionComboboxItemDto> EditionItems { get; set; }

        public EditTenantViewModel(List<RiskHazardRiskTypeLookupTableDto> sectorList, TenantEditDto tenant, IReadOnlyList<SubscribableEditionComboboxItemDto> editionItems)
        {
            Tenant = tenant;
            EditionItems = editionItems;
            SectorList = sectorList;
        }
    }
}