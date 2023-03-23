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
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using System.Reflection;
using System;

namespace GRC.Web.Areas.App.Views.Shared.Components.RiskMatrixTool
{
    public class RiskMatrixToolViewComponent : GRCViewComponent
    {
        private readonly IRepository<Likelihood> _likelihoodRepository;
        private readonly IRepository<Consequence> _consequenceRepository;
        private readonly IRepository<LegendKey> _legendKeyRepository;

        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public RiskMatrixToolViewComponent(IStoreProcedureRepository storeProcedureRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<LegendKey> legendKeyRepository,IRepository<Consequence> consequenceRepository, IRepository<Likelihood> likelihoodRepository)
        {
            _likelihoodRepository = likelihoodRepository;
            _consequenceRepository = consequenceRepository;
            _legendKeyRepository = legendKeyRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _storeProcedureRepository = storeProcedureRepository;

        }

        [UnitOfWork]
        public async Task<IViewComponentResult> InvokeAsync(bool IsTool,int? RiskId,int? id, string RiskCode, bool IsHeatMap=false, bool IsViewMatrix = false, bool IsReset = false)
        {
            ViewBag.MatrixId = id;
            ViewBag.IsHeatMap = IsHeatMap;
            ViewBag.IsTool = IsTool;
            ViewBag.IsViewMatrix = IsViewMatrix;
            ViewBag.data = null;
            ViewBag.data1 = null;

            ViewBag.RiskCode = RiskCode;

            List<LegendKeyDto> LegendKeyList = new List<LegendKeyDto>();
            List<LikelihoodDto> LikelihoodList = new List<LikelihoodDto>();
            List<ConsequenceDto> ConsequencesList = new List<ConsequenceDto>();
            if (IsViewMatrix)
            {
                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();
                LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                                                                       where lh.RiskMatrixId == id
                                                                       select lh).ToList();
                ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                                                                          where c.RiskMatrixId == id
                                                                          select c).ToList();
                

            }

            else if (IsHeatMap)
            {
                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();
                LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                                                                       where lh.RiskMatrixId == id
                                                                       select lh).ToList();
                ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                                                                          where c.RiskMatrixId == id
                                                                          select c).ToList();
                var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@RiskId", RiskId)

            };

                IEnumerable<dynamic> data = await _storeProcedureRepository.GetStoreProcedureService("SpecificRiskMap", parameters);

                var parameters1 = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@RiskId", RiskId)

            };
                IEnumerable<dynamic> data1 = await _storeProcedureRepository.GetStoreProcedureService("SpecificRRiskMap", parameters1);

                ViewBag.data = data;
                ViewBag.data1 = data1;


            }
            else if (IsReset && id != null)
            {
                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();
                LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                                                                       where lh.RiskMatrixId == id
                                                                       select lh).ToList();
                ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                                                                          where c.RiskMatrixId == id
                                                                          select c).ToList();
                //if (LikelihoodList.Count == 0)
                //{
                //    using (var unitOfWork = _unitOfWorkManager.Begin())
                //    {
                //        using (_unitOfWorkManager.Current.SetTenantId(null))
                //        {
                //            LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(await _likelihoodRepository.GetAllListAsync());
                //            ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(await _consequenceRepository.GetAllListAsync());
                //        }
                //        await unitOfWork.CompleteAsync();
                //    }

                //    foreach (var itm in ConsequencesList)
                //    {
                //        itm.Id = 0;
                //        var Consequences = ObjectMapper.Map<Consequence>(itm);
                //        if (AbpSession.TenantId != null)
                //        {
                //            Consequences.TenantId = (int?)AbpSession.TenantId;
                //        }

                //        await _consequenceRepository.InsertOrUpdateAndGetIdAsync(Consequences);
                //    }
                //    foreach (var itm in LikelihoodList)
                //    {
                //        itm.Id = 0;
                //        var Likelihood = ObjectMapper.Map<Likelihood>(itm);
                //        if (AbpSession.TenantId != null)
                //        {
                //            Likelihood.TenantId = (int?)AbpSession.TenantId;
                //        }

                //        await _likelihoodRepository.InsertOrUpdateAndGetIdAsync(Likelihood);
                //    }
                //    if (id != null)
                //    {
                //        LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                //                                                               where lh.RiskMatrixId == id
                //                                                               select lh).ToList();
                //        ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                //                                                                  where c.RiskMatrixId == id
                //                                                                  select c).ToList();
                //    }
                //    else
                //    {
                //        LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                //                                                               where lh.RiskMatrixId == null
                //                                                               select lh).ToList();
                //        ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                //                                                                  where c.RiskMatrixId == null
                //                                                                  select c).ToList();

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
                LikelihoodList = new List<LikelihoodDto>(){
                   new LikelihoodDto(){Id=0, Name="Almost certain", Description="Very likely to happen(Over 75%)"},
                   new LikelihoodDto(){Id=0, Name="Likely", Description="Will probably occur (51-75%)"},
                   new LikelihoodDto(){Id=0, Name="Possible", Description="May occur at some time (26-50%)"},
                   new LikelihoodDto(){Id=0, Name="Unlikely", Description="Could occur(5-25%)"},
                   new LikelihoodDto(){Id=0, Name="Rare", Description="Unlikely to occur(less than 5%)"},

                };

                ConsequencesList = new List<ConsequenceDto>(){
                   new ConsequenceDto(){Id=0, Name="Minor", Description="First Aid Injury (FAI). Minimal impact on health & safety which can be resolved by daily procedures & pre-start"},
                   new ConsequenceDto(){Id=0, Name="Serious", Description="Medical Treated Injury (MTI).Treatment requiredby physician or medical personnel(not a First-Aider)"},
                   new ConsequenceDto(){Id=0, Name="Severe", Description="Lost Time Injury (LTI).Injury sustainedto employee who is unable to work following day or perform usual duties"},
                   new ConsequenceDto(){Id=0, Name="Major", Description="Single fatality or hospitalization. Permanent disability or long term illness/injury"},
                   new ConsequenceDto(){Id=0, Name="Catastrophic", Description="Multiple fatalities or permanent debilitating injuries"},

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
                        LikelihoodList = new List<LikelihoodDto>(){
                   new LikelihoodDto(){Id=0, Name="Almost certain", Description="Very likely to happen(Over 75%)"},
                   new LikelihoodDto(){Id=0, Name="Likely", Description="Will probably occur (51-75%)"},
                   new LikelihoodDto(){Id=0, Name="Possible", Description="May occur at some time (26-50%)"},
                   new LikelihoodDto(){Id=0, Name="Unlikely", Description="Could occur(5-25%)"},
                   new LikelihoodDto(){Id=0, Name="Rare", Description="Unlikely to occur(less than 5%)"},

                };

                ConsequencesList = new List<ConsequenceDto>(){
                   new ConsequenceDto(){Id=0, Name="Minor", Description="First Aid Injury (FAI). Minimal impact on health & safety which can be resolved by daily procedures & pre-start"},
                   new ConsequenceDto(){Id=0, Name="Serious", Description="Medical Treated Injury (MTI).Treatment requiredby physician or medical personnel(not a First-Aider)"},
                   new ConsequenceDto(){Id=0, Name="Severe", Description="Lost Time Injury (LTI).Injury sustainedto employee who is unable to work following day or perform usual duties"},
                   new ConsequenceDto(){Id=0, Name="Major", Description="Single fatality or hospitalization. Permanent disability or long term illness/injury"},
                   new ConsequenceDto(){Id=0, Name="Catastrophic", Description="Multiple fatalities or permanent debilitating injuries"},

                };
                    
                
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
        private static T DictionaryToObject<T>(IDictionary<string, string> dict) where T : new()
        {
            var t = new T();
            PropertyInfo[] properties = t.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                if (!dict.Any(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase)))
                    continue;

                KeyValuePair<string, string> item = dict.First(x => x.Key.Equals(property.Name, StringComparison.InvariantCultureIgnoreCase));

                // Find which property type (int, string, double? etc) the CURRENT property is...
                Type tPropertyType = t.GetType().GetProperty(property.Name).PropertyType;

                // Fix nullables...
                Type newT = Nullable.GetUnderlyingType(tPropertyType) ?? tPropertyType;

                // ...and change the type
                object newA = Convert.ChangeType(item.Value, newT);
                t.GetType().GetProperty(property.Name).SetValue(t, newA, null);
            }
            return t;
        }
    }
}

