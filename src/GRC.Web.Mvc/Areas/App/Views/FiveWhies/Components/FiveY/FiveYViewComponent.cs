using Abp.Domain.Repositories;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.CAR;
using Microsoft.EntityFrameworkCore;
using GRC.CAR.Dtos;

namespace GRC.Web.Areas.App.Views.FiveWhies.Components.FiveY
{
    public class FiveYViewComponent : GRCViewComponent
    {
       		 private readonly IRepository<FiveWhy> _fiveWhyRepository;


        public FiveYViewComponent(IRepository<FiveWhy> fiveWhyRepository)
        {
            _fiveWhyRepository = fiveWhyRepository;
        }


        public async Task<IViewComponentResult> InvokeAsync(bool isEdit,int? Type,int? id= 0)
        {

            ViewBag.FiveY=new List<FiveWhyDto>() ;
            ViewBag.BackFiveY = new FiveWhyDto();
            ViewBag.Type = Type;
            ViewBag.Id = id;



            if (isEdit)
            {
                ViewBag.BackFiveY = ObjectMapper.Map<FiveWhyDto>((from p in await _fiveWhyRepository.GetAllListAsync()
                                                                  where p.Id == id
                                                                  select p).FirstOrDefault());

                var v = ObjectMapper.Map<List<FiveWhyDto>>(from p in await _fiveWhyRepository.GetAllListAsync()
                         where p.ParentId == id
                         select p).ToList();

               
                //var fiveWhyRepositoryCounts = await _fiveWhyRepository.GetAll().Where(c=>c.Id==id).

                //  .GroupBy(x => x.ParentId)
                //  .Select(groupedfiveWhy => new
                //  {
                //      ParentId = groupedfiveWhy.Key,
                //      count = groupedfiveWhy.Count()
                //  }).ToDictionaryAsync(x => x.ParentId, y => y.count);
                ViewBag.FiveY = v;
            }
            else
            {
                ViewBag.FiveY = ObjectMapper.Map<FiveWhyDto>((from p in await _fiveWhyRepository.GetAllListAsync()
                                                                  where p.Id == id
                                                                  select p).FirstOrDefault());

              


                //var fiveWhyRepositoryCounts = await _fiveWhyRepository.GetAll().Where(c=>c.Id==id).

                //  .GroupBy(x => x.ParentId)
                //  .Select(groupedfiveWhy => new
                //  {
                //      ParentId = groupedfiveWhy.Key,
                //      count = groupedfiveWhy.Count()
                //  }).ToDictionaryAsync(x => x.ParentId, y => y.count);
            }
            ViewBag.isEdit = isEdit;

            return View();
            

        }

    }
}
