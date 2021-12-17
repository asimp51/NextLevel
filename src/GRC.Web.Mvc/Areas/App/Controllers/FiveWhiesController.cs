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

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FiveWhies)]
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
       

			 [AbpMvcAuthorize(AppPermissions.Pages_FiveWhies_Create, AppPermissions.Pages_FiveWhies_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id)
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

				return PartialView("_CreateOrEditModal", viewModel);
			}


        [HttpPost]
        public async Task<ViewComponentResult> GetWhysVC(int? id,bool isEdit)
        {

            return ViewComponent("FiveY", new {id=id,isEdit= isEdit});
        }

        public async Task<ActionResult> ViewFiveWhy(int id)
        {
            StringBuilder sb = new StringBuilder();
            string html = string.Empty;
            string html1 = string.Empty;

            var parameters = new SqlParameter[] {
                new  SqlParameter("@WhyId", id)
            };
            var SPdata = ObjectMapper.Map<List<dynamic>>(await _storeProcedureRepository.GetStoreProcedureService("GetFiveWhys", parameters));
            // ViewBag.data = ObjectMapper.Map<List<FiveWhyDto>>(SPdata.ToList();
            var SP= SPdata.GroupBy(c => c.ParentId).ToList();
            var data = SPdata.GroupBy(c => new { c.ParentId, c.RowNo, c.Id }).ToList();
      
             foreach (var itm in SP)
            {
                int k = 1;
                int j = 1;
                string parentid = string.Empty;

                foreach (var itm1 in itm)
                {
                    string childid = string.Empty;
                    string siblingid = string.Empty;
                    if (j == 1 && itm.FirstOrDefault().ParentId!=0)
                    {
                        var firstchild = data.Where(c => c.Key.Id == itm1.ParentId).FirstOrDefault();
                        if (firstchild != null)
                        {
                            parentid = firstchild.FirstOrDefault().RowNo.ToString(); ;
                        }
                        
                        j++;
                    }
                    if (k==1)
                    {
                        var firstchild = SP.Where(c => c.Key == itm1.Id).FirstOrDefault();
                        if (firstchild != null)
                        {
                            childid = firstchild.FirstOrDefault().RowNo.ToString();
                        }
                        k++;
                    }
                    
                        var Subchild = SP.Where(c => c.Key == itm1.ParentId).FirstOrDefault();
                    var rt = Subchild.Where(c => c.Id > itm1.Id).FirstOrDefault();
                    if (rt != null)
                    {
                        siblingid = rt.RowNo.ToString();
                    }
                     html += "<div id='node_" + itm1.RowNo + "' class='window hidden mynode'" +
              "data-id='" + itm1.RowNo + "'" +
              "data-myid='" + itm1.Id + "'" +
           "data-parent='" + parentid + "'" +
           "data-first-child='" + childid + "'" +
           "data-next-sibling='" + siblingid + "'> " +
            itm1.Question +
              "</div>";
                }
         
         }
            
            ViewBag.data = html;
          

            return PartialView("_ViewFiveWhy");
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

    }

}