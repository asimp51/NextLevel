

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
	[AbpAuthorize(AppPermissions.Pages_InjuryClassifications)]
    public class InjuryClassificationsAppService : GRCAppServiceBase, IInjuryClassificationsAppService
    {
		 private readonly IRepository<InjuryClassification> _injuryClassificationRepository;
		 private readonly IInjuryClassificationsExcelExporter _injuryClassificationsExcelExporter;
		 

		  public InjuryClassificationsAppService(IRepository<InjuryClassification> injuryClassificationRepository, IInjuryClassificationsExcelExporter injuryClassificationsExcelExporter ) 
		  {
			_injuryClassificationRepository = injuryClassificationRepository;
			_injuryClassificationsExcelExporter = injuryClassificationsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetInjuryClassificationForViewDto>> GetAll(GetAllInjuryClassificationsInput input)
         {
			
			var filteredInjuryClassifications = _injuryClassificationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredInjuryClassifications = filteredInjuryClassifications
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var injuryClassifications = from o in pagedAndFilteredInjuryClassifications
                         select new GetInjuryClassificationForViewDto() {
							InjuryClassification = new InjuryClassificationDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInjuryClassifications.CountAsync();

            return new PagedResultDto<GetInjuryClassificationForViewDto>(
                totalCount,
                await injuryClassifications.ToListAsync()
            );
         }
		 
		 public async Task<GetInjuryClassificationForViewDto> GetInjuryClassificationForView(int id)
         {
            var injuryClassification = await _injuryClassificationRepository.GetAsync(id);

            var output = new GetInjuryClassificationForViewDto { InjuryClassification = ObjectMapper.Map<InjuryClassificationDto>(injuryClassification) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InjuryClassifications_Edit)]
		 public async Task<GetInjuryClassificationForEditOutput> GetInjuryClassificationForEdit(EntityDto input)
         {
            var injuryClassification = await _injuryClassificationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInjuryClassificationForEditOutput {InjuryClassification = ObjectMapper.Map<CreateOrEditInjuryClassificationDto>(injuryClassification)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditInjuryClassificationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_InjuryClassifications_Create)]
		 protected virtual async Task Create(CreateOrEditInjuryClassificationDto input)
         {
            var injuryClassification = ObjectMapper.Map<InjuryClassification>(input);

			
			if (AbpSession.TenantId != null)
			{
				injuryClassification.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _injuryClassificationRepository.InsertAsync(injuryClassification);
         }

		 [AbpAuthorize(AppPermissions.Pages_InjuryClassifications_Edit)]
		 protected virtual async Task Update(CreateOrEditInjuryClassificationDto input)
         {
            var injuryClassification = await _injuryClassificationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, injuryClassification);
         }

		 [AbpAuthorize(AppPermissions.Pages_InjuryClassifications_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _injuryClassificationRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetInjuryClassificationsToExcel(GetAllInjuryClassificationsForExcelInput input)
         {
			
			var filteredInjuryClassifications = _injuryClassificationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredInjuryClassifications
                         select new GetInjuryClassificationForViewDto() { 
							InjuryClassification = new InjuryClassificationDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var injuryClassificationListDtos = await query.ToListAsync();

            return _injuryClassificationsExcelExporter.ExportToFile(injuryClassificationListDtos);
         }


    }
}