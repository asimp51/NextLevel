using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Web.Areas.App.Models.Risks;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.MRM;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.LegendKeys
{
    public class LegendKeysViewComponent : GRCViewComponent
    {

        private readonly IRepository<LegendKey> _legendKeyRepository;


        public LegendKeysViewComponent(IRepository<LegendKey> legendKeyRepository)
        {
          
            _legendKeyRepository = legendKeyRepository;

        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<LegendKeyDto> LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(await _legendKeyRepository.GetAllListAsync());


            var model = new RiskMatrixViewModel()
            {
                LegendKeyList = LegendKeyList,

            };

            return View(model);
        }
    }
}
