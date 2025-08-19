using GRC.SalesVisitManager.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.SalesTargets
{
    public class CreateOrEditSalesTargetModalViewModel
    {
        public CreateOrEditSalesTargetDto SalesTarget { get; set; }

        public string UserName { get; set; }

        public string SalesTeamName { get; set; }

        public List<SalesTargetUserLookupTableDto> SalesTargetUserList { get; set; }

        public List<SalesTargetSalesTeamLookupTableDto> SalesTargetSalesTeamList { get; set; }

        public bool IsEditMode => SalesTarget.Id.HasValue;
    }
}