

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
	[AbpAuthorize(AppPermissions.Pages_IncidentPreventions)]
    public class IncidentPreventionsAppService : GRCAppServiceBase, IIncidentPreventionsAppService
    {
		 private readonly IRepository<IncidentPrevention> _incidentPreventionRepository;
		 private readonly IIncidentPreventionsExcelExporter _incidentPreventionsExcelExporter;
		 

		  public IncidentPreventionsAppService(IRepository<IncidentPrevention> incidentPreventionRepository, IIncidentPreventionsExcelExporter incidentPreventionsExcelExporter ) 
		  {
			_incidentPreventionRepository = incidentPreventionRepository;
			_incidentPreventionsExcelExporter = incidentPreventionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentPreventionForViewDto>> GetAll(GetAllIncidentPreventionsInput input)
         {
			
			var filteredIncidentPreventions = _incidentPreventionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

			var pagedAndFilteredIncidentPreventions = filteredIncidentPreventions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentPreventions = from o in pagedAndFilteredIncidentPreventions
                         select new GetIncidentPreventionForViewDto() {
							IncidentPrevention = new IncidentPreventionDto
							{
                                Name = o.Name,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentPreventions.CountAsync();

            return new PagedResultDto<GetIncidentPreventionForViewDto>(
                totalCount,
                await incidentPreventions.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentPreventionForViewDto> GetIncidentPreventionForView(int id)
         {
            var incidentPrevention = await _incidentPreventionRepository.GetAsync(id);

            var output = new GetIncidentPreventionForViewDto { IncidentPrevention = ObjectMapper.Map<IncidentPreventionDto>(incidentPrevention) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentPreventions_Edit)]
		 public async Task<GetIncidentPreventionForEditOutput> GetIncidentPreventionForEdit(EntityDto input)
         {
            var incidentPrevention = await _incidentPreventionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentPreventionForEditOutput {IncidentPrevention = ObjectMapper.Map<CreateOrEditIncidentPreventionDto>(incidentPrevention)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentPreventionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentPreventions_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentPreventionDto input)
         {
            var incidentPrevention = ObjectMapper.Map<IncidentPrevention>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentPrevention.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentPreventionRepository.InsertAsync(incidentPrevention);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentPreventions_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentPreventionDto input)
         {
            var incidentPrevention = await _incidentPreventionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentPrevention);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentPreventions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentPreventionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentPreventionsToExcel(GetAllIncidentPreventionsForExcelInput input)
         {
			
			var filteredIncidentPreventions = _incidentPreventionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

			var query = (from o in filteredIncidentPreventions
                         select new GetIncidentPreventionForViewDto() { 
							IncidentPrevention = new IncidentPreventionDto
							{
                                Name = o.Name,
                                Id = o.Id
							}
						 });


            var incidentPreventionListDtos = await query.ToListAsync();

            return _incidentPreventionsExcelExporter.ExportToFile(incidentPreventionListDtos);
         }


    }
}