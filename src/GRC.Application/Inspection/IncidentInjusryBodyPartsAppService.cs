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
	[AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts)]
    public class IncidentInjusryBodyPartsAppService : GRCAppServiceBase, IIncidentInjusryBodyPartsAppService
    {
		 private readonly IRepository<IncidentInjusryBodyPart> _incidentInjusryBodyPartRepository;
		 private readonly IIncidentInjusryBodyPartsExcelExporter _incidentInjusryBodyPartsExcelExporter;
		 private readonly IRepository<IncidentInjury,int> _lookup_incidentInjuryRepository;
		 private readonly IRepository<BodyPart,int> _lookup_bodyPartRepository;
		 

		  public IncidentInjusryBodyPartsAppService(IRepository<IncidentInjusryBodyPart> incidentInjusryBodyPartRepository, IIncidentInjusryBodyPartsExcelExporter incidentInjusryBodyPartsExcelExporter , IRepository<IncidentInjury, int> lookup_incidentInjuryRepository, IRepository<BodyPart, int> lookup_bodyPartRepository) 
		  {
			_incidentInjusryBodyPartRepository = incidentInjusryBodyPartRepository;
			_incidentInjusryBodyPartsExcelExporter = incidentInjusryBodyPartsExcelExporter;
			_lookup_incidentInjuryRepository = lookup_incidentInjuryRepository;
		_lookup_bodyPartRepository = lookup_bodyPartRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentInjusryBodyPartForViewDto>> GetAll(GetAllIncidentInjusryBodyPartsInput input)
         {
			
			var filteredIncidentInjusryBodyParts = _incidentInjusryBodyPartRepository.GetAll()
						.Include( e => e.IncidentInjuryFk)
						.Include( e => e.BodyPartFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentInjuryDescriptionFilter), e => e.IncidentInjuryFk != null && e.IncidentInjuryFk.Description == input.IncidentInjuryDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BodyPartBodyNameFilter), e => e.BodyPartFk != null && e.BodyPartFk.BodyName == input.BodyPartBodyNameFilter);

			var pagedAndFilteredIncidentInjusryBodyParts = filteredIncidentInjusryBodyParts
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidentInjusryBodyParts = from o in pagedAndFilteredIncidentInjusryBodyParts
                         join o1 in _lookup_incidentInjuryRepository.GetAll() on o.IncidentInjuryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_bodyPartRepository.GetAll() on o.BodyPartId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentInjusryBodyPartForViewDto() {
							IncidentInjusryBodyPart = new IncidentInjusryBodyPartDto
							{
                                Id = o.Id
							},
                         	IncidentInjuryDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	BodyPartBodyName = s2 == null || s2.BodyName == null ? "" : s2.BodyName.ToString()
						};

            var totalCount = await filteredIncidentInjusryBodyParts.CountAsync();

            return new PagedResultDto<GetIncidentInjusryBodyPartForViewDto>(
                totalCount,
                await incidentInjusryBodyParts.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentInjusryBodyPartForViewDto> GetIncidentInjusryBodyPartForView(int id)
         {
            var incidentInjusryBodyPart = await _incidentInjusryBodyPartRepository.GetAsync(id);

            var output = new GetIncidentInjusryBodyPartForViewDto { IncidentInjusryBodyPart = ObjectMapper.Map<IncidentInjusryBodyPartDto>(incidentInjusryBodyPart) };

		    if (output.IncidentInjusryBodyPart.IncidentInjuryId != null)
            {
                var _lookupIncidentInjury = await _lookup_incidentInjuryRepository.FirstOrDefaultAsync((int)output.IncidentInjusryBodyPart.IncidentInjuryId);
                output.IncidentInjuryDescription = _lookupIncidentInjury?.Description?.ToString();
            }

		    if (output.IncidentInjusryBodyPart.BodyPartId != null)
            {
                var _lookupBodyPart = await _lookup_bodyPartRepository.FirstOrDefaultAsync((int)output.IncidentInjusryBodyPart.BodyPartId);
                output.BodyPartBodyName = _lookupBodyPart?.BodyName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts_Edit)]
		 public async Task<GetIncidentInjusryBodyPartForEditOutput> GetIncidentInjusryBodyPartForEdit(EntityDto input)
         {
            var incidentInjusryBodyPart = await _incidentInjusryBodyPartRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentInjusryBodyPartForEditOutput {IncidentInjusryBodyPart = ObjectMapper.Map<CreateOrEditIncidentInjusryBodyPartDto>(incidentInjusryBodyPart)};

		    if (output.IncidentInjusryBodyPart.IncidentInjuryId != null)
            {
                var _lookupIncidentInjury = await _lookup_incidentInjuryRepository.FirstOrDefaultAsync((int)output.IncidentInjusryBodyPart.IncidentInjuryId);
                output.IncidentInjuryDescription = _lookupIncidentInjury?.Description?.ToString();
            }

		    if (output.IncidentInjusryBodyPart.BodyPartId != null)
            {
                var _lookupBodyPart = await _lookup_bodyPartRepository.FirstOrDefaultAsync((int)output.IncidentInjusryBodyPart.BodyPartId);
                output.BodyPartBodyName = _lookupBodyPart?.BodyName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentInjusryBodyPartDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentInjusryBodyPartDto input)
         {
            var incidentInjusryBodyPart = ObjectMapper.Map<IncidentInjusryBodyPart>(input);

			
			if (AbpSession.TenantId != null)
			{
				incidentInjusryBodyPart.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentInjusryBodyPartRepository.InsertAsync(incidentInjusryBodyPart);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentInjusryBodyPartDto input)
         {
            var incidentInjusryBodyPart = await _incidentInjusryBodyPartRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incidentInjusryBodyPart);
         }

		 [AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentInjusryBodyPartRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentInjusryBodyPartsToExcel(GetAllIncidentInjusryBodyPartsForExcelInput input)
         {
			
			var filteredIncidentInjusryBodyParts = _incidentInjusryBodyPartRepository.GetAll()
						.Include( e => e.IncidentInjuryFk)
						.Include( e => e.BodyPartFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentInjuryDescriptionFilter), e => e.IncidentInjuryFk != null && e.IncidentInjuryFk.Description == input.IncidentInjuryDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BodyPartBodyNameFilter), e => e.BodyPartFk != null && e.BodyPartFk.BodyName == input.BodyPartBodyNameFilter);

			var query = (from o in filteredIncidentInjusryBodyParts
                         join o1 in _lookup_incidentInjuryRepository.GetAll() on o.IncidentInjuryId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_bodyPartRepository.GetAll() on o.BodyPartId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentInjusryBodyPartForViewDto() { 
							IncidentInjusryBodyPart = new IncidentInjusryBodyPartDto
							{
                                Id = o.Id
							},
                         	IncidentInjuryDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString(),
                         	BodyPartBodyName = s2 == null || s2.BodyName == null ? "" : s2.BodyName.ToString()
						 });


            var incidentInjusryBodyPartListDtos = await query.ToListAsync();

            return _incidentInjusryBodyPartsExcelExporter.ExportToFile(incidentInjusryBodyPartListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts)]
			public async Task<List<IncidentInjusryBodyPartIncidentInjuryLookupTableDto>> GetAllIncidentInjuryForTableDropdown()
			{
				return await _lookup_incidentInjuryRepository.GetAll()
					.Select(incidentInjury => new IncidentInjusryBodyPartIncidentInjuryLookupTableDto
					{
						Id = incidentInjury.Id,
						DisplayName = incidentInjury == null || incidentInjury.Description == null ? "" : incidentInjury.Description.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_IncidentInjusryBodyParts)]
			public async Task<List<IncidentInjusryBodyPartBodyPartLookupTableDto>> GetAllBodyPartForTableDropdown()
			{
				return await _lookup_bodyPartRepository.GetAll()
					.Select(bodyPart => new IncidentInjusryBodyPartBodyPartLookupTableDto
					{
						Id = bodyPart.Id,
						DisplayName = bodyPart == null || bodyPart.BodyName == null ? "" : bodyPart.BodyName.ToString()
					}).ToListAsync();
			}
							
    }
}