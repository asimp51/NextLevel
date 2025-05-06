using GRC.OrganizationContext.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using GRC.RiskManagement.Dtos;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.ContextOfOrganizations
{
    public class CreateOrEditContextOfOrganizationViewModel
    {
       public List<CreateOrEditContextOfOrganizationDto> ContextOfOrganization { get; set; }
        public List<RiskOrganizationUnitLookupTableDto> ContextOrganizationUnitList { get; set; }

        public IEnumerable<Employee> ContextUserList { get; set; }


        //  public bool IsEditMode => ContextOfOrganization.Id.HasValue;
    }
}