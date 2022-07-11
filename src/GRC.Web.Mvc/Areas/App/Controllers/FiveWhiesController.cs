using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FiveWhies;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.CAR;
using GRC.CAR.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using System.Collections.Generic;
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class FiveWhiesController : GRCControllerBase
    {
        private readonly IFiveWhiesAppService _fiveWhiesAppService;
        private readonly IRepository<FiveWhy> _fiveWhyRepository;
        private readonly IStoreProcedureRepository _storeProcedureRepository;

        public FiveWhiesController(IStoreProcedureRepository storeProcedureRepository,IRepository<FiveWhy> fiveWhyRepositor,IFiveWhiesAppService fiveWhiesAppService)
        {
            _fiveWhiesAppService = fiveWhiesAppService;
            _fiveWhyRepository = fiveWhyRepositor;
            _storeProcedureRepository = storeProcedureRepository;
        }

        public ActionResult Index()
        {
            var model = new FiveWhiesViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? Type)
			{
				GetFiveWhyForEditOutput getFiveWhyForEditOutput;

				if (id.HasValue){
					getFiveWhyForEditOutput = await _fiveWhiesAppService.GetFiveWhyForEdit(new EntityDto { Id = (int) id });
				}
				else {
					getFiveWhyForEditOutput = new GetFiveWhyForEditOutput{
						FiveWhy = new CreateOrEditFiveWhyDto()
					};
				}

				var viewModel = new CreateOrEditFiveWhyModalViewModel()
				{
					FiveWhy = getFiveWhyForEditOutput.FiveWhy,                
				};
            ViewBag.Type = Type;

                return PartialView("_CreateOrEditModal", viewModel);
			}


        [HttpPost]
        public async Task<ViewComponentResult> GetWhysVC(int? id,bool isEdit,int? Type)
        {

            return ViewComponent("FiveY", new {id=id,isEdit= isEdit, Type = Type });
        }

        public async Task<PartialViewResult> ViewFiveWhy(int id, int? Type)
        {
            StringBuilder sb = new StringBuilder();
            string html = string.Empty;
            string html1 = string.Empty;
            var parameters = new SqlParameter[] {
                new  SqlParameter("@WhyId", id)
            };
            var FW = new FiveWhyForEditOutput();
            if (Type == 1)
            {
              
                var SPdata = ObjectMapper.Map<List<dynamic>>(await _storeProcedureRepository.GetStoreProcedureService("GetFiveWhys", parameters));
                // ViewBag.data = ObjectMapper.Map<List<FiveWhyDto>>(SPdata.ToList();
                var SP = SPdata.GroupBy(c => c.ParentId).ToList();
               // var Child = SPdata.Where(c=>c.ParentId !=null).ToList();

                var data = SPdata.GroupBy(c => new { c.ParentId, c.RowNo, c.Id }).ToList();
                int k = 1;
                foreach (var itm in SP)
                {
                    int j = 1;
                    string parentid = string.Empty;

                    foreach (var itm1 in itm)
                    {
                        string childid = string.Empty;
                        string siblingid = string.Empty;
                        if (j == 1 && itm.FirstOrDefault().RowNo != 1)
                        {
                            var firstchild = data.Where(c => c.Key.Id == itm1.ParentId).FirstOrDefault();
                            if (firstchild != null)
                            {
                                parentid = firstchild.FirstOrDefault().RowNo.ToString();
                            }

                            j++;
                        }
                         if (k==1)
                         {
                        
                            childid = "2";
                        
                             k++;
                          }
                        else
                        {
                            if (itm.FirstOrDefault().RowNo != 1)
                            {
                                var firstchild1 = SPdata.Where(c =>c.ParentId== itm1.Id).FirstOrDefault();
                                if (firstchild1 != null)
                                {
                                    childid = firstchild1.RowNo.ToString();
                                }
                            }
                        }

                        var Subchild = SP.Where(c => c.Key == itm1.ParentId).FirstOrDefault();
                        var rt = Subchild.Where(c => c.Id > itm1.Id).FirstOrDefault();
                        if (rt != null)
                        {
                            siblingid = rt.RowNo.ToString();
                        }
                        html += "<div id='node_" + itm1.RowNo + "' class='window hidden mynode " + itm1.Color + "' " +
                 "data-id='" + itm1.RowNo + "'" +
                 "data-myid='" + itm1.Id + "'" +
              "data-parent='" + parentid + "'" +
              "data-first-child='" + childid + "'" +
              "data-next-sibling='" + siblingid + "'> " +
              "<div class='panel-toolbar' style='float: right;'>" +
                    "<a class='btn btn-toolbar-master waves-effect waves-themed' data-toggle='dropdown' aria-expanded='false'><i class='fal fa-ellipsis-v'></i></a>" +
                    "<div class='dropdown-menu dropdown-menu-animated dropdown-menu-right p-0'>" +

                        "<div class='dropdown-multilevel dropdown-multilevel-left'>" +

                           
                                    "<a href='javascript:void(0);' data-bg= 'bg-primary-100' class='btn d-inline-block bg-primary-100 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-200' class='btn d-inline-block bg-primary-200 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-300' class='btn d-inline-block bg-primary-300 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-400' class='btn d-inline-block bg-primary-400 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-500' class='btn d-inline-block bg-primary-500 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-600' class='btn d-inline-block bg-primary-600 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-700' class='btn d-inline-block bg-primary-700 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-800' class='btn d-inline-block bg-primary-800 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-primary-900' class='btn d-inline-block bg-primary-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-100' class='btn d-inline-block bg-success-100 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-200' class='btn d-inline-block bg-success-200 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-300' class='btn d-inline-block bg-success-300 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-400' class='btn d-inline-block bg-success-400 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-500' class='btn d-inline-block bg-success-500 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-600' class='btn d-inline-block bg-success-600 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-700' class='btn d-inline-block bg-success-700 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-800' class='btn d-inline-block bg-success-800 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-success-900' class='btn d-inline-block bg-success-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-100' class='btn d-inline-block bg-info-100 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-200' class='btn d-inline-block bg-info-200 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-300' class='btn d-inline-block bg-info-300 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-400' class='btn d-inline-block bg-info-400 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-500' class='btn d-inline-block bg-info-500 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-600' class='btn d-inline-block bg-info-600 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-700' class='btn d-inline-block bg-info-700 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-800' class='btn d-inline-block bg-info-800 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-900' class='btn d-inline-block bg-info-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-900' class='btn d-inline-block bg-info-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-info-900' class='btn d-inline-block bg-info-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-100' class='btn d-inline-block bg-danger-100 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-200' class='btn d-inline-block bg-danger-200 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-300' class='btn d-inline-block bg-danger-300 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-400' class='btn d-inline-block bg-danger-400 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-500' class='btn d-inline-block bg-danger-500 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-600' class='btn d-inline-block bg-danger-600 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-700' class='btn d-inline-block bg-danger-700 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-800' class='btn d-inline-block bg-danger-800 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-danger-900' class='btn d-inline-block bg-danger-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-100' class='btn d-inline-block bg-warning-100 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-200' class='btn d-inline-block bg-warning-200 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-300' class='btn d-inline-block bg-warning-300 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-400' class='btn d-inline-block bg-warning-400 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-500' class='btn d-inline-block bg-warning-500 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-600' class='btn d-inline-block bg-warning-600 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-700' class='btn d-inline-block bg-warning-700 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-800' class='btn d-inline-block bg-warning-800 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-warning-900' class='btn d-inline-block bg-warning-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-100' class='btn d-inline-block bg-fusion-100 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-200' class='btn d-inline-block bg-fusion-200 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-300' class='btn d-inline-block bg-fusion-300 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-400' class='btn d-inline-block bg-fusion-400 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-500' class='btn d-inline-block bg-fusion-500 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-600' class='btn d-inline-block bg-fusion-600 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-700' class='btn d-inline-block bg-fusion-700 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-800' class='btn d-inline-block bg-fusion-800 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='bg-fusion-900' class='btn d-inline-block bg-fusion-900 width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                    "<a href='javascript:void(0);' data-bg='' class='btn d-inline-block bg-white border width-2 height-2 p-0 rounded-0 waves-effect waves-themed' style='margin:1px'></a>" +
                                "</div>" +

                        "</div>" +
                    "</div>" +
               itm1.Question +
                 "</div>";
                    }

                }
                //ViewBag.data = html;
                //ViewBag.Type = 1;
                FW.Html = html;
                FW.Type = 1;
            }
            else
            {
                
                var fw = ObjectMapper.Map<List<dynamic>>(await _storeProcedureRepository.GetStoreProcedureService("GetFiveWhys", parameters));// await _fiveWhyRepository.GetAllListAsync();
                var SP =  GetProblemHierachy(fw.AsEnumerable(), null);


                //ViewBag.data = JsonConvert.SerializeObject(SP.FirstOrDefault(), Formatting.Indented);
                //ViewBag.Type = 2;
                FW.Html = JsonConvert.SerializeObject(SP.FirstOrDefault(), Formatting.Indented); ;
                FW.Type = 2;

            }


            return PartialView("_ViewFiveWhy",FW);
        }
       
        public async Task<PartialViewResult> ViewFiveWhyModal(int id)
        {
			var getFiveWhyForViewDto = await _fiveWhiesAppService.GetFiveWhyForView(id);

            var model = new FiveWhyViewModel()
            {
                FiveWhy = getFiveWhyForViewDto.FiveWhy
            };

            return PartialView("_ViewFiveWhyModal", model);
        }
        public IEnumerable<Parent> GetProblemHierachy(IEnumerable<dynamic> allEmployees, dynamic parentEmployee)
        {
            int? parentEmployeeId = 0;

            if (parentEmployee != null)
                parentEmployeeId = parentEmployee.Id;

            var childEmployees = allEmployees.Where(e => e.ParentId == parentEmployeeId);

            Collection<Parent> hierarchy = new Collection<Parent>();

            foreach (var emp in childEmployees)
                hierarchy.Add(new Parent() { name = emp.Question, children = GetProblemHierachy(allEmployees, emp) });

            return hierarchy;
        }
        public class Parent
        {
          

            public string name { get; set; }
            public IEnumerable<Parent> children { get; set; }

        }

    }

    public class HierarchyNode<T> where T : class
    {
        public T Entity { get; set; }
        public IEnumerable<HierarchyNode<T>> ChildNodes { get; set; }
        public int Depth { get; set; }
    }

    public static class LinqExtensionMethods
    {
        private static System.Collections.Generic.IEnumerable<HierarchyNode<TEntity>> CreateHierarchy<TEntity, TProperty>
          (IEnumerable<TEntity> allItems, TEntity parentItem,
          Func<TEntity, TProperty> idProperty, Func<TEntity, TProperty> parentIdProperty, int depth) where TEntity : class
        {
            IEnumerable<TEntity> childs;

            if (parentItem == null)
                childs = allItems.Where(i => parentIdProperty(i).Equals(default(TProperty)));
            else
                childs = allItems.Where(i => parentIdProperty(i).Equals(idProperty(parentItem)));

            if (childs.Count() > 0)
            {
                depth++;

                foreach (var item in childs)
                    yield return new HierarchyNode<TEntity>()
                    {
                        Entity = item,
                        ChildNodes = CreateHierarchy<TEntity, TProperty>
                      (allItems, item, idProperty, parentIdProperty, depth),
                        Depth = depth
                    };
            }
        }

        /// <summary>
        /// LINQ IEnumerable AsHierachy() extension method
        /// </summary>
        /// <typeparam name="TEntity">Entity class</typeparam>
        /// <typeparam name="TProperty">Property of entity class</typeparam>
        /// <param name="allItems">Flat collection of entities</param>
        /// <param name="idProperty">Reference to Id/Key of entity</param>
        /// <param name="parentIdProperty">Reference to parent Id/Key</param>
        /// <returns>Hierarchical structure of entities</returns>
        public static System.Collections.Generic.IEnumerable<HierarchyNode<TEntity>> AsHierarchy<TEntity, TProperty>
          (this IEnumerable<TEntity> allItems, Func<TEntity, TProperty> idProperty, Func<TEntity, TProperty> parentIdProperty)
          where TEntity : class
        {
            return CreateHierarchy(allItems, default(TEntity), idProperty, parentIdProperty, 0);
        }
    }
 }


