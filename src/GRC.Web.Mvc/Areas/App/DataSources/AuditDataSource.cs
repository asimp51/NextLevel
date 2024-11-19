using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using GRC.InternalAudit;
using DevExpress.DataAccess.ObjectBinding;
using System.ComponentModel;
using GRC.InternalAudit.Dtos;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Audit")]
    [HighlightedClass]
    public class AuditDataSource
    {
        private readonly IInternalAuditSchedulesAppService _internalAuditSchedulesAppService;

        //public IObjectMapper ObjectMapper { get; set; }

        private readonly IHttpContextAccessor _contextAccessor;

        public AuditDataSource(IHttpContextAccessor contextAccessor, IInternalAuditSchedulesAppService internalAuditSchedulesAppService)
        {
            _contextAccessor = contextAccessor;
            _internalAuditSchedulesAppService = internalAuditSchedulesAppService;


            //ObjectMapper = NullObjectMapper.Instance;
            Items = GetAudits();

        }

        //public RiskDataSource()
        //{
        //    // We use this parameterless constructor in the Data Source Wizard only, and not for the actual instantiation of the repository object.
        //  //  throw new NotSupportedException();
        //     Items = GetRisks(1);

        //}
        //public RiskDataSource(int? Id)
        //{
        //    Items = GetRisks(Id);

        //}

        public async Task<AuditReportViewModel> GetAudits()
        {
            var Id = Convert.ToInt32(_contextAccessor.HttpContext.Session.GetString("AuditReportId"));

            var output = await _internalAuditSchedulesAppService.GetAuditReport(10,1);
            return output;

        }

        public Task<AuditReportViewModel> Items { get; set; }
    }
}
