

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Planning.Exporting;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Planning
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEAspectSources)]
    public class TblHSEAspectSourcesAppService : GRCAppServiceBase, ITblHSEAspectSourcesAppService
    {
		 private readonly IRepository<TblHSEAspectSource> _tblHSEAspectSourceRepository;
		 private readonly ITblHSEAspectSourcesExcelExporter _tblHSEAspectSourcesExcelExporter;
		 

		  public TblHSEAspectSourcesAppService(IRepository<TblHSEAspectSource> tblHSEAspectSourceRepository, ITblHSEAspectSourcesExcelExporter tblHSEAspectSourcesExcelExporter ) 
		  {
			_tblHSEAspectSourceRepository = tblHSEAspectSourceRepository;
			_tblHSEAspectSourcesExcelExporter = tblHSEAspectSourcesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEAspectSourceForViewDto>> GetAll(GetAllTblHSEAspectSourcesInput input)
         {
			
			var filteredTblHSEAspectSources = _tblHSEAspectSourceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AspectSourceName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AspectSourceNameFilter),  e => e.AspectSourceName == input.AspectSourceNameFilter);

			var pagedAndFilteredTblHSEAspectSources = filteredTblHSEAspectSources
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEAspectSources = from o in pagedAndFilteredTblHSEAspectSources
                         select new GetTblHSEAspectSourceForViewDto() {
							TblHSEAspectSource = new TblHSEAspectSourceDto
							{
                                AspectSourceName = o.AspectSourceName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEAspectSources.CountAsync();

            return new PagedResultDto<GetTblHSEAspectSourceForViewDto>(
                totalCount,
                await tblHSEAspectSources.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEAspectSourceForViewDto> GetTblHSEAspectSourceForView(int id)
         {
            var tblHSEAspectSource = await _tblHSEAspectSourceRepository.GetAsync(id);

            var output = new GetTblHSEAspectSourceForViewDto { TblHSEAspectSource = ObjectMapper.Map<TblHSEAspectSourceDto>(tblHSEAspectSource) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSources_Edit)]
		 public async Task<GetTblHSEAspectSourceForEditOutput> GetTblHSEAspectSourceForEdit(EntityDto input)
         {
            var tblHSEAspectSource = await _tblHSEAspectSourceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEAspectSourceForEditOutput {TblHSEAspectSource = ObjectMapper.Map<CreateOrEditTblHSEAspectSourceDto>(tblHSEAspectSource)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEAspectSourceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSources_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEAspectSourceDto input)
         {
            var tblHSEAspectSource = ObjectMapper.Map<TblHSEAspectSource>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEAspectSource.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEAspectSourceRepository.InsertAsync(tblHSEAspectSource);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSources_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEAspectSourceDto input)
         {
            var tblHSEAspectSource = await _tblHSEAspectSourceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEAspectSource);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectSources_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEAspectSourceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEAspectSourcesToExcel(GetAllTblHSEAspectSourcesForExcelInput input)
         {
			
			var filteredTblHSEAspectSources = _tblHSEAspectSourceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AspectSourceName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AspectSourceNameFilter),  e => e.AspectSourceName == input.AspectSourceNameFilter);

			var query = (from o in filteredTblHSEAspectSources
                         select new GetTblHSEAspectSourceForViewDto() { 
							TblHSEAspectSource = new TblHSEAspectSourceDto
							{
                                AspectSourceName = o.AspectSourceName,
                                Id = o.Id
							}
						 });


            var tblHSEAspectSourceListDtos = await query.ToListAsync();

            return _tblHSEAspectSourcesExcelExporter.ExportToFile(tblHSEAspectSourceListDtos);
         }


    }
}