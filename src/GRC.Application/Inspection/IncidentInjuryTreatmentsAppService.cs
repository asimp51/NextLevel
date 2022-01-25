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
	[AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments)]
    public class IncidentInjuryTreatmentsAppService : GRCAppServiceBase, IIncidentInjuryTreatmentsAppService
    {
		 private readonly IRepository<IncidentInjuryTreatment> _incidentInjuryTreatmentRepository;
		 private readonly IIncidentInjuryTreatmentsExcelExporter _incidentInjuryTreatmentsExcelExporter;
		 private readonly IRepository<IncidentInjury,int> _lookup_incidentInjuryRepository;
		 private readonly IRepository<IncidentTreatment,int> _lookup_incidentTreatmentRepository;
		 

		  public IncidentInjuryTreatmentsAppService(IRepository<IncidentInjuryTreatment> incidentInjuryTreatmentRepository, IIncidentInjuryTreatmentsExcelExporter incidentInjuryTreatmentsExcelExporter , IRepository<IncidentInjury, int> lookup_incidentInjuryRepository, IRepository<IncidentTreatment, int> lookup_incidentTreatmentRepository) 
		  {
			_incidentInjuryTreatmentRepository = incidentInjuryTreatmentRepository;
			_incidentInjuryTreatmentsExcelExporter = incidentInjuryTreatmentsExcelExporter;
			_lookup_incidentInjuryRepository = lookup_incidentInjuryRepository;
		_lookup_incidentTreatmentRepository = lookup_incidentTreatmentRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentInjuryTreatmentForViewDto>> GetAll(GetAllIncidentInjuryTreatmentsInput input)
         {
			
			var filteredIncidentInjuryTreatments = _incidentInjuryTreatmentRepository.GetAll()
						.Include( e => e.IncidentInjuryFk)
						.Include( e => e.IncidentTreatmentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentInjuryEmployeeNameFilter), e => e.IncidentInjuryFk != null && e.IncidentInjuryFk.EmployeeName == input.IncidentInjuryEmployeeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter);

			var pagedAndFilteredIncidentInjuryTreatments = filteredIncidentInjuryTreatments
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentInjuryTreatments = from o in pagedAndFilteredIncidentInjuryTreatments
                         join o1 in _lookup_incidentInjuryRepository.GetAll() on o.IncidentInjuryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentInjuryTreatmentForViewDto() {
							IncidentInjuryTreatment = new IncidentInjuryTreatmentDto
							{
                                Id = o.Id
							},
                         	IncidentInjuryEmployeeName = s1 == null || s1.EmployeeName == null ? "" : s1.EmployeeName.ToString(),
                         	IncidentTreatmentName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						};

            var totalCount = await filteredIncidentInjuryTreatments.CountAsync();

            return new PagedResultDto<GetIncidentInjuryTreatmentForViewDto>(
                totalCount,
                await incidentInjuryTreatments.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentInjuryTreatmentForViewDto> GetIncidentInjuryTreatmentForView(int id)
         {
            var incidentInjuryTreatment = await _incidentInjuryTreatmentRepository.GetAsync(id);

            var output = new GetIncidentInjuryTreatmentForViewDto { IncidentInjuryTreatment = ObjectMapper.Map<IncidentInjuryTreatmentDto>(incidentInjuryTreatment) };

		    if (output.IncidentInjuryTreatment.IncidentInjuryId != null)
            {
                var _lookupIncidentInjury = await _lookup_incidentInjuryRepository.FirstOrDefaultAsync((int)output.IncidentInjuryTreatment.IncidentInjuryId);
                output.IncidentInjuryEmployeeName = _lookupIncidentInjury?.EmployeeName?.ToString();
            }

		    if (output.IncidentInjuryTreatment.IncidentTreatmentId != null)
            {
                var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.IncidentInjuryTreatment.IncidentTreatmentId);
                output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments_Edit)]
		 public async Task<GetIncidentInjuryTreatmentForEditOutput> GetIncidentInjuryTreatmentForEdit(EntityDto input)
         {
            var incidentInjuryTreatment = await _incidentInjuryTreatmentRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentInjuryTreatmentForEditOutput {IncidentInjuryTreatment = ObjectMapper.Map<CreateOrEditIncidentInjuryTreatmentDto>(incidentInjuryTreatment)};

		    if (output.IncidentInjuryTreatment.IncidentInjuryId != null)
            {
                var _lookupIncidentInjury = await _lookup_incidentInjuryRepository.FirstOrDefaultAsync((int)output.IncidentInjuryTreatment.IncidentInjuryId);
                output.IncidentInjuryEmployeeName = _lookupIncidentInjury?.EmployeeName?.ToString();
            }

		    if (output.IncidentInjuryTreatment.IncidentTreatmentId != null)
            {
                var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.IncidentInjuryTreatment.IncidentTreatmentId);
                output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentInjuryTreatmentDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentInjuryTreatmentDto input)
         {
            var incidentInjuryTreatment = ObjectMapper.Map<IncidentInjuryTreatment>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentInjuryTreatment.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentInjuryTreatmentRepository.InsertAsync(incidentInjuryTreatment);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentInjuryTreatmentDto input)
         {
            var incidentInjuryTreatment = await _incidentInjuryTreatmentRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentInjuryTreatment);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentInjuryTreatmentRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentInjuryTreatmentsToExcel(GetAllIncidentInjuryTreatmentsForExcelInput input)
         {
			
			var filteredIncidentInjuryTreatments = _incidentInjuryTreatmentRepository.GetAll()
						.Include( e => e.IncidentInjuryFk)
						.Include( e => e.IncidentTreatmentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentInjuryEmployeeNameFilter), e => e.IncidentInjuryFk != null && e.IncidentInjuryFk.EmployeeName == input.IncidentInjuryEmployeeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter);

			var query = (from o in filteredIncidentInjuryTreatments
                         join o1 in _lookup_incidentInjuryRepository.GetAll() on o.IncidentInjuryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentInjuryTreatmentForViewDto() { 
							IncidentInjuryTreatment = new IncidentInjuryTreatmentDto
							{
                                Id = o.Id
							},
                         	IncidentInjuryEmployeeName = s1 == null || s1.EmployeeName == null ? "" : s1.EmployeeName.ToString(),
                         	IncidentTreatmentName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
						 });


            var incidentInjuryTreatmentListDtos = await query.ToListAsync();

            return _incidentInjuryTreatmentsExcelExporter.ExportToFile(incidentInjuryTreatmentListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments)]
			public async Task<List<IncidentInjuryTreatmentIncidentInjuryLookupTableDto>> GetAllIncidentInjuryForTableDropdown()
			{
				return await _lookup_incidentInjuryRepository.GetAll()
					.Select(incidentInjury => new IncidentInjuryTreatmentIncidentInjuryLookupTableDto
					{
						Id = incidentInjury.Id,
						DisplayName = incidentInjury == null || incidentInjury.EmployeeName == null ? "" : incidentInjury.EmployeeName.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjuryTreatments)]
			public async Task<List<IncidentInjuryTreatmentIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown()
			{
				return await _lookup_incidentTreatmentRepository.GetAll()
					.Select(incidentTreatment => new IncidentInjuryTreatmentIncidentTreatmentLookupTableDto
					{
						Id = incidentTreatment.Id,
						DisplayName = incidentTreatment == null || incidentTreatment.Name == null ? "" : incidentTreatment.Name.ToString()
					}).ToListAsync();
			}
							
    }
}