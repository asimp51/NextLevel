using GRC.Inspection;
					using System.Collections.Generic;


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
	[AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices)]
    public class IncidentUnsafePracticesAppService : GRCAppServiceBase, IIncidentUnsafePracticesAppService
    {
		 private readonly IRepository<IncidentUnsafePractice> _incidentUnsafePracticeRepository;
		 private readonly IIncidentUnsafePracticesExcelExporter _incidentUnsafePracticesExcelExporter;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 private readonly IRepository<IncidentUnsafePeople,int> _lookup_incidentUnsafePeopleRepository;
		 

		  public IncidentUnsafePracticesAppService(IRepository<IncidentUnsafePractice> incidentUnsafePracticeRepository, IIncidentUnsafePracticesExcelExporter incidentUnsafePracticesExcelExporter , IRepository<Incident, int> lookup_incidentRepository, IRepository<IncidentUnsafePeople, int> lookup_incidentUnsafePeopleRepository) 
		  {
			_incidentUnsafePracticeRepository = incidentUnsafePracticeRepository;
			_incidentUnsafePracticesExcelExporter = incidentUnsafePracticesExcelExporter;
			_lookup_incidentRepository = lookup_incidentRepository;
		_lookup_incidentUnsafePeopleRepository = lookup_incidentUnsafePeopleRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentUnsafePracticeForViewDto>> GetAll(GetAllIncidentUnsafePracticesInput input)
         {
			
			var filteredIncidentUnsafePractices = _incidentUnsafePracticeRepository.GetAll()
						.Include( e => e.IncidentFk)
						.Include( e => e.IncidentUnsafePeopleFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafePeopleNameFilter), e => e.IncidentUnsafePeopleFk != null && e.IncidentUnsafePeopleFk.Name == input.IncidentUnsafePeopleNameFilter);

			var pagedAndFilteredIncidentUnsafePractices = filteredIncidentUnsafePractices
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentUnsafePractices = from o in pagedAndFilteredIncidentUnsafePractices
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentUnsafePeopleRepository.GetAll() on o.IncidentUnsafePeopleId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentUnsafePracticeForViewDto() {
							IncidentUnsafePractice = new IncidentUnsafePracticeDto
							{
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString(),
                         	IncidentUnsafePeopleName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredIncidentUnsafePractices.CountAsync();

            return new PagedResultDto<GetIncidentUnsafePracticeForViewDto>(
                totalCount,
                await incidentUnsafePractices.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentUnsafePracticeForViewDto> GetIncidentUnsafePracticeForView(int id)
         {
            var incidentUnsafePractice = await _incidentUnsafePracticeRepository.GetAsync(id);

            var output = new GetIncidentUnsafePracticeForViewDto { IncidentUnsafePractice = ObjectMapper.Map<IncidentUnsafePracticeDto>(incidentUnsafePractice) };

		    if (output.IncidentUnsafePractice.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentUnsafePractice.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }

		    if (output.IncidentUnsafePractice.IncidentUnsafePeopleId != null)
            {
                var _lookupIncidentUnsafePeople = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)output.IncidentUnsafePractice.IncidentUnsafePeopleId);
                output.IncidentUnsafePeopleName = _lookupIncidentUnsafePeople?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices_Edit)]
		 public async Task<GetIncidentUnsafePracticeForEditOutput> GetIncidentUnsafePracticeForEdit(EntityDto input)
         {
            var incidentUnsafePractice = await _incidentUnsafePracticeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentUnsafePracticeForEditOutput {IncidentUnsafePractice = ObjectMapper.Map<CreateOrEditIncidentUnsafePracticeDto>(incidentUnsafePractice)};

		    if (output.IncidentUnsafePractice.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentUnsafePractice.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }

		    if (output.IncidentUnsafePractice.IncidentUnsafePeopleId != null)
            {
                var _lookupIncidentUnsafePeople = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)output.IncidentUnsafePractice.IncidentUnsafePeopleId);
                output.IncidentUnsafePeopleName = _lookupIncidentUnsafePeople?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentUnsafePracticeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentUnsafePracticeDto input)
         {
            var incidentUnsafePractice = ObjectMapper.Map<IncidentUnsafePractice>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentUnsafePractice.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentUnsafePracticeRepository.InsertAsync(incidentUnsafePractice);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentUnsafePracticeDto input)
         {
            var incidentUnsafePractice = await _incidentUnsafePracticeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentUnsafePractice);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentUnsafePracticeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentUnsafePracticesToExcel(GetAllIncidentUnsafePracticesForExcelInput input)
         {
			
			var filteredIncidentUnsafePractices = _incidentUnsafePracticeRepository.GetAll()
						.Include( e => e.IncidentFk)
						.Include( e => e.IncidentUnsafePeopleFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafePeopleNameFilter), e => e.IncidentUnsafePeopleFk != null && e.IncidentUnsafePeopleFk.Name == input.IncidentUnsafePeopleNameFilter);

			var query = (from o in filteredIncidentUnsafePractices
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentUnsafePeopleRepository.GetAll() on o.IncidentUnsafePeopleId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentUnsafePracticeForViewDto() { 
							IncidentUnsafePractice = new IncidentUnsafePracticeDto
							{
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString(),
                         	IncidentUnsafePeopleName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var incidentUnsafePracticeListDtos = await query.ToListAsync();

            return _incidentUnsafePracticesExcelExporter.ExportToFile(incidentUnsafePracticeListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices)]
			public async Task<List<IncidentUnsafePracticeIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentUnsafePracticeIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentUnsafePractices)]
			public async Task<List<IncidentUnsafePracticeIncidentUnsafePeopleLookupTableDto>> GetAllIncidentUnsafePeopleForTableDropdown()
			{
				return await _lookup_incidentUnsafePeopleRepository.GetAll()
					.Select(incidentUnsafePeople => new IncidentUnsafePracticeIncidentUnsafePeopleLookupTableDto
					{
						Id = incidentUnsafePeople.Id,
						DisplayName = incidentUnsafePeople == null || incidentUnsafePeople.Name == null ? "" : incidentUnsafePeople.Name.ToString()
					}).ToListAsync();
			}
							
    }
}