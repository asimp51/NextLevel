using DevExpress.DataAccess.ObjectBinding;
using GRC.InternalAudit.Dtos;
using GRC.InternalAudit;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using GRC.Inspection;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Incident")]
    [HighlightedClass]
    public class IncidentDataSource
    {
        private readonly IIncidentsAppService _incidentsAppService;

        //public IObjectMapper ObjectMapper { get; set; }

        private readonly IHttpContextAccessor _contextAccessor;

        public IncidentDataSource(IHttpContextAccessor contextAccessor, IIncidentsAppService incidentsAppService)
        {
            _contextAccessor = contextAccessor;
            _incidentsAppService = incidentsAppService;


            //ObjectMapper = NullObjectMapper.Instance;
            Items = GetIncidents();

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

        public async Task<List<IncidentReportViewModel>> GetIncidents()
        {
            var Id = Convert.ToInt32(_contextAccessor.HttpContext.Session.GetString("IncidenttReportId"));

            var output = await _incidentsAppService.GetIncidentReport(Id);
            return output;

        }

        public Task<List<IncidentReportViewModel>> Items { get; set; }
    }
}
