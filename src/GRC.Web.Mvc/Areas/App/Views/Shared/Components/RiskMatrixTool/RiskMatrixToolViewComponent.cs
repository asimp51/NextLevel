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


namespace GRC.Web.Areas.App.Views.Shared.Components.RiskMatrixTool
{
    public class RiskMatrixToolViewComponent : GRCViewComponent
    {
        private readonly IRepository<Likelihood> _likelihoodRepository;
        private readonly IRepository<Consequence> _consequenceRepository;
        private readonly IRepository<LegendKey> _legendKeyRepository;

        private readonly IUnitOfWorkManager _unitOfWorkManager;

        public RiskMatrixToolViewComponent(IUnitOfWorkManager unitOfWorkManager,IRepository<LegendKey> legendKeyRepository,IRepository<Consequence> consequenceRepository, IRepository<Likelihood> likelihoodRepository)
        {
            _likelihoodRepository = likelihoodRepository;
            _consequenceRepository = consequenceRepository;
            _legendKeyRepository = legendKeyRepository;
            _unitOfWorkManager = unitOfWorkManager;

        }

        [UnitOfWork]
        public async Task<IViewComponentResult> InvokeAsync(bool IsTool)
        {
            List<LegendKeyDto>   LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(await _legendKeyRepository.GetAllListAsync());
            List<LikelihoodDto>  LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(await _likelihoodRepository.GetAllListAsync());
            List<ConsequenceDto> ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(await _consequenceRepository.GetAllListAsync());
            if (LikelihoodList.Count == 0)
            {
                using (var unitOfWork = _unitOfWorkManager.Begin())
                {
                    using (_unitOfWorkManager.Current.SetTenantId(null))
                    {
                        LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(await _likelihoodRepository.GetAllListAsync());
                        ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(await _consequenceRepository.GetAllListAsync());
                    }
                  await unitOfWork.CompleteAsync();
                }
            
            foreach (var itm in ConsequencesList)
            {
                itm.Id = 0;
                var Consequences = ObjectMapper.Map<Consequence>(itm);
                if (AbpSession.TenantId != null)
                {
                    Consequences.TenantId = (int?)AbpSession.TenantId;
                }

                await _consequenceRepository.InsertOrUpdateAndGetIdAsync(Consequences);
            }
            foreach (var itm in LikelihoodList)
            {
                itm.Id = 0;
                var Likelihood = ObjectMapper.Map<Likelihood>(itm);
                if (AbpSession.TenantId != null)
                {
                    Likelihood.TenantId = (int?)AbpSession.TenantId;
                }

                await _likelihoodRepository.InsertOrUpdateAndGetIdAsync(Likelihood);
            }

                 LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(await _likelihoodRepository.GetAllListAsync());
                 ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(await _consequenceRepository.GetAllListAsync());
            }

            var model = new RiskMatrixViewModel()
            {
                LegendKeyList = LegendKeyList,
                LikelihoodList = LikelihoodList,
                ConsequencesList = ConsequencesList,
                IsTool = IsTool
            };

            return View(model);
        }
    }
}
