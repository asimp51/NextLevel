

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_InjuryNatures)]
    public class InjuryNaturesAppService : GRCAppServiceBase, IInjuryNaturesAppService
    {
		 private readonly IRepository<InjuryNature> _injuryNatureRepository;
		 private readonly IInjuryNaturesExcelExporter _injuryNaturesExcelExporter;
		 

		  public InjuryNaturesAppService(IRepository<InjuryNature> injuryNatureRepository, IInjuryNaturesExcelExporter injuryNaturesExcelExporter ) 
		  {
			_injuryNatureRepository = injuryNatureRepository;
			_injuryNaturesExcelExporter = injuryNaturesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInjuryNatureForViewDto>> GetAll(GetAllInjuryNaturesInput input)
         {
			
			var filteredInjuryNatures = _injuryNatureRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.InjuryNatureName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryNatureFilter),  e => e.InjuryNatureName == input.InjuryNatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredInjuryNatures = filteredInjuryNatures
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var injuryNatures = from o in pagedAndFilteredInjuryNatures
                         select new GetInjuryNatureForViewDto() {
							InjuryNature = new InjuryNatureDto
							{
								InjuryNatureName = o.InjuryNatureName,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInjuryNatures.CountAsync();

            return new PagedResultDto<GetInjuryNatureForViewDto>(
                totalCount,
                await injuryNatures.ToListAsync()
            );
         }
		 
		 public async Task<GetInjuryNatureForViewDto> GetInjuryNatureForView(int id)
         {
            var injuryNature = await _injuryNatureRepository.GetAsync(id);

            var output = new GetInjuryNatureForViewDto { InjuryNature = ObjectMapper.Map<InjuryNatureDto>(injuryNature) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InjuryNatures_Edit)]
		 public async Task<GetInjuryNatureForEditOutput> GetInjuryNatureForEdit(EntityDto input)
         {
            var injuryNature = await _injuryNatureRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInjuryNatureForEditOutput {InjuryNature = ObjectMapper.Map<CreateOrEditInjuryNatureDto>(injuryNature)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInjuryNatureDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InjuryNatures_Create)]
		 protected virtual async Task Create(CreateOrEditInjuryNatureDto input)
         {
            var injuryNature = ObjectMapper.Map<InjuryNature>(input);

			
			if (AbpSession.TenantId != null)
			{
				injuryNature.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _injuryNatureRepository.InsertAsync(injuryNature);
         }

		 [AbpAuthorize(AppPermissions.Pages_InjuryNatures_Edit)]
		 protected virtual async Task Update(CreateOrEditInjuryNatureDto input)
         {
            var injuryNature = await _injuryNatureRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, injuryNature);
         }

		 [AbpAuthorize(AppPermissions.Pages_InjuryNatures_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _injuryNatureRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInjuryNaturesToExcel(GetAllInjuryNaturesForExcelInput input)
         {
			
			var filteredInjuryNatures = _injuryNatureRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.InjuryNatureName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryNatureFilter),  e => e.InjuryNatureName == input.InjuryNatureFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredInjuryNatures
                         select new GetInjuryNatureForViewDto() { 
							InjuryNature = new InjuryNatureDto
							{
								InjuryNatureName = o.InjuryNatureName,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var injuryNatureListDtos = await query.ToListAsync();

            return _injuryNaturesExcelExporter.ExportToFile(injuryNatureListDtos);
         }


    }
}