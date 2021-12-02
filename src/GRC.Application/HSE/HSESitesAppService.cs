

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
	[AbpAuthorize(AppPermissions.Pages_HSESites)]
    public class HSESitesAppService : GRCAppServiceBase, IHSESitesAppService
    {
		 private readonly IRepository<HSESite> _hseSiteRepository;
		 private readonly IHSESitesExcelExporter _hseSitesExcelExporter;
		 

		  public HSESitesAppService(IRepository<HSESite> hseSiteRepository, IHSESitesExcelExporter hseSitesExcelExporter ) 
		  {
			_hseSiteRepository = hseSiteRepository;
			_hseSitesExcelExporter = hseSitesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetHSESiteForViewDto>> GetAll(GetAllHSESitesInput input)
         {
			
			var filteredHSESites = _hseSiteRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SiteName.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SiteNameFilter),  e => e.SiteName == input.SiteNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter),  e => e.Location == input.LocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter),  e => e.FileName == input.FileNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter),  e => e.FileExtension == input.FileExtensionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
						.WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter);

			var pagedAndFilteredHSESites = filteredHSESites
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var hseSites = from o in pagedAndFilteredHSESites
                         select new GetHSESiteForViewDto() {
							HSESite = new HSESiteDto
							{
                                SiteName = o.SiteName,
                                Location = o.Location,
                                FileName = o.FileName,
                                FileExtension = o.FileExtension,
                                FilePath = o.FilePath,
                                FileSize = o.FileSize,
                                Id = o.Id
							}
						};

            var totalCount = await filteredHSESites.CountAsync();

            return new PagedResultDto<GetHSESiteForViewDto>(
                totalCount,
                await hseSites.ToListAsync()
            );
         }
		 
		 public async Task<GetHSESiteForViewDto> GetHSESiteForView(int id)
         {
            var hseSite = await _hseSiteRepository.GetAsync(id);

            var output = new GetHSESiteForViewDto { HSESite = ObjectMapper.Map<HSESiteDto>(hseSite) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_HSESites_Edit)]
		 public async Task<GetHSESiteForEditOutput> GetHSESiteForEdit(EntityDto input)
         {
            var hseSite = await _hseSiteRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetHSESiteForEditOutput {HSESite = ObjectMapper.Map<CreateOrEditHSESiteDto>(hseSite)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditHSESiteDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_HSESites_Create)]
		 protected virtual async Task Create(CreateOrEditHSESiteDto input)
         {
            var hseSite = ObjectMapper.Map<HSESite>(input);

			
			if (AbpSession.TenantId != null)
			{
				hseSite.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _hseSiteRepository.InsertAsync(hseSite);
         }

		 [AbpAuthorize(AppPermissions.Pages_HSESites_Edit)]
		 protected virtual async Task Update(CreateOrEditHSESiteDto input)
         {
            var hseSite = await _hseSiteRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, hseSite);
         }

		 [AbpAuthorize(AppPermissions.Pages_HSESites_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _hseSiteRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetHSESitesToExcel(GetAllHSESitesForExcelInput input)
         {
			
			var filteredHSESites = _hseSiteRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SiteName.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.FileName.Contains(input.Filter) || e.FileExtension.Contains(input.Filter) || e.FilePath.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SiteNameFilter),  e => e.SiteName == input.SiteNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter),  e => e.Location == input.LocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileNameFilter),  e => e.FileName == input.FileNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FileExtensionFilter),  e => e.FileExtension == input.FileExtensionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(input.MinFileSizeFilter != null, e => e.FileSize >= input.MinFileSizeFilter)
						.WhereIf(input.MaxFileSizeFilter != null, e => e.FileSize <= input.MaxFileSizeFilter);

			var query = (from o in filteredHSESites
                         select new GetHSESiteForViewDto() { 
							HSESite = new HSESiteDto
							{
                                SiteName = o.SiteName,
                                Location = o.Location,
                                FileName = o.FileName,
                                FileExtension = o.FileExtension,
                                FilePath = o.FilePath,
                                FileSize = o.FileSize,
                                Id = o.Id
							}
						 });


            var hseSiteListDtos = await query.ToListAsync();

            return _hseSitesExcelExporter.ExportToFile(hseSiteListDtos);
         }


    }
}