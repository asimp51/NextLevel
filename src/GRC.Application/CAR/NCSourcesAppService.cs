

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CAR.Exporting;
using GRC.CAR.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CAR
{
	[AbpAuthorize(AppPermissions.Pages_NCSources)]
    public class NCSourcesAppService : GRCAppServiceBase, INCSourcesAppService
    {
		 private readonly IRepository<NCSource> _ncSourceRepository;
		 private readonly INCSourcesExcelExporter _ncSourcesExcelExporter;
		 

		  public NCSourcesAppService(IRepository<NCSource> ncSourceRepository, INCSourcesExcelExporter ncSourcesExcelExporter ) 
		  {
			_ncSourceRepository = ncSourceRepository;
			_ncSourcesExcelExporter = ncSourcesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetNCSourceForViewDto>> GetAll(GetAllNCSourcesInput input)
         {
			
			var filteredNCSources = _ncSourceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredNCSources = filteredNCSources
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var ncSources = from o in pagedAndFilteredNCSources
                         select new GetNCSourceForViewDto() {
							NCSource = new NCSourceDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredNCSources.CountAsync();

            return new PagedResultDto<GetNCSourceForViewDto>(
                totalCount,
                await ncSources.ToListAsync()
            );
         }
		 
		 public async Task<GetNCSourceForViewDto> GetNCSourceForView(int id)
         {
            var ncSource = await _ncSourceRepository.GetAsync(id);

            var output = new GetNCSourceForViewDto { NCSource = ObjectMapper.Map<NCSourceDto>(ncSource) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_NCSources_Edit)]
		 public async Task<GetNCSourceForEditOutput> GetNCSourceForEdit(EntityDto input)
         {
            var ncSource = await _ncSourceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetNCSourceForEditOutput {NCSource = ObjectMapper.Map<CreateOrEditNCSourceDto>(ncSource)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditNCSourceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_NCSources_Create)]
		 protected virtual async Task Create(CreateOrEditNCSourceDto input)
         {
            var ncSource = ObjectMapper.Map<NCSource>(input);

			
			if (AbpSession.TenantId != null)
			{
				ncSource.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ncSourceRepository.InsertAsync(ncSource);
         }

		 [AbpAuthorize(AppPermissions.Pages_NCSources_Edit)]
		 protected virtual async Task Update(CreateOrEditNCSourceDto input)
         {
            var ncSource = await _ncSourceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ncSource);
         }

		 [AbpAuthorize(AppPermissions.Pages_NCSources_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ncSourceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetNCSourcesToExcel(GetAllNCSourcesForExcelInput input)
         {
			
			var filteredNCSources = _ncSourceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredNCSources
                         select new GetNCSourceForViewDto() { 
							NCSource = new NCSourceDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var ncSourceListDtos = await query.ToListAsync();

            return _ncSourcesExcelExporter.ExportToFile(ncSourceListDtos);
         }


    }
}