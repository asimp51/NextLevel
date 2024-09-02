using GRC.MRM.Dtos;
using GRC.MRM;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using GRC.ObjectiveManagement;
using DevExpress.DataAccess.ObjectBinding;
using System.ComponentModel;

namespace GRC.Web.Areas.App.DataSources
{
    [DisplayName(" Strategy")]
    [HighlightedClass]
    public class StrategyDataSource
    {
        private readonly IObjectivesAppService _objectivesAppService;

        //public IObjectMapper ObjectMapper { get; set; }


        public StrategyDataSource(IObjectivesAppService objectivesAppService)
        {

            _objectivesAppService = objectivesAppService;

            //ObjectMapper = NullObjectMapper.Instance;
            Items = GetAllData();

        }

        public StrategyDataSource()
        {
            // We use this parameterless constructor in the Data Source Wizard only, and not for the actual instantiation of the repository object.
            throw new NotSupportedException();
            // Items = GetMinutes();

        }
        //public MeetingDataSource(int Id)
        //{
        //    Items = GetMinutes();

        //}

        public async Task<List<DashboardStrategyDto>> GetAllData()
        {

            var output = await _objectivesAppService.GetAllData();
            return output;

        }

        public Task<List<DashboardStrategyDto>> Items { get; set; }
    }
}
