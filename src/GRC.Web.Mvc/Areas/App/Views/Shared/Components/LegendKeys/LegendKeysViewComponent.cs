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
        private readonly IUnitOfWorkManager _unitOfWorkManager;


        public LegendKeysViewComponent(IUnitOfWorkManager unitOfWorkManager,IRepository<LegendKey> legendKeyRepository)
        {
          
            _legendKeyRepository = legendKeyRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<LegendKeyDto> LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(await _legendKeyRepository.GetAllListAsync()) ;
            if (LegendKeyList.Count == 0)
            {
                using (var unitOfWork = _unitOfWorkManager.Begin())
                {
                    using (_unitOfWorkManager.Current.SetTenantId(null))
                    {
                        LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(await _legendKeyRepository.GetAllListAsync());

                    }
                    await unitOfWork.CompleteAsync();
                }

                foreach (var itm in LegendKeyList)
                {
                    itm.Id = 0;
                    var LegendKey = ObjectMapper.Map<LegendKey>(itm);
                    if (AbpSession.TenantId != null)
                    {
                        LegendKey.TenantId = (int?)AbpSession.TenantId;
                    }

                    await _legendKeyRepository.InsertOrUpdateAndGetIdAsync(LegendKey);
                }
                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(await _legendKeyRepository.GetAllListAsync());

            }
            var model = new RiskMatrixViewModel()
            {
                LegendKeyList = LegendKeyList,

            };

            return View(model);
        }
    }
}
