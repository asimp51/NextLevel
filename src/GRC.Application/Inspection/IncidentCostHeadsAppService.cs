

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
	[AbpAuthorize(AppPermissions.Pages_IncidentCostHeads)]
    public class IncidentCostHeadsAppService : GRCAppServiceBase, IIncidentCostHeadsAppService
    {
		 private readonly IRepository<IncidentCostHead> _incidentCostHeadRepository;
		 private readonly IIncidentCostHeadsExcelExporter _incidentCostHeadsExcelExporter;
		 

		  public IncidentCostHeadsAppService(IRepository<IncidentCostHead> incidentCostHeadRepository, IIncidentCostHeadsExcelExporter incidentCostHeadsExcelExporter ) 
		  {
			_incidentCostHeadRepository = incidentCostHeadRepository;
			_incidentCostHeadsExcelExporter = incidentCostHeadsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentCostHeadForViewDto>> GetAll(GetAllIncidentCostHeadsInput input)
         {
			
			var filteredIncidentCostHeads = _incidentCostHeadRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HeadName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.HeadNameFilter),  e => e.HeadName == input.HeadNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredIncidentCostHeads = filteredIncidentCostHeads
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentCostHeads = from o in pagedAndFilteredIncidentCostHeads
                         select new GetIncidentCostHeadForViewDto() {
							IncidentCostHead = new IncidentCostHeadDto
							{
                                HeadName = o.HeadName,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentCostHeads.CountAsync();

            return new PagedResultDto<GetIncidentCostHeadForViewDto>(
                totalCount,
                await incidentCostHeads.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentCostHeadForViewDto> GetIncidentCostHeadForView(int id)
         {
            var incidentCostHead = await _incidentCostHeadRepository.GetAsync(id);

            var output = new GetIncidentCostHeadForViewDto { IncidentCostHead = ObjectMapper.Map<IncidentCostHeadDto>(incidentCostHead) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentCostHeads_Edit)]
		 public async Task<GetIncidentCostHeadForEditOutput> GetIncidentCostHeadForEdit(EntityDto input)
         {
            var incidentCostHead = await _incidentCostHeadRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentCostHeadForEditOutput {IncidentCostHead = ObjectMapper.Map<CreateOrEditIncidentCostHeadDto>(incidentCostHead)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentCostHeadDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCostHeads_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentCostHeadDto input)
         {
            var incidentCostHead = ObjectMapper.Map<IncidentCostHead>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentCostHead.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentCostHeadRepository.InsertAsync(incidentCostHead);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCostHeads_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentCostHeadDto input)
         {
            var incidentCostHead = await _incidentCostHeadRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentCostHead);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentCostHeads_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentCostHeadRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentCostHeadsToExcel(GetAllIncidentCostHeadsForExcelInput input)
         {
			
			var filteredIncidentCostHeads = _incidentCostHeadRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HeadName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.HeadNameFilter),  e => e.HeadName == input.HeadNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredIncidentCostHeads
                         select new GetIncidentCostHeadForViewDto() { 
							IncidentCostHead = new IncidentCostHeadDto
							{
                                HeadName = o.HeadName,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var incidentCostHeadListDtos = await query.ToListAsync();

            return _incidentCostHeadsExcelExporter.ExportToFile(incidentCostHeadListDtos);
         }


    }
}