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
	[AbpAuthorize(AppPermissions.Pages_IncidentVehicles)]
    public class IncidentVehiclesAppService : GRCAppServiceBase, IIncidentVehiclesAppService
    {
		 private readonly IRepository<IncidentVehicle> _incidentVehicleRepository;
		 private readonly IIncidentVehiclesExcelExporter _incidentVehiclesExcelExporter;
		 private readonly IRepository<Incident,int> _lookup_incidentRepository;
		 

		  public IncidentVehiclesAppService(IRepository<IncidentVehicle> incidentVehicleRepository, IIncidentVehiclesExcelExporter incidentVehiclesExcelExporter , IRepository<Incident, int> lookup_incidentRepository) 
		  {
			_incidentVehicleRepository = incidentVehicleRepository;
			_incidentVehiclesExcelExporter = incidentVehiclesExcelExporter;
			_lookup_incidentRepository = lookup_incidentRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentVehicleForViewDto>> GetAll(GetAllIncidentVehiclesInput input)
         {
			
			var filteredIncidentVehicles = _incidentVehicleRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.VehicleMake.Contains(input.Filter) || e.VehicleModel.Contains(input.Filter) || e.VehicleRegistration.Contains(input.Filter) || e.VehicleColor.Contains(input.Filter) || e.VehicleVIN.Contains(input.Filter) || e.DriverName.Contains(input.Filter) || e.LicenseNo.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleMakeFilter),  e => e.VehicleMake == input.VehicleMakeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleModelFilter),  e => e.VehicleModel == input.VehicleModelFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleRegistrationFilter),  e => e.VehicleRegistration == input.VehicleRegistrationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleColorFilter),  e => e.VehicleColor == input.VehicleColorFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleVINFilter),  e => e.VehicleVIN == input.VehicleVINFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DriverNameFilter),  e => e.DriverName == input.DriverNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LicenseNoFilter),  e => e.LicenseNo == input.LicenseNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var pagedAndFilteredIncidentVehicles = filteredIncidentVehicles
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentVehicles = from o in pagedAndFilteredIncidentVehicles
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentVehicleForViewDto() {
							IncidentVehicle = new IncidentVehicleDto
							{
                                VehicleMake = o.VehicleMake,
                                VehicleModel = o.VehicleModel,
                                VehicleRegistration = o.VehicleRegistration,
                                VehicleColor = o.VehicleColor,
                                VehicleVIN = o.VehicleVIN,
                                DriverName = o.DriverName,
                                LicenseNo = o.LicenseNo,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						};

            var totalCount = await filteredIncidentVehicles.CountAsync();

            return new PagedResultDto<GetIncidentVehicleForViewDto>(
                totalCount,
                await incidentVehicles.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentVehicleForViewDto> GetIncidentVehicleForView(int id)
         {
            var incidentVehicle = await _incidentVehicleRepository.GetAsync(id);

            var output = new GetIncidentVehicleForViewDto { IncidentVehicle = ObjectMapper.Map<IncidentVehicleDto>(incidentVehicle) };

		    if (output.IncidentVehicle.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentVehicle.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicles_Edit)]
		 public async Task<GetIncidentVehicleForEditOutput> GetIncidentVehicleForEdit(EntityDto input)
         {
            var incidentVehicle = await _incidentVehicleRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentVehicleForEditOutput {IncidentVehicle = ObjectMapper.Map<CreateOrEditIncidentVehicleDto>(incidentVehicle)};

		    if (output.IncidentVehicle.IncidentId != null)
            {
                var _lookupIncident = await _lookup_incidentRepository.FirstOrDefaultAsync((int)output.IncidentVehicle.IncidentId);
                output.IncidentIncidentName = _lookupIncident?.IncidentName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentVehicleDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicles_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentVehicleDto input)
         {
            var incidentVehicle = ObjectMapper.Map<IncidentVehicle>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentVehicle.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentVehicleRepository.InsertAsync(incidentVehicle);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicles_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentVehicleDto input)
         {
            var incidentVehicle = await _incidentVehicleRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentVehicle);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicles_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentVehicleRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentVehiclesToExcel(GetAllIncidentVehiclesForExcelInput input)
         {
			
			var filteredIncidentVehicles = _incidentVehicleRepository.GetAll()
						.Include( e => e.IncidentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.VehicleMake.Contains(input.Filter) || e.VehicleModel.Contains(input.Filter) || e.VehicleRegistration.Contains(input.Filter) || e.VehicleColor.Contains(input.Filter) || e.VehicleVIN.Contains(input.Filter) || e.DriverName.Contains(input.Filter) || e.LicenseNo.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleMakeFilter),  e => e.VehicleMake == input.VehicleMakeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleModelFilter),  e => e.VehicleModel == input.VehicleModelFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleRegistrationFilter),  e => e.VehicleRegistration == input.VehicleRegistrationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleColorFilter),  e => e.VehicleColor == input.VehicleColorFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.VehicleVINFilter),  e => e.VehicleVIN == input.VehicleVINFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DriverNameFilter),  e => e.DriverName == input.DriverNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LicenseNoFilter),  e => e.LicenseNo == input.LicenseNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentIncidentNameFilter), e => e.IncidentFk != null && e.IncidentFk.IncidentName == input.IncidentIncidentNameFilter);

			var query = (from o in filteredIncidentVehicles
                         join o1 in _lookup_incidentRepository.GetAll() on o.IncidentId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentVehicleForViewDto() { 
							IncidentVehicle = new IncidentVehicleDto
							{
                                VehicleMake = o.VehicleMake,
                                VehicleModel = o.VehicleModel,
                                VehicleRegistration = o.VehicleRegistration,
                                VehicleColor = o.VehicleColor,
                                VehicleVIN = o.VehicleVIN,
                                DriverName = o.DriverName,
                                LicenseNo = o.LicenseNo,
                                Id = o.Id
							},
                         	IncidentIncidentName = s1 == null || s1.IncidentName == null ? "" : s1.IncidentName.ToString()
						 });


            var incidentVehicleListDtos = await query.ToListAsync();

            return _incidentVehiclesExcelExporter.ExportToFile(incidentVehicleListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentVehicles)]
			public async Task<List<IncidentVehicleIncidentLookupTableDto>> GetAllIncidentForTableDropdown()
			{
				return await _lookup_incidentRepository.GetAll()
					.Select(incident => new IncidentVehicleIncidentLookupTableDto
					{
						Id = incident.Id,
						DisplayName = incident == null || incident.IncidentName == null ? "" : incident.IncidentName.ToString()
					}).ToListAsync();
			}
							
    }
}