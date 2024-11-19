using DevExpress.DataAccess.ObjectBinding;
using GRC.MRM.Dtos;
using GRC.MRM;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;
using Microsoft.AspNetCore.Http;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Risk")]
    [HighlightedClass]
    public class RiskDataSource
    {
        private readonly IRisksAppService _risksAppService;

        //public IObjectMapper ObjectMapper { get; set; }

        private readonly IHttpContextAccessor _contextAccessor;

        public RiskDataSource(IHttpContextAccessor contextAccessor,IRisksAppService risksAppService)
        {
            _contextAccessor = contextAccessor;
            _risksAppService = risksAppService;


            //ObjectMapper = NullObjectMapper.Instance;
            Items = GetRisks();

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

        public async Task<List<RiskDto>> GetRisks()
        {
            var Id = Convert.ToInt32(_contextAccessor.HttpContext.Session.GetString("RiskReportId"));

            var output = await _risksAppService.GetNewRiskReport(Id);
            return output;

        }

        public Task<List<RiskDto>> Items { get; set; }
    }
}
