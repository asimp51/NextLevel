using GRC.OrganizationContext.Dtos;

namespace GRC.Web.Areas.App.Models.ContextOfOrganizations
{
    public class ContextOfOrganizationViewModel : GetContextOfOrganizationForViewDto
    {
        public string FilterText { get; set; }

    }
}