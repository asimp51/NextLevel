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


        public LegendKeysViewComponent(IUnitOfWorkManager unitOfWorkManager, IRepository<LegendKey> legendKeyRepository)
        {

            _legendKeyRepository = legendKeyRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }
        public async Task<IViewComponentResult> InvokeAsync(int? id, bool IsReset = false)
        {
            List<LegendKeyDto> LegendKeyList = new List<LegendKeyDto>();
            if (IsReset && id != null)
            {
                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();


                //if (LegendKeyList.Count == 0)
                //{
                //    using (var unitOfWork = _unitOfWorkManager.Begin())
                //    {
                //        using (_unitOfWorkManager.Current.SetTenantId(null))
                //        {
                //            LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(await _legendKeyRepository.GetAllListAsync());

                //        }
                //        await unitOfWork.CompleteAsync();
                //    }

                //    foreach (var itm in LegendKeyList)
                //    {
                //        itm.Id = 0;
                //        var LegendKey = ObjectMapper.Map<LegendKey>(itm);
                //        if (AbpSession.TenantId != null)
                //        {
                //            LegendKey.TenantId = (int?)AbpSession.TenantId;
                //        }

                //        await _legendKeyRepository.InsertOrUpdateAndGetIdAsync(LegendKey);
                //    }
                //    if (id != null)
                //    {
                //        LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                //                                                             where lk.RiskMatrixId == id
                //                                                             select lk).ToList();
                //    }
                //    else
                //    {
                //        LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                //                                                             where lk.RiskMatrixId == null
                //                                                             select lk).ToList();
                //    }

                //}
            }
           else if(IsReset)
            {
                LegendKeyList = new List<LegendKeyDto>(){
                   new LegendKeyDto(){Id=0, Name="Low", Description="",Color="#07deed",IsActive=true,Min=1,Max=4},
                   new LegendKeyDto(){Id=0, Name="Moderate", Description="",Color="#51e203",IsActive=true,Min=5,Max=11},
                   new LegendKeyDto(){Id=0, Name="Significant", Description="",Color="#f7ef08",IsActive=true,Min=12,Max=15},
                   new LegendKeyDto(){Id=0, Name="High", Description="",Color="#f6b709",IsActive=true,Min=16,Max=19},
                   new LegendKeyDto(){Id=0, Name="Extreme", Description="",Color="#f10909",IsActive=true,Min=20,Max=25},

                };
            }
            else
            {
              
               LegendKeyList = new List<LegendKeyDto>(){
                   new LegendKeyDto(){Id=0, Name="Low", Description="",Color="#07deed",IsActive=true,Min=1,Max=4},
                   new LegendKeyDto(){Id=0, Name="Moderate", Description="",Color="#51e203",IsActive=true,Min=5,Max=11},
                   new LegendKeyDto(){Id=0, Name="Significant", Description="",Color="#f7ef08",IsActive=true,Min=12,Max=15},
                   new LegendKeyDto(){Id=0, Name="High", Description="",Color="#f6b709",IsActive=true,Min=16,Max=19},
                   new LegendKeyDto(){Id=0, Name="Extreme", Description="",Color="#f10909",IsActive=true,Min=20,Max=25},

                };

                   
            }
            var model = new RiskMatrixViewModel()
            {
                LegendKeyList = LegendKeyList,

            };

            return View(model);
        }
    }
}
