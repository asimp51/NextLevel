using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.WorkManagement.Dtos;

namespace GRC.Web.Areas.App.Models.ManagementOfChanges
{
    public class SendMOCForApprovalViewModel
    {
        public int ManagementOfChangeId { get; set; }

        public string MOCCode { get; set; }

        public IEnumerable<Employee> UserList { get; set; }
    }
}
