using GRC.Authorization.Users;
					using System.Collections.Generic;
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
	[AbpAuthorize(AppPermissions.Pages_Incidents)]
    public class IncidentsAppService : GRCAppServiceBase, IIncidentsAppService
    {
		 private readonly IRepository<Incident> _incidentRepository;
		 private readonly IIncidentsExcelExporter _incidentsExcelExporter;
		 private readonly IRepository<User,long> _lookup_userRepository;
		 private readonly IRepository<IncidentCategory,int> _lookup_incidentCategoryRepository;
		 

		  public IncidentsAppService(IRepository<Incident> incidentRepository, IIncidentsExcelExporter incidentsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<IncidentCategory, int> lookup_incidentCategoryRepository) 
		  {
			_incidentRepository = incidentRepository;
			_incidentsExcelExporter = incidentsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_incidentCategoryRepository = lookup_incidentCategoryRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentForViewDto>> GetAll(GetAllIncidentsInput input)
         {
			
			var filteredIncidents = _incidentRepository.GetAll()
						.Include( e => e.AssigneeFk)
						.Include( e => e.IncidentCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter))
						.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
						.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter),  e => e.IncidentName == input.IncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter),  e => e.IncidentDescription == input.IncidentDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryCategoryNameFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.CategoryName == input.IncidentCategoryCategoryNameFilter);

			var pagedAndFilteredIncidents = filteredIncidents
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidents = from o in pagedAndFilteredIncidents
                         join o1 in _lookup_userRepository.GetAll() on o.Assignee equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentForViewDto() {
							Incident = new IncidentDto
							{
                                Priority = o.Priority,
                                Status = o.Status,
                                DueDate = o.DueDate,
                                IncidentName = o.IncidentName,
                                IncidentDescription = o.IncidentDescription,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString()
						};

            var totalCount = await filteredIncidents.CountAsync();

            return new PagedResultDto<GetIncidentForViewDto>(
                totalCount,
                await incidents.ToListAsync()
            );
         }
		 
		 public async Task<GetIncidentForViewDto> GetIncidentForView(int id)
         {
            var incident = await _incidentRepository.GetAsync(id);

            var output = new GetIncidentForViewDto { Incident = ObjectMapper.Map<IncidentDto>(incident) };

		    if (output.Incident.Assignee != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.Assignee);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.IncidentCategoryId != null)
            {
                var _lookupIncidentCategory = await _lookup_incidentCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentCategoryId);
                output.IncidentCategoryCategoryName = _lookupIncidentCategory?.CategoryName?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Incidents_Edit)]
		 public async Task<GetIncidentForEditOutput> GetIncidentForEdit(EntityDto input)
         {
            var incident = await _incidentRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetIncidentForEditOutput {Incident = ObjectMapper.Map<CreateOrEditIncidentDto>(incident)};

		    if (output.Incident.Assignee != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.Assignee);
                output.UserName = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.IncidentCategoryId != null)
            {
                var _lookupIncidentCategory = await _lookup_incidentCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentCategoryId);
                output.IncidentCategoryCategoryName = _lookupIncidentCategory?.CategoryName?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditIncidentDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Incidents_Create)]
		 protected virtual async Task Create(CreateOrEditIncidentDto input)
         {
            var incident = ObjectMapper.Map<Incident>(input);

			
			if (AbpSession.TenantId != null)
			{
				incident.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _incidentRepository.InsertAsync(incident);
         }

		 [AbpAuthorize(AppPermissions.Pages_Incidents_Edit)]
		 protected virtual async Task Update(CreateOrEditIncidentDto input)
         {
            var incident = await _incidentRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incident);
         }

		 [AbpAuthorize(AppPermissions.Pages_Incidents_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _incidentRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetIncidentsToExcel(GetAllIncidentsForExcelInput input)
         {
			
			var filteredIncidents = _incidentRepository.GetAll()
						.Include( e => e.AssigneeFk)
						.Include( e => e.IncidentCategoryFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter))
						.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
						.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter),  e => e.IncidentName == input.IncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter),  e => e.IncidentDescription == input.IncidentDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryCategoryNameFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.CategoryName == input.IncidentCategoryCategoryNameFilter);

			var query = (from o in filteredIncidents
                         join o1 in _lookup_userRepository.GetAll() on o.Assignee equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetIncidentForViewDto() { 
							Incident = new IncidentDto
							{
                                Priority = o.Priority,
                                Status = o.Status,
                                DueDate = o.DueDate,
                                IncidentName = o.IncidentName,
                                IncidentDescription = o.IncidentDescription,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString()
						 });


            var incidentListDtos = await query.ToListAsync();

            return _incidentsExcelExporter.ExportToFile(incidentListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await _lookup_userRepository.GetAll()
					.Select(user => new IncidentUserLookupTableDto
					{
						Id = user.Id,
						DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentCategoryLookupTableDto>> GetAllIncidentCategoryForTableDropdown()
			{
				return await _lookup_incidentCategoryRepository.GetAll()
					.Select(incidentCategory => new IncidentIncidentCategoryLookupTableDto
					{
						Id = incidentCategory.Id,
						DisplayName = incidentCategory == null || incidentCategory.CategoryName == null ? "" : incidentCategory.CategoryName.ToString()
					}).ToListAsync();
			}
							
    }
}