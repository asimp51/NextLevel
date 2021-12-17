

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inpection.Exporting;
using GRC.Inpection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inpection
{
	[AbpAuthorize(AppPermissions.Pages_IncidentAnalysises)]
    public class IncidentAnalysisesAppService : GRCAppServiceBase, IIncidentAnalysisesAppService
    {
		 private readonly IRepository<IncidentAnalysis> _incidentAnalysisRepository;
		 private readonly IIncidentAnalysisesExcelExporter _incidentAnalysisesExcelExporter;
		 

		  public IncidentAnalysisesAppService(IRepository<IncidentAnalysis> incidentAnalysisRepository, IIncidentAnalysisesExcelExporter incidentAnalysisesExcelExporter ) 
		  {
			_incidentAnalysisRepository = incidentAnalysisRepository;
			_incidentAnalysisesExcelExporter = incidentAnalysisesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentAnalysisForViewDto>> GetAll(GetAllIncidentAnalysisesInput input)
         {
			
			var filteredIncidentAnalysises = _incidentAnalysisRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.FontIcon.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FontIconFilter),  e => e.FontIcon == input.FontIconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredIncidentAnalysises = filteredIncidentAnalysises
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentAnalysises = from o in pagedAndFilteredIncidentAnalysises
                         select new GetIncidentAnalysisForViewDto() {
							IncidentAnalysis = new IncidentAnalysisDto
							{
                                Name = o.Name,
                                FontIcon = o.FontIcon,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentAnalysises.CountAsync();

            return new PagedResultDto<GetIncidentAnalysisForViewDto>(
                totalCount,
                await incidentAnalysises.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentAnalysisForViewDto> GetIncidentAnalysisForView(int id)
         {
            var incidentAnalysis = await _incidentAnalysisRepository.GetAsync(id);

            var output = new GetIncidentAnalysisForViewDto { IncidentAnalysis = ObjectMapper.Map<IncidentAnalysisDto>(incidentAnalysis) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentAnalysises_Edit)]
		 public async Task<GetIncidentAnalysisForEditOutput> GetIncidentAnalysisForEdit(EntityDto input)
         {
            var incidentAnalysis = await _incidentAnalysisRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentAnalysisForEditOutput {IncidentAnalysis = ObjectMapper.Map<CreateOrEditIncidentAnalysisDto>(incidentAnalysis)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentAnalysisDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentAnalysises_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentAnalysisDto input)
         {
            var incidentAnalysis = ObjectMapper.Map<IncidentAnalysis>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentAnalysis.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentAnalysisRepository.InsertAsync(incidentAnalysis);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentAnalysises_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentAnalysisDto input)
         {
            var incidentAnalysis = await _incidentAnalysisRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentAnalysis);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentAnalysises_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentAnalysisRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentAnalysisesToExcel(GetAllIncidentAnalysisesForExcelInput input)
         {
			
			var filteredIncidentAnalysises = _incidentAnalysisRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.FontIcon.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FontIconFilter),  e => e.FontIcon == input.FontIconFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredIncidentAnalysises
                         select new GetIncidentAnalysisForViewDto() { 
							IncidentAnalysis = new IncidentAnalysisDto
							{
                                Name = o.Name,
                                FontIcon = o.FontIcon,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var incidentAnalysisListDtos = await query.ToListAsync();

            return _incidentAnalysisesExcelExporter.ExportToFile(incidentAnalysisListDtos);
         }


    }
}