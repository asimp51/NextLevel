using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesTeamMembers
{
    public class CreateOrEditSalesTeamMemberModalViewModel
    {
        public CreateOrEditSalesTeamMemberDto SalesTeamMember { get; set; }

        public string UserName { get; set; }

        public string SalesTeamName { get; set; }

        public List<SalesTeamMemberUserLookupTableDto> SalesTeamMemberUserList { get; set; }

        public List<SalesTeamMemberSalesTeamLookupTableDto> SalesTeamMemberSalesTeamList { get; set; }

        public bool IsEditMode => SalesTeamMember.Id.HasValue;
    }
}