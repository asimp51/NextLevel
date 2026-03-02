using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.SalesAreas;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.SalesVisitManager;
using GRC.SalesVisitManager.Dtos;
using GRC.LookUps;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_SalesAreas)]
    public class SalesAreasController : GRCControllerBase
    {
        private readonly ISalesAreasAppService _salesAreasAppService;
        private readonly IRepository<Country> _countryRepository;

        public SalesAreasController(ISalesAreasAppService salesAreasAppService, IRepository<Country> countryRepository)
        {
            _salesAreasAppService = salesAreasAppService;
            _countryRepository = countryRepository;

        }

        public ActionResult Index()
        {
            var model = new SalesAreasViewModel
            {
                FilterText = ""
            };

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_SalesAreas_Create, AppPermissions.Pages_SalesAreas_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetSalesAreaForEditOutput getSalesAreaForEditOutput;

            if (id.HasValue)
            {
                getSalesAreaForEditOutput = await _salesAreasAppService.GetSalesAreaForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getSalesAreaForEditOutput = new GetSalesAreaForEditOutput
                {
                    SalesArea = new CreateOrEditSalesAreaDto()
                };
            }

            List<SalesAreaCountryLookupTableDto> countries;
            using (CurrentUnitOfWork.DisableFilter(AbpDataFilters.MayHaveTenant))
            {
                countries = await _countryRepository.GetAll()
                    .Select(c => new SalesAreaCountryLookupTableDto { Id = c.Id, DisplayName = c.name })
                    .OrderBy(c => c.DisplayName)
                    .ToListAsync();
            }

            var viewModel = new CreateOrEditSalesAreaModalViewModel()
            {
                SalesArea = getSalesAreaForEditOutput.SalesArea,
                CountryList = countries,
            };

            return PartialView("_CreateOrEditModal", viewModel);
        }

    }
}