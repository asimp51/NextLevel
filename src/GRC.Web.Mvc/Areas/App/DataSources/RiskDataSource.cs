using DevExpress.DataAccess.ObjectBinding;
using GRC.MRM.Dtos;
using GRC.MRM;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using GRC.RiskManagement.Dtos;
using GRC.RiskManagement;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName("Risk")]
    [HighlightedClass]
    public class RiskDataSource
    {
        private readonly IRisksAppService _risksAppService;

        //public IObjectMapper ObjectMapper { get; set; }


        public RiskDataSource(IRisksAppService risksAppService)
        {

            _risksAppService = risksAppService;

            //ObjectMapper = NullObjectMapper.Instance;
            Items = GetRisks(null);

        }

        public RiskDataSource()
        {
            // We use this parameterless constructor in the Data Source Wizard only, and not for the actual instantiation of the repository object.
            throw new NotSupportedException();
            // Items = GetMinutes(null);

        }
        public RiskDataSource(int? Id)
        {
           Items = GetRisks(Id);

        }

        public async Task<List<RiskDto>> GetRisks(int? Id)
        {

            var output = await _risksAppService.GetNewRiskReport(Id);
            return output;

        }

        public Task<List<RiskDto>> Items { get; set; }
    }
}
