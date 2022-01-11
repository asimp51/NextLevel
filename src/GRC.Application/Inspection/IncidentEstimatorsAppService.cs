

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
	[AbpAuthorize(AppPermissions.Pages_IncidentEstimators)]
    public class IncidentEstimatorsAppService : GRCAppServiceBase, IIncidentEstimatorsAppService
    {
		 private readonly IRepository<IncidentEstimator> _incidentEstimatorRepository;
		 private readonly IIncidentEstimatorsExcelExporter _incidentEstimatorsExcelExporter;
		 

		  public IncidentEstimatorsAppService(IRepository<IncidentEstimator> incidentEstimatorRepository, IIncidentEstimatorsExcelExporter incidentEstimatorsExcelExporter ) 
		  {
			_incidentEstimatorRepository = incidentEstimatorRepository;
			_incidentEstimatorsExcelExporter = incidentEstimatorsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentEstimatorForViewDto>> GetAll(GetAllIncidentEstimatorsInput input)
         {
			
			var filteredIncidentEstimators = _incidentEstimatorRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredIncidentEstimators = filteredIncidentEstimators
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentEstimators = from o in pagedAndFilteredIncidentEstimators
                         select new GetIncidentEstimatorForViewDto() {
							IncidentEstimator = new IncidentEstimatorDto
							{
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentEstimators.CountAsync();

            return new PagedResultDto<GetIncidentEstimatorForViewDto>(
                totalCount,
                await incidentEstimators.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentEstimatorForViewDto> GetIncidentEstimatorForView(int id)
         {
            var incidentEstimator = await _incidentEstimatorRepository.GetAsync(id);

            var output = new GetIncidentEstimatorForViewDto { IncidentEstimator = ObjectMapper.Map<IncidentEstimatorDto>(incidentEstimator) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentEstimators_Edit)]
		 public async Task<GetIncidentEstimatorForEditOutput> GetIncidentEstimatorForEdit(EntityDto input)
         {
            var incidentEstimator = await _incidentEstimatorRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentEstimatorForEditOutput {IncidentEstimator = ObjectMapper.Map<CreateOrEditIncidentEstimatorDto>(incidentEstimator)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentEstimatorDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentEstimators_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentEstimatorDto input)
         {
            var incidentEstimator = ObjectMapper.Map<IncidentEstimator>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentEstimator.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentEstimatorRepository.InsertAsync(incidentEstimator);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentEstimators_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentEstimatorDto input)
         {
            var incidentEstimator = await _incidentEstimatorRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentEstimator);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentEstimators_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentEstimatorRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentEstimatorsToExcel(GetAllIncidentEstimatorsForExcelInput input)
         {
			
			var filteredIncidentEstimators = _incidentEstimatorRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredIncidentEstimators
                         select new GetIncidentEstimatorForViewDto() { 
							IncidentEstimator = new IncidentEstimatorDto
							{
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var incidentEstimatorListDtos = await query.ToListAsync();

            return _incidentEstimatorsExcelExporter.ExportToFile(incidentEstimatorListDtos);
         }


    }
}