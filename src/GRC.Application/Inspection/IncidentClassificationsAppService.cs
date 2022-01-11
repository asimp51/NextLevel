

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
	[AbpAuthorize(AppPermissions.Pages_IncidentClassifications)]
    public class IncidentClassificationsAppService : GRCAppServiceBase, IIncidentClassificationsAppService
    {
		 private readonly IRepository<IncidentClassification> _incidentClassificationRepository;
		 private readonly IIncidentClassificationsExcelExporter _incidentClassificationsExcelExporter;
		 

		  public IncidentClassificationsAppService(IRepository<IncidentClassification> incidentClassificationRepository, IIncidentClassificationsExcelExporter incidentClassificationsExcelExporter ) 
		  {
			_incidentClassificationRepository = incidentClassificationRepository;
			_incidentClassificationsExcelExporter = incidentClassificationsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentClassificationForViewDto>> GetAll(GetAllIncidentClassificationsInput input)
         {
			
			var filteredIncidentClassifications = _incidentClassificationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredIncidentClassifications = filteredIncidentClassifications
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentClassifications = from o in pagedAndFilteredIncidentClassifications
                         select new GetIncidentClassificationForViewDto() {
							IncidentClassification = new IncidentClassificationDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentClassifications.CountAsync();

            return new PagedResultDto<GetIncidentClassificationForViewDto>(
                totalCount,
                await incidentClassifications.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentClassificationForViewDto> GetIncidentClassificationForView(int id)
         {
            var incidentClassification = await _incidentClassificationRepository.GetAsync(id);

            var output = new GetIncidentClassificationForViewDto { IncidentClassification = ObjectMapper.Map<IncidentClassificationDto>(incidentClassification) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentClassifications_Edit)]
		 public async Task<GetIncidentClassificationForEditOutput> GetIncidentClassificationForEdit(EntityDto input)
         {
            var incidentClassification = await _incidentClassificationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentClassificationForEditOutput {IncidentClassification = ObjectMapper.Map<CreateOrEditIncidentClassificationDto>(incidentClassification)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentClassificationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentClassifications_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentClassificationDto input)
         {
            var incidentClassification = ObjectMapper.Map<IncidentClassification>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentClassification.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentClassificationRepository.InsertAsync(incidentClassification);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentClassifications_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentClassificationDto input)
         {
            var incidentClassification = await _incidentClassificationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentClassification);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentClassifications_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentClassificationRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentClassificationsToExcel(GetAllIncidentClassificationsForExcelInput input)
         {
			
			var filteredIncidentClassifications = _incidentClassificationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredIncidentClassifications
                         select new GetIncidentClassificationForViewDto() { 
							IncidentClassification = new IncidentClassificationDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var incidentClassificationListDtos = await query.ToListAsync();

            return _incidentClassificationsExcelExporter.ExportToFile(incidentClassificationListDtos);
         }


    }
}