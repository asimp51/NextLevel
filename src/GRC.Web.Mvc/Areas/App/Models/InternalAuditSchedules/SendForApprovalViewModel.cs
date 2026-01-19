using System;
using System.Collections.Generic;
using GRC.MRM.Dtos;
using GRC.Sessions.Dto;

namespace GRC.Web.Areas.App.Models.InternalAuditSchedules
{
    public class SendForApprovalViewModel
    {
        public int? AuditTypeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<Employee> UserList { get; set; }
        public string CompanyLogoUrl { get; set; }
        public string ReportTitle { get; set; }
        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public SendForApprovalViewModel()
        {
            UserList = new List<Employee>();
            FromDate = DateTime.Now.AddMonths(-6);
            ToDate = DateTime.Now.AddMonths(6);
            ReportTitle = "Audit Schedule";
        }

        /// <summary>
        /// Gets the tenant logo URL automatically
        /// </summary>
        public string GetLogoUrl(string appPath)
        {
            return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }
    }
}
