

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
	[AbpAuthorize(AppPermissions.Pages_IncidentTreatments)]
    public class IncidentTreatmentsAppService : GRCAppServiceBase, IIncidentTreatmentsAppService
    {
		 private readonly IRepository<IncidentTreatment> _incidentTreatmentRepository;
		 private readonly IIncidentTreatmentsExcelExporter _incidentTreatmentsExcelExporter;
		 

		  public IncidentTreatmentsAppService(IRepository<IncidentTreatment> incidentTreatmentRepository, IIncidentTreatmentsExcelExporter incidentTreatmentsExcelExporter ) 
		  {
			_incidentTreatmentRepository = incidentTreatmentRepository;
			_incidentTreatmentsExcelExporter = incidentTreatmentsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentTreatmentForViewDto>> GetAll(GetAllIncidentTreatmentsInput input)
         {
			
			var filteredIncidentTreatments = _incidentTreatmentRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.FontIcon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FontIconFilter),  e => e.FontIcon == input.FontIconFilter);

			var pagedAndFilteredIncidentTreatments = filteredIncidentTreatments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentTreatments = from o in pagedAndFilteredIncidentTreatments
                         select new GetIncidentTreatmentForViewDto() {
							IncidentTreatment = new IncidentTreatmentDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                FontIcon = o.FontIcon,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentTreatments.CountAsync();

            return new PagedResultDto<GetIncidentTreatmentForViewDto>(
                totalCount,
                await incidentTreatments.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentTreatmentForViewDto> GetIncidentTreatmentForView(int id)
         {
            var incidentTreatment = await _incidentTreatmentRepository.GetAsync(id);

            var output = new GetIncidentTreatmentForViewDto { IncidentTreatment = ObjectMapper.Map<IncidentTreatmentDto>(incidentTreatment) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentTreatments_Edit)]
		 public async Task<GetIncidentTreatmentForEditOutput> GetIncidentTreatmentForEdit(EntityDto input)
         {
            var incidentTreatment = await _incidentTreatmentRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentTreatmentForEditOutput {IncidentTreatment = ObjectMapper.Map<CreateOrEditIncidentTreatmentDto>(incidentTreatment)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentTreatmentDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentTreatments_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentTreatmentDto input)
         {
            var incidentTreatment = ObjectMapper.Map<IncidentTreatment>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentTreatment.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentTreatmentRepository.InsertAsync(incidentTreatment);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentTreatments_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentTreatmentDto input)
         {
            var incidentTreatment = await _incidentTreatmentRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentTreatment);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentTreatments_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentTreatmentRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentTreatmentsToExcel(GetAllIncidentTreatmentsForExcelInput input)
         {
			
			var filteredIncidentTreatments = _incidentTreatmentRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.FontIcon.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FontIconFilter),  e => e.FontIcon == input.FontIconFilter);

			var query = (from o in filteredIncidentTreatments
                         select new GetIncidentTreatmentForViewDto() { 
							IncidentTreatment = new IncidentTreatmentDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                FontIcon = o.FontIcon,
                                Id = o.Id
							}
						 });


            var incidentTreatmentListDtos = await query.ToListAsync();

            return _incidentTreatmentsExcelExporter.ExportToFile(incidentTreatmentListDtos);
         }


    }
}