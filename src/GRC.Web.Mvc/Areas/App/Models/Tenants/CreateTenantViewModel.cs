using System.Collections.Generic;
using System.Threading.Tasks;
using GRC.Editions.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Security;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.Tenants
{
    public class CreateTenantViewModel
    {
        public IReadOnlyList<SubscribableEditionComboboxItemDto> EditionItems { get; set; }

        public PasswordComplexitySetting PasswordComplexitySetting { get; set; }

        public CreateTenantViewModel(IReadOnlyList<SubscribableEditionComboboxItemDto> editionItems)
        {
            EditionItems = editionItems;
        }
        public List<RiskHazardRiskTypeLookupTableDto> SectorList { get; set; }


    }
}