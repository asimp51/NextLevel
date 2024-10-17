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


              
            }
            else if (id != null)
            {
                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();



            }
            else if(IsReset)
            {
                LegendKeyList = new List<LegendKeyDto>(){
                                       new LegendKeyDto(){Id=0, Name="High", Description="",Color="#FF0000",IsActive=true,Min=20,Max=25},
                                       new LegendKeyDto(){Id=0, Name="Medium-High", Description="",Color="#FFA500",IsActive=true,Min=16,Max=19},
                                       new LegendKeyDto(){Id=0, Name="Medium", Description="",Color="#FFFF00",IsActive=true,Min=12,Max=15},
                                      new LegendKeyDto(){Id=0, Name="Low-Medium", Description="",Color="#90EE90",IsActive=true,Min=5,Max=11},
                                      new LegendKeyDto(){Id=0, Name="Low", Description="",Color="#008000",IsActive=true,Min=1,Max=4},

                };
            }
            else
            {

                LegendKeyList = new List<LegendKeyDto>(){
                   new LegendKeyDto(){Id=0, Name="High", Description="",Color="#FF0000",IsActive=true,Min=20,Max=25},
                                       new LegendKeyDto(){Id=0, Name="Medium-High", Description="",Color="#FFA500",IsActive=true,Min=16,Max=19},
                                       new LegendKeyDto(){Id=0, Name="Medium", Description="",Color="#FFFF00",IsActive=true,Min=12,Max=15},
                                      new LegendKeyDto(){Id=0, Name="Low-Medium", Description="",Color="#90EE90",IsActive=true,Min=5,Max=11},
                                      new LegendKeyDto(){Id=0, Name="Low", Description="",Color="#008000",IsActive=true,Min=1,Max=4},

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
