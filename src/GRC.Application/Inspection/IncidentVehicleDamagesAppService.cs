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
	[AbpAuthorize(AppPermissions.Pages_IncidentVehicleDamages)]
    public class IncidentVehicleDamagesAppService : GRCAppServiceBase, IIncidentVehicleDamagesAppService
    {
		 private readonly IRepository<IncidentVehicleDamage> _incidentVehicleDamageRepository;
		 private readonly IIncidentVehicleDamagesExcelExporter _incidentVehicleDamagesExcelExporter;
		 private readonly IRepository<IncidentVehicle,int> _lookup_incidentVehicleRepository;
		 

		  public IncidentVehicleDamagesAppService(IRepository<IncidentVehicleDamage> incidentVehicleDamageRepository, IIncidentVehicleDamagesExcelExporter incidentVehicleDamagesExcelExporter , IRepository<IncidentVehicle, int> lookup_incidentVehicleRepository) 
		  {
			_incidentVehicleDamageRepository = incidentVehicleDamageRepository;
			_incidentVehicleDamagesExcelExporter = incidentVehicleDamagesExcelExporter;
			_lookup_incidentVehicleRepository = lookup_incidentVehicleRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentVehicleDamageForViewDto>> GetAll(GetAllIncidentVehicleDamagesInput input)
         {
			
			var filteredIncidentVehicleDamages = _incidentVehicleDamageRepository.GetAll()
						.Include( e => e.IncidentVehicleFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(input.MinPartIdFilter != null, e => e.PartId >= input.MinPartIdFilter)
						.WhereIf(input.MaxPartIdFilter != null, e => e.PartId <= input.MaxPartIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentVehicleVehicleModelFilter), e => e.IncidentVehicleFk != null && e.IncidentVehicleFk.VehicleModel == input.IncidentVehicleVehicleModelFilter);

			var pagedAndFilteredIncidentVehicleDamages = filteredIncidentVehicleDamages
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentVehicleDamages = from o in pagedAndFilteredIncidentVehicleDamages
                         join o1 in _lookup_incidentVehicleRepository.GetAll() on o.IncidentVehicleId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentVehicleDamageForViewDto() {
							IncidentVehicleDamage = new IncidentVehicleDamageDto
							{
                                Name = o.Name,
                                PartId = o.PartId,
                                Id = o.Id
							},
                         	IncidentVehicleVehicleModel = s1 == null || s1.VehicleModel == null ? "" : s1.VehicleModel.ToString()
						};

            var totalCount = await filteredIncidentVehicleDamages.CountAsync();

            return new PagedResultDto<GetIncidentVehicleDamageForViewDto>(
                totalCount,
                await incidentVehicleDamages.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentVehicleDamageForViewDto> GetIncidentVehicleDamageForView(int id)
         {
            var incidentVehicleDamage = await _incidentVehicleDamageRepository.GetAsync(id);

            var output = new GetIncidentVehicleDamageForViewDto { IncidentVehicleDamage = ObjectMapper.Map<IncidentVehicleDamageDto>(incidentVehicleDamage) };

		    if (output.IncidentVehicleDamage.IncidentVehicleId != null)
            {
                var _lookupIncidentVehicle = await _lookup_incidentVehicleRepository.FirstOrDefaultAsync((int)output.IncidentVehicleDamage.IncidentVehicleId);
                output.IncidentVehicleVehicleModel = _lookupIncidentVehicle?.VehicleModel?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicleDamages_Edit)]
		 public async Task<GetIncidentVehicleDamageForEditOutput> GetIncidentVehicleDamageForEdit(EntityDto input)
         {
            var incidentVehicleDamage = await _incidentVehicleDamageRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentVehicleDamageForEditOutput {IncidentVehicleDamage = ObjectMapper.Map<CreateOrEditIncidentVehicleDamageDto>(incidentVehicleDamage)};

		    if (output.IncidentVehicleDamage.IncidentVehicleId != null)
            {
                var _lookupIncidentVehicle = await _lookup_incidentVehicleRepository.FirstOrDefaultAsync((int)output.IncidentVehicleDamage.IncidentVehicleId);
                output.IncidentVehicleVehicleModel = _lookupIncidentVehicle?.VehicleModel?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentVehicleDamageDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicleDamages_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentVehicleDamageDto input)
         {
            var incidentVehicleDamage = ObjectMapper.Map<IncidentVehicleDamage>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentVehicleDamage.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentVehicleDamageRepository.InsertAsync(incidentVehicleDamage);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicleDamages_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentVehicleDamageDto input)
         {
            var incidentVehicleDamage = await _incidentVehicleDamageRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentVehicleDamage);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentVehicleDamages_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentVehicleDamageRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentVehicleDamagesToExcel(GetAllIncidentVehicleDamagesForExcelInput input)
         {
			
			var filteredIncidentVehicleDamages = _incidentVehicleDamageRepository.GetAll()
						.Include( e => e.IncidentVehicleFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(input.MinPartIdFilter != null, e => e.PartId >= input.MinPartIdFilter)
						.WhereIf(input.MaxPartIdFilter != null, e => e.PartId <= input.MaxPartIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentVehicleVehicleModelFilter), e => e.IncidentVehicleFk != null && e.IncidentVehicleFk.VehicleModel == input.IncidentVehicleVehicleModelFilter);

			var query = (from o in filteredIncidentVehicleDamages
                         join o1 in _lookup_incidentVehicleRepository.GetAll() on o.IncidentVehicleId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetIncidentVehicleDamageForViewDto() { 
							IncidentVehicleDamage = new IncidentVehicleDamageDto
							{
                                Name = o.Name,
                                PartId = o.PartId,
                                Id = o.Id
							},
                         	IncidentVehicleVehicleModel = s1 == null || s1.VehicleModel == null ? "" : s1.VehicleModel.ToString()
						 });


            var incidentVehicleDamageListDtos = await query.ToListAsync();

            return _incidentVehicleDamagesExcelExporter.ExportToFile(incidentVehicleDamageListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentVehicleDamages)]
			public async Task<List<IncidentVehicleDamageIncidentVehicleLookupTableDto>> GetAllIncidentVehicleForTableDropdown()
			{
				return await _lookup_incidentVehicleRepository.GetAll()
					.Select(incidentVehicle => new IncidentVehicleDamageIncidentVehicleLookupTableDto
					{
						Id = incidentVehicle.Id,
						DisplayName = incidentVehicle == null || incidentVehicle.VehicleModel == null ? "" : incidentVehicle.VehicleModel.ToString()
					}).ToListAsync();
			}
							
    }
}