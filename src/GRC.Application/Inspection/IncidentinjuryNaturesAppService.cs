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
	[AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures)]
    public class IncidentinjuryNaturesAppService : GRCAppServiceBase, IIncidentinjuryNaturesAppService
    {
		 private readonly IRepository<IncidentinjuryNature> _incidentinjuryNatureRepository;
		 private readonly IIncidentinjuryNaturesExcelExporter _incidentinjuryNaturesExcelExporter;
		 private readonly IRepository<InjuryNature,int> _lookup_injuryNatureRepository;
		 private readonly IRepository<IncidentInjury,int> _lookup_incidentInjuryRepository;
		 

		  public IncidentinjuryNaturesAppService(IRepository<IncidentinjuryNature> incidentinjuryNatureRepository, IIncidentinjuryNaturesExcelExporter incidentinjuryNaturesExcelExporter , IRepository<InjuryNature, int> lookup_injuryNatureRepository, IRepository<IncidentInjury, int> lookup_incidentInjuryRepository) 
		  {
			_incidentinjuryNatureRepository = incidentinjuryNatureRepository;
			_incidentinjuryNaturesExcelExporter = incidentinjuryNaturesExcelExporter;
			_lookup_injuryNatureRepository = lookup_injuryNatureRepository;
		_lookup_incidentInjuryRepository = lookup_incidentInjuryRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentinjuryNatureForViewDto>> GetAll(GetAllIncidentinjuryNaturesInput input)
         {
			
			var filteredIncidentinjuryNatures = _incidentinjuryNatureRepository.GetAll()
						.Include( e => e.InjuryNatureFk)
						.Include( e => e.IncidentInjuryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryNatureInjuryNatureNameFilter), e => e.InjuryNatureFk != null && e.InjuryNatureFk.InjuryNatureName == input.InjuryNatureInjuryNatureNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentInjuryEmployeeNameFilter), e => e.IncidentInjuryFk != null && e.IncidentInjuryFk.EmployeeName == input.IncidentInjuryEmployeeNameFilter);

			var pagedAndFilteredIncidentinjuryNatures = filteredIncidentinjuryNatures
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentinjuryNatures = from o in pagedAndFilteredIncidentinjuryNatures
                         join o1 in _lookup_injuryNatureRepository.GetAll() on o.InjuryNatureId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentInjuryRepository.GetAll() on o.IncidentInjuryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentinjuryNatureForViewDto() {
							IncidentinjuryNature = new IncidentinjuryNatureDto
							{
                                Id = o.Id
							},
                         	InjuryNatureInjuryNatureName = s1 == null || s1.InjuryNatureName == null ? "" : s1.InjuryNatureName.ToString(),
                         	IncidentInjuryEmployeeName = s2 == null || s2.EmployeeName == null ? "" : s2.EmployeeName.ToString()
						};

            var totalCount = await filteredIncidentinjuryNatures.CountAsync();

            return new PagedResultDto<GetIncidentinjuryNatureForViewDto>(
                totalCount,
                await incidentinjuryNatures.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentinjuryNatureForViewDto> GetIncidentinjuryNatureForView(int id)
         {
            var incidentinjuryNature = await _incidentinjuryNatureRepository.GetAsync(id);

            var output = new GetIncidentinjuryNatureForViewDto { IncidentinjuryNature = ObjectMapper.Map<IncidentinjuryNatureDto>(incidentinjuryNature) };

		    if (output.IncidentinjuryNature.InjuryNatureId != null)
            {
                var _lookupInjuryNature = await _lookup_injuryNatureRepository.FirstOrDefaultAsync((int)output.IncidentinjuryNature.InjuryNatureId);
                output.InjuryNatureInjuryNatureName = _lookupInjuryNature?.InjuryNatureName?.ToString();
            }

		    if (output.IncidentinjuryNature.IncidentInjuryId != null)
            {
                var _lookupIncidentInjury = await _lookup_incidentInjuryRepository.FirstOrDefaultAsync((int)output.IncidentinjuryNature.IncidentInjuryId);
                output.IncidentInjuryEmployeeName = _lookupIncidentInjury?.EmployeeName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures_Edit)]
		 public async Task<GetIncidentinjuryNatureForEditOutput> GetIncidentinjuryNatureForEdit(EntityDto input)
         {
            var incidentinjuryNature = await _incidentinjuryNatureRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentinjuryNatureForEditOutput {IncidentinjuryNature = ObjectMapper.Map<CreateOrEditIncidentinjuryNatureDto>(incidentinjuryNature)};

		    if (output.IncidentinjuryNature.InjuryNatureId != null)
            {
                var _lookupInjuryNature = await _lookup_injuryNatureRepository.FirstOrDefaultAsync((int)output.IncidentinjuryNature.InjuryNatureId);
                output.InjuryNatureInjuryNatureName = _lookupInjuryNature?.InjuryNatureName?.ToString();
            }

		    if (output.IncidentinjuryNature.IncidentInjuryId != null)
            {
                var _lookupIncidentInjury = await _lookup_incidentInjuryRepository.FirstOrDefaultAsync((int)output.IncidentinjuryNature.IncidentInjuryId);
                output.IncidentInjuryEmployeeName = _lookupIncidentInjury?.EmployeeName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentinjuryNatureDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentinjuryNatureDto input)
         {
            var incidentinjuryNature = ObjectMapper.Map<IncidentinjuryNature>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentinjuryNature.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentinjuryNatureRepository.InsertAsync(incidentinjuryNature);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentinjuryNatureDto input)
         {
            var incidentinjuryNature = await _incidentinjuryNatureRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentinjuryNature);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentinjuryNatureRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentinjuryNaturesToExcel(GetAllIncidentinjuryNaturesForExcelInput input)
         {
			
			var filteredIncidentinjuryNatures = _incidentinjuryNatureRepository.GetAll()
						.Include( e => e.InjuryNatureFk)
						.Include( e => e.IncidentInjuryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.InjuryNatureInjuryNatureNameFilter), e => e.InjuryNatureFk != null && e.InjuryNatureFk.InjuryNatureName == input.InjuryNatureInjuryNatureNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentInjuryEmployeeNameFilter), e => e.IncidentInjuryFk != null && e.IncidentInjuryFk.EmployeeName == input.IncidentInjuryEmployeeNameFilter);

			var query = (from o in filteredIncidentinjuryNatures
                         join o1 in _lookup_injuryNatureRepository.GetAll() on o.InjuryNatureId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentInjuryRepository.GetAll() on o.IncidentInjuryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentinjuryNatureForViewDto() { 
							IncidentinjuryNature = new IncidentinjuryNatureDto
							{
                                Id = o.Id
							},
                         	InjuryNatureInjuryNatureName = s1 == null || s1.InjuryNatureName == null ? "" : s1.InjuryNatureName.ToString(),
                         	IncidentInjuryEmployeeName = s2 == null || s2.EmployeeName == null ? "" : s2.EmployeeName.ToString()
						 });


            var incidentinjuryNatureListDtos = await query.ToListAsync();

            return _incidentinjuryNaturesExcelExporter.ExportToFile(incidentinjuryNatureListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures)]
			public async Task<List<IncidentinjuryNatureInjuryNatureLookupTableDto>> GetAllInjuryNatureForTableDropdown()
			{
				return await _lookup_injuryNatureRepository.GetAll()
					.Select(injuryNature => new IncidentinjuryNatureInjuryNatureLookupTableDto
					{
						Id = injuryNature.Id,
						DisplayName = injuryNature == null || injuryNature.InjuryNatureName == null ? "" : injuryNature.InjuryNatureName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentinjuryNatures)]
			public async Task<List<IncidentinjuryNatureIncidentInjuryLookupTableDto>> GetAllIncidentInjuryForTableDropdown()
			{
				return await _lookup_incidentInjuryRepository.GetAll()
					.Select(incidentInjury => new IncidentinjuryNatureIncidentInjuryLookupTableDto
					{
						Id = incidentInjury.Id,
						DisplayName = incidentInjury == null || incidentInjury.EmployeeName == null ? "" : incidentInjury.EmployeeName.ToString()
					}).ToListAsync();
			}
							
    }
}