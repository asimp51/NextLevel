using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesTeams
{
    public class CreateOrEditSalesTeamModalViewModel
    {
        public CreateOrEditSalesTeamDto SalesTeam { get; set; }

        public string UserName { get; set; }

        public List<SalesTeamUserLookupTableDto> SalesTeamUserList { get; set; }

        public bool IsEditMode => SalesTeam.Id.HasValue;
    }
}