using GRC.SalesVisitManager.Dtos;
using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesTeams
{
    public class CreateOrEditSalesTeamModalViewModel
    {
        public CreateOrEditSalesTeamDto SalesTeam { get; set; }

        public string UserName { get; set; }

        public List<SalesTeamUserLookupTableDto> SalesTeamUserList { get; set; }

        public List<SalesTeamAreaLookupDto> SalesAreaList { get; set; }

        public List<SalesTeamCountryLookupDto> CountryList { get; set; }

        public string SelectedMemberIdsJson { get; set; }

        public IEnumerable<Employee> Manager { get; set; }

        public bool IsEditMode => SalesTeam.Id.HasValue;
    }

    public class SalesTeamAreaLookupDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public int? CountryId { get; set; }
        public string CountryName { get; set; }
    }

    public class SalesTeamCountryLookupDto
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
    }
}
