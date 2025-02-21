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
using Newtonsoft.Json;
using Hangfire.Storage;
using Newtonsoft.Json.Linq;
using ThirdParty.Json.LitJson;

namespace GRC.Web.Areas.App.Views.Shared.Components.RiskMatrixTool
{
    public class RiskMatrixToolViewComponent : GRCViewComponent
    {
        private readonly IRepository<Likelihood> _likelihoodRepository;
        private readonly IRepository<Consequence> _consequenceRepository;
        private readonly IRepository<LegendKey> _legendKeyRepository;
        private readonly IRepository<RiskMatrix> _riskMatrixRepository;

        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public RiskMatrixToolViewComponent(IRepository<RiskMatrix> riskMatrixRepository, IStoreProcedureRepository storeProcedureRepository, IUnitOfWorkManager unitOfWorkManager, IRepository<LegendKey> legendKeyRepository, IRepository<Consequence> consequenceRepository, IRepository<Likelihood> likelihoodRepository)
        {
            _likelihoodRepository = likelihoodRepository;
            _consequenceRepository = consequenceRepository;
            _legendKeyRepository = legendKeyRepository;
            _unitOfWorkManager = unitOfWorkManager;
            _storeProcedureRepository = storeProcedureRepository;
            _riskMatrixRepository = riskMatrixRepository;
        }

        [UnitOfWork]
        public async Task<IViewComponentResult> InvokeAsync(string jdata, bool IsTool, int? RiskId, int? id, int? Type, string RiskCode, bool IsHeatMap = false, bool IsViewMatrix = false, bool IsReset = false)
        {
            ViewBag.MatrixId = id;
            ViewBag.IsHeatMap = IsHeatMap;
            ViewBag.IsTool = IsTool;
            ViewBag.IsViewMatrix = IsViewMatrix;
            ViewBag.data = null;
            ViewBag.data1 = null;
            ViewBag.data2 = null;
            ViewBag.type = Type;
            ViewBag.jdata = true;
            ViewBag.JsonData = null;

            ViewBag.RiskCode = RiskCode;
            if (jdata == null)
                ViewBag.jdata = false;
            List<LegendKeyDto> LegendKeyList = new List<LegendKeyDto>();
            List<LikelihoodDto> LikelihoodList = new List<LikelihoodDto>();
            List<ConsequenceDto> ConsequencesList = new List<ConsequenceDto>();
            List<TdData> TdCellData = new List<TdData>();// Assuming you have a class for this  
            if (IsViewMatrix)
            {
                var rm = await _riskMatrixRepository.GetAsync((int)id);
                if (rm.JsonData != null)
                {
                    ViewBag.JsonData = JsonConvert.SerializeObject(rm.JsonData);
                    ViewBag.jdata = true;
                    LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                         where lk.RiskMatrixId == id
                                                                         select lk).ToList();
                }
                else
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
               
               
            }

            else if (IsHeatMap)
            {
                var rm = await _riskMatrixRepository.GetAsync((int)id);

                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();
                if (rm.JsonData != null)
                {
                    ViewBag.JsonData = JsonConvert.SerializeObject(rm.JsonData);
                    ViewBag.jdata = true;
                }
                else
                {
                    LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                                                                           where lh.RiskMatrixId == id
                                                                           select lh).ToList();
                    ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                                                                              where c.RiskMatrixId == id
                                                                              select c).ToList();
                }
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

                var parameters2 = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new  SqlParameter("@RiskId", RiskId)

            };
                IEnumerable<dynamic> data2 = await _storeProcedureRepository.GetStoreProcedureService("SpecificCRiskMap", parameters2);



                ViewBag.data = data;
                ViewBag.data1 = data1;
                ViewBag.data2 = data2;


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

            }
            else if(IsTool && id != null)
            {
                var rm = await _riskMatrixRepository.GetAsync((int)id);

                LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                     where lk.RiskMatrixId == id
                                                                     select lk).ToList();

                if (rm.JsonData != null)
                {
                    ViewBag.JsonData = JsonConvert.SerializeObject(rm.JsonData);
                    ViewBag.jdata = true;
                    ViewBag.type = Type;

                    var data = JArray.Parse(rm.JsonData);



                    foreach (var row in data)
                    {
                        foreach (var cell in row)
                        {
                            var hiddenInputs = cell["hiddenInputs"].ToObject<Dictionary<string, JToken>>();

                            if (hiddenInputs != null && hiddenInputs.Count > 0)
                            {
                                foreach (var key in hiddenInputs.Keys)
                                {
                                    if (key.StartsWith("LHTName"))
                                    {
                                        var index = key.Substring(7);
                                        var name = hiddenInputs[$"LHTName{index}"]?.ToString();
                                        var description = hiddenInputs[$"LHTDesc{index}"]?.ToString();
                                        var percentage = hiddenInputs[$"LHTPerc{index}"]?.ToString() ?? "0";
                                        if (!string.IsNullOrEmpty(name))
                                        {
                                            LikelihoodList.Add(new LikelihoodDto
                                            {
                                                Name = name,
                                                Description = description,
                                                Percentage = Convert.ToDecimal(percentage)
                                            });
                                        }
                                    }
                                    else if (key.StartsWith("CTName"))
                                    {
                                        var index = key.Substring(6);
                                        var name = hiddenInputs[$"CTName{index}"]?.ToString();
                                        var description = hiddenInputs[$"CTDesc{index}"]?.ToString();
                                        var min = hiddenInputs[$"CTMin{index}"]?.ToString() ?? "0";
                                        var max = hiddenInputs[$"CTMax{index}"]?.ToString() ?? "0";
                                        if (!string.IsNullOrEmpty(name))
                                        {
                                            ConsequencesList.Add(new ConsequenceDto
                                            {
                                                Name = name,
                                                Description = description,
                                                Min = Convert.ToDecimal(min),
                                                Max = Convert.ToDecimal(max)
                                            });
                                        }
                                    }
                                }
                            }
                            else if (cell["tag"].ToString().Trim().Equals("td", StringComparison.OrdinalIgnoreCase))
                            {
                                // Handle cells with tag "td" for likelihoods and consequences  
                                TdCellData.Add(new TdData
                                {
                                    Id = cell["id"]?.ToString(),
                                    Value = cell["value"]?.ToString(),
                                    Color = cell["color"]?.ToString(),
                                    Title = cell["title"]?.ToString()
                                });
                            }

                        }
                    }
                }
                else
                {
                    ViewBag.type = Type;

                    LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                                                                           where lh.RiskMatrixId == id
                                                                           select lh).ToList();
                    ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                                                                              where c.RiskMatrixId == id
                                                                              select c).ToList();
                }
            }
            else if (id != null)
            {
                var rm = await _riskMatrixRepository.GetAsync((int)id);
                if (Type == 1)
                {
                    LegendKeyList = ObjectMapper.Map<List<LegendKeyDto>>(from lk in await _legendKeyRepository.GetAllListAsync()
                                                                         where lk.RiskMatrixId == id
                                                                         select lk).ToList();

                    if (rm.JsonData != null)
                    {
                        ViewBag.JsonData = JsonConvert.SerializeObject(rm.JsonData);
                        ViewBag.jdata = true;
                        ViewBag.type = Type;

                        var data = JArray.Parse(rm.JsonData);



                        foreach (var row in data)
                        {
                            foreach (var cell in row)
                            {
                                var hiddenInputs = cell["hiddenInputs"].ToObject<Dictionary<string, JToken>>();

                                if (hiddenInputs != null && hiddenInputs.Count > 0)
                                {
                                    foreach (var key in hiddenInputs.Keys)
                                    {
                                        if (key.StartsWith("LHTName"))
                                        {
                                            var index = key.Substring(7);
                                            var name = hiddenInputs[$"LHTName{index}"]?.ToString();
                                            var description = hiddenInputs[$"LHTDesc{index}"]?.ToString();
                                            var percentage = hiddenInputs[$"LHTPerc{index}"]?.ToString() ?? "0";
                                            if (!string.IsNullOrEmpty(name))
                                            {
                                                LikelihoodList.Add(new LikelihoodDto
                                                {
                                                    Name = name,
                                                    Description = description,
                                                    Percentage = Convert.ToDecimal(percentage)
                                                });
                                            }
                                        }
                                        else if (key.StartsWith("CTName"))
                                        {
                                            var index = key.Substring(6);
                                            var name = hiddenInputs[$"CTName{index}"]?.ToString();
                                            var description = hiddenInputs[$"CTDesc{index}"]?.ToString();
                                            var min = hiddenInputs[$"CTMin{index}"]?.ToString() ?? "0";
                                            var max = hiddenInputs[$"CTMax{index}"]?.ToString() ?? "0";
                                            if (!string.IsNullOrEmpty(name))
                                            {
                                                ConsequencesList.Add(new ConsequenceDto
                                                {
                                                    Name = name,
                                                    Description = description,
                                                    Min = Convert.ToDecimal(min),
                                                    Max = Convert.ToDecimal(max)
                                                });
                                            }
                                        }
                                    }
                                }
                                else if (cell["tag"].ToString().Trim().Equals("td", StringComparison.OrdinalIgnoreCase))
                                {
                                    // Handle cells with tag "td" for likelihoods and consequences  
                                    TdCellData.Add(new TdData
                                    {
                                        Id = cell["id"]?.ToString(),
                                        Value = cell["value"]?.ToString(),
                                        Color = cell["color"]?.ToString(),
                                        Title = cell["title"]?.ToString()
                                    });
                                }

                            }
                        }
                    }
                    else
                    {
                        ViewBag.type = Type;

                        LikelihoodList = ObjectMapper.Map<List<LikelihoodDto>>(from lh in await _likelihoodRepository.GetAllListAsync()
                                                                               where lh.RiskMatrixId == id
                                                                               select lh).ToList();
                        ConsequencesList = ObjectMapper.Map<List<ConsequenceDto>>(from c in await _consequenceRepository.GetAllListAsync()
                                                                                  where c.RiskMatrixId == id
                                                                                  select c).ToList();
                    }
                }
                else
                {
                    if (rm.JsonData != null)
                    {
                        ViewBag.JsonData = JsonConvert.SerializeObject(rm.JsonData);
                        ViewBag.jdata = true;
                        ViewBag.type = Type;

                    }
                    else
                    {
                        ViewBag.jdata = false;
                        ViewBag.type = Type;

                    }
                }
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
                LikelihoodList = LikelihoodList,
                ConsequencesList = ConsequencesList,
                IsTool = IsTool,
                TdCellData = TdCellData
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

