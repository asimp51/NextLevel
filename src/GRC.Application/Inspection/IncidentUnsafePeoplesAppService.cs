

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
	[AbpAuthorize(AppPermissions.Pages_IncidentUnsafePeoples)]
    public class IncidentUnsafePeoplesAppService : GRCAppServiceBase, IIncidentUnsafePeoplesAppService
    {
		 private readonly IRepository<IncidentUnsafePeople> _incidentUnsafePeopleRepository;
		 private readonly IIncidentUnsafePeoplesExcelExporter _incidentUnsafePeoplesExcelExporter;
		 

		  public IncidentUnsafePeoplesAppService(IRepository<IncidentUnsafePeople> incidentUnsafePeopleRepository, IIncidentUnsafePeoplesExcelExporter incidentUnsafePeoplesExcelExporter ) 
		  {
			_incidentUnsafePeopleRepository = incidentUnsafePeopleRepository;
			_incidentUnsafePeoplesExcelExporter = incidentUnsafePeoplesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetIncidentUnsafePeopleForViewDto>> GetAll(GetAllIncidentUnsafePeoplesInput input)
         {
			
			var filteredIncidentUnsafePeoples = _incidentUnsafePeopleRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

			var pagedAndFilteredIncidentUnsafePeoples = filteredIncidentUnsafePeoples
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentUnsafePeoples = from o in pagedAndFilteredIncidentUnsafePeoples
                         select new GetIncidentUnsafePeopleForViewDto() {
							IncidentUnsafePeople = new IncidentUnsafePeopleDto
							{
                                Name = o.Name,
                                Id = o.Id
							}
						};

            var totalCount = await filteredIncidentUnsafePeoples.CountAsync();

            return new PagedResultDto<GetIncidentUnsafePeopleForViewDto>(
                totalCount,
                await incidentUnsafePeoples.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentUnsafePeopleForViewDto> GetIncidentUnsafePeopleForView(int id)
         {
            var incidentUnsafePeople = await _incidentUnsafePeopleRepository.GetAsync(id);

            var output = new GetIncidentUnsafePeopleForViewDto { IncidentUnsafePeople = ObjectMapper.Map<IncidentUnsafePeopleDto>(incidentUnsafePeople) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePeoples_Edit)]
		 public async Task<GetIncidentUnsafePeopleForEditOutput> GetIncidentUnsafePeopleForEdit(EntityDto input)
         {
            var incidentUnsafePeople = await _incidentUnsafePeopleRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentUnsafePeopleForEditOutput {IncidentUnsafePeople = ObjectMapper.Map<CreateOrEditIncidentUnsafePeopleDto>(incidentUnsafePeople)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentUnsafePeopleDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePeoples_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentUnsafePeopleDto input)
         {
            var incidentUnsafePeople = ObjectMapper.Map<IncidentUnsafePeople>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentUnsafePeople.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentUnsafePeopleRepository.InsertAsync(incidentUnsafePeople);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePeoples_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentUnsafePeopleDto input)
         {
            var incidentUnsafePeople = await _incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentUnsafePeople);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePeoples_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentUnsafePeopleRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentUnsafePeoplesToExcel(GetAllIncidentUnsafePeoplesForExcelInput input)
         {
			
			var filteredIncidentUnsafePeoples = _incidentUnsafePeopleRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter);

			var query = (from o in filteredIncidentUnsafePeoples
                         select new GetIncidentUnsafePeopleForViewDto() { 
							IncidentUnsafePeople = new IncidentUnsafePeopleDto
							{
                                Name = o.Name,
                                Id = o.Id
							}
						 });


            var incidentUnsafePeopleListDtos = await query.ToListAsync();

            return _incidentUnsafePeoplesExcelExporter.ExportToFile(incidentUnsafePeopleListDtos);
         }


    }
}