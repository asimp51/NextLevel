using GRC.HSE;
					using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Exporting;
using GRC.HSE.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE
{
	[AbpAuthorize(AppPermissions.Pages_HSEMains)]
    public class HSEMainsAppService : GRCAppServiceBase, IHSEMainsAppService
    {
		 private readonly IRepository<HSEMain> _hseMainRepository;
		 private readonly IHSEMainsExcelExporter _hseMainsExcelExporter;
		 private readonly IRepository<HSESite,int> _lookup_hseSiteRepository;
		private readonly IRepository<HSESub> _hseSubRepository;


		public HSEMainsAppService(IRepository<HSESub> hseSubRepository,IRepository<HSEMain> hseMainRepository, IHSEMainsExcelExporter hseMainsExcelExporter , IRepository<HSESite, int> lookup_hseSiteRepository) 
		  {
			_hseMainRepository = hseMainRepository;
			_hseMainsExcelExporter = hseMainsExcelExporter;
			_lookup_hseSiteRepository = lookup_hseSiteRepository;
			_hseSubRepository = hseSubRepository;


		  }

		 public async Task<PagedResultDto<GetHSEMainForViewDto>> GetAll(GetAllHSEMainsInput input)
         {
			
			var filteredHSEMains = _hseMainRepository.GetAll()
						.Include( e => e.HSESiteFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinReportingPeriodFilter != null, e => e.ReportingPeriod >= input.MinReportingPeriodFilter)
						.WhereIf(input.MaxReportingPeriodFilter != null, e => e.ReportingPeriod <= input.MaxReportingPeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter);

			var pagedAndFilteredHSEMains = filteredHSEMains
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var hseMains = from o in pagedAndFilteredHSEMains
                         join o1 in _lookup_hseSiteRepository.GetAll() on o.HSESiteId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetHSEMainForViewDto() {
							HSEMain = new HSEMainDto
							{
                                ReportingPeriod = o.ReportingPeriod,
                                Id = o.Id,
								ReportingPeriodEnd=o.ReportingPeriodEnd
							},
                         	HSESiteSiteName = s1 == null || s1.SiteName == null ? "" : s1.SiteName.ToString()
						};

            var totalCount = await filteredHSEMains.CountAsync();

            return new PagedResultDto<GetHSEMainForViewDto>(
                totalCount,
                await hseMains.ToListAsync()
            );
         }
		 
		 public async Task<GetHSEMainForViewDto> GetHSEMainForView(int id)
         {
            var hseMain = await _hseMainRepository.GetAsync(id);

            var output = new GetHSEMainForViewDto { HSEMain = ObjectMapper.Map<HSEMainDto>(hseMain) };

		    if (output.HSEMain.HSESiteId != null)
            {
                var _lookupHSESite = await _lookup_hseSiteRepository.FirstOrDefaultAsync((int)output.HSEMain.HSESiteId);
                output.HSESiteSiteName = _lookupHSESite?.SiteName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_HSEMains_Edit)]
		 public async Task<GetHSEMainForEditOutput> GetHSEMainForEdit(EntityDto input)
         {
            var hseMain = await _hseMainRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetHSEMainForEditOutput {HSEMain = ObjectMapper.Map<CreateOrEditHSEMainDto>(hseMain)};

		    if (output.HSEMain.HSESiteId != null)
            {
                var _lookupHSESite = await _lookup_hseSiteRepository.FirstOrDefaultAsync((int)output.HSEMain.HSESiteId);
                output.HSESiteSiteName = _lookupHSESite?.SiteName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditHSEMainDto input)
         {
			int? Id;
            if(input.Id == null){
				Id=await Create(input);
			}
			else{
				Id=await Update(input);
			}
			foreach(var itm in input.HSESubList)
            {
				var hseSub = ObjectMapper.Map<HSESub>(itm);
				hseSub.HSEMainId = Id;

				if (AbpSession.TenantId != null)
				{
					hseSub.TenantId = (int?)AbpSession.TenantId;
				}
				
		     await _hseSubRepository.InsertOrUpdateAsync(hseSub);

			}
         }

		 [AbpAuthorize(AppPermissions.Pages_HSEMains_Create)]
		 protected virtual async Task<int> Create(CreateOrEditHSEMainDto input)
         {
            var hseMain = ObjectMapper.Map<HSEMain>(input);

			
			if (AbpSession.TenantId != null)
			{
				hseMain.TenantId = (int?) AbpSession.TenantId;
			}
		

           return await _hseMainRepository.InsertAndGetIdAsync(hseMain);
         }

		 [AbpAuthorize(AppPermissions.Pages_HSEMains_Edit)]
		 protected virtual async Task<int> Update(CreateOrEditHSEMainDto input)
         {
            var hseMain = await _hseMainRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, hseMain);
			return (int)input.Id;

		 }

		 [AbpAuthorize(AppPermissions.Pages_HSEMains_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _hseMainRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetHSEMainsToExcel(GetAllHSEMainsForExcelInput input)
         {
			
			var filteredHSEMains = _hseMainRepository.GetAll()
						.Include( e => e.HSESiteFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinReportingPeriodFilter != null, e => e.ReportingPeriod >= input.MinReportingPeriodFilter)
						.WhereIf(input.MaxReportingPeriodFilter != null, e => e.ReportingPeriod <= input.MaxReportingPeriodFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.HSESiteSiteNameFilter), e => e.HSESiteFk != null && e.HSESiteFk.SiteName == input.HSESiteSiteNameFilter);

			var query = (from o in filteredHSEMains
                         join o1 in _lookup_hseSiteRepository.GetAll() on o.HSESiteId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetHSEMainForViewDto() { 
							HSEMain = new HSEMainDto
							{
                                ReportingPeriod = o.ReportingPeriod,
                                Id = o.Id
							},
                         	HSESiteSiteName = s1 == null || s1.SiteName == null ? "" : s1.SiteName.ToString()
						 });


            var hseMainListDtos = await query.ToListAsync();

            return _hseMainsExcelExporter.ExportToFile(hseMainListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_HSEMains)]
			public async Task<List<HSEMainHSESiteLookupTableDto>> GetAllHSESiteForTableDropdown()
			{
				return await _lookup_hseSiteRepository.GetAll()
					.Select(hseSite => new HSEMainHSESiteLookupTableDto
					{
						Id = hseSite.Id,
						DisplayName = hseSite == null || hseSite.SiteName == null ? "" : hseSite.SiteName.ToString()
					}).ToListAsync();
			}
							
    }
}