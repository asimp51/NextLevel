using GRC.Authorization.Users;
					using System.Collections.Generic;
using GRC.Inspection;
					using System.Collections.Generic;
using GRC.Inpection;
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
		 private readonly IRepository<IncidentSubCategory,int> _lookup_incidentSubCategoryRepository;
		 private readonly IRepository<IncidentAnalysis,int> _lookup_incidentAnalysisRepository;
		 private readonly IRepository<IncidentTreatment,int> _lookup_incidentTreatmentRepository;
		 

		  public IncidentsAppService(IRepository<Incident> incidentRepository, IIncidentsExcelExporter incidentsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<IncidentCategory, int> lookup_incidentCategoryRepository, IRepository<IncidentSubCategory, int> lookup_incidentSubCategoryRepository, IRepository<IncidentAnalysis, int> lookup_incidentAnalysisRepository, IRepository<IncidentTreatment, int> lookup_incidentTreatmentRepository) 
		  {
			_incidentRepository = incidentRepository;
			_incidentsExcelExporter = incidentsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_incidentCategoryRepository = lookup_incidentCategoryRepository;
		_lookup_incidentSubCategoryRepository = lookup_incidentSubCategoryRepository;
		_lookup_incidentAnalysisRepository = lookup_incidentAnalysisRepository;
		_lookup_incidentTreatmentRepository = lookup_incidentTreatmentRepository;
		
		  }

		 public async Task<PagedResultDto<GetIncidentForViewDto>> GetAll(GetAllIncidentsInput input)
         {
			
			var filteredIncidents = _incidentRepository.GetAll()
						.Include( e => e.AssigneeFk)
						.Include( e => e.IncidentCategoryFk)
						.Include( e => e.IncidentSubCategoryFk)
						.Include( e => e.ReportedByFk)
						.Include( e => e.EmployeeFk)
						.Include( e => e.IncidentAnalysisFk)
						.Include( e => e.IncidentTreatmentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter))
						.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
						.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter),  e => e.IncidentName == input.IncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter),  e => e.IncidentDescription == input.IncidentDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameReportedbyFilter),  e => e.NameReportedby == input.NameReportedbyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter),  e => e.Location == input.LocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter),  e => e.Latitude == input.LatitudeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter),  e => e.Longitude == input.LongitudeFilter)
						.WhereIf(input.MinIncidentDateFilter != null, e => e.IncidentDate >= input.MinIncidentDateFilter)
						.WhereIf(input.MaxIncidentDateFilter != null, e => e.IncidentDate <= input.MaxIncidentDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter),  e => e.Shift == input.ShiftFilter)
						.WhereIf(input.IsEmployeeFilter > -1,  e => (input.IsEmployeeFilter == 1 && e.IsEmployee) || (input.IsEmployeeFilter == 0 && !e.IsEmployee) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter),  e => e.EmployeeName == input.EmployeeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DetailInformationFilter),  e => e.DetailInformation == input.DetailInformationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryCategoryNameFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.CategoryName == input.IncidentCategoryCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentSubCategoryNameFilter), e => e.IncidentSubCategoryFk != null && e.IncidentSubCategoryFk.Name == input.IncidentSubCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReportedByFk != null && e.ReportedByFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.EmployeeFk != null && e.EmployeeFk.Name == input.UserName3Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentAnalysisNameFilter), e => e.IncidentAnalysisFk != null && e.IncidentAnalysisFk.Name == input.IncidentAnalysisNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter);

			var pagedAndFilteredIncidents = filteredIncidents
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidents = from o in pagedAndFilteredIncidents
                         join o1 in _lookup_userRepository.GetAll() on o.Assignee equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_incidentSubCategoryRepository.GetAll() on o.IncidentSubCategoryId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_userRepository.GetAll() on o.ReportedById equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_userRepository.GetAll() on o.EmployeeId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         join o6 in _lookup_incidentAnalysisRepository.GetAll() on o.IncidentAnalysisId equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()
                         
                         join o7 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o7.Id into j7
                         from s7 in j7.DefaultIfEmpty()
                         
                         select new GetIncidentForViewDto() {
							Incident = new IncidentDto
							{
                                Priority = o.Priority,
                                Status = o.Status,
                                DueDate = o.DueDate,
                                IncidentName = o.IncidentName,
                                IncidentDescription = o.IncidentDescription,
                                NameReportedby = o.NameReportedby,
                                Location = o.Location,
                                Latitude = o.Latitude,
                                Longitude = o.Longitude,
                                IncidentDate = o.IncidentDate,
                                Shift = o.Shift,
                                IsEmployee = o.IsEmployee,
                                EmployeeName = o.EmployeeName,
                                DetailInformation = o.DetailInformation,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString(),
                         	IncidentSubCategoryName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                         	UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                         	IncidentAnalysisName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	IncidentTreatmentName = s7 == null || s7.Name == null ? "" : s7.Name.ToString()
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

		    if (output.Incident.IncidentSubCategoryId != null)
            {
                var _lookupIncidentSubCategory = await _lookup_incidentSubCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentSubCategoryId);
                output.IncidentSubCategoryName = _lookupIncidentSubCategory?.Name?.ToString();
            }

		    if (output.Incident.ReportedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.ReportedById);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.EmployeeId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.EmployeeId);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.IncidentAnalysisId != null)
            {
                var _lookupIncidentAnalysis = await _lookup_incidentAnalysisRepository.FirstOrDefaultAsync((int)output.Incident.IncidentAnalysisId);
                output.IncidentAnalysisName = _lookupIncidentAnalysis?.Name?.ToString();
            }

		    if (output.Incident.IncidentTreatmentId != null)
            {
                var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.Incident.IncidentTreatmentId);
                output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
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

		    if (output.Incident.IncidentSubCategoryId != null)
            {
                var _lookupIncidentSubCategory = await _lookup_incidentSubCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentSubCategoryId);
                output.IncidentSubCategoryName = _lookupIncidentSubCategory?.Name?.ToString();
            }

		    if (output.Incident.ReportedById != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.ReportedById);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.EmployeeId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.EmployeeId);
                output.UserName3 = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.IncidentAnalysisId != null)
            {
                var _lookupIncidentAnalysis = await _lookup_incidentAnalysisRepository.FirstOrDefaultAsync((int)output.Incident.IncidentAnalysisId);
                output.IncidentAnalysisName = _lookupIncidentAnalysis?.Name?.ToString();
            }

		    if (output.Incident.IncidentTreatmentId != null)
            {
                var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.Incident.IncidentTreatmentId);
                output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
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
						.Include( e => e.IncidentSubCategoryFk)
						.Include( e => e.ReportedByFk)
						.Include( e => e.EmployeeFk)
						.Include( e => e.IncidentAnalysisFk)
						.Include( e => e.IncidentTreatmentFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter))
						.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
						.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
						.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
						.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
						.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
						.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter),  e => e.IncidentName == input.IncidentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter),  e => e.IncidentDescription == input.IncidentDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameReportedbyFilter),  e => e.NameReportedby == input.NameReportedbyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter),  e => e.Location == input.LocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter),  e => e.Latitude == input.LatitudeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter),  e => e.Longitude == input.LongitudeFilter)
						.WhereIf(input.MinIncidentDateFilter != null, e => e.IncidentDate >= input.MinIncidentDateFilter)
						.WhereIf(input.MaxIncidentDateFilter != null, e => e.IncidentDate <= input.MaxIncidentDateFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter),  e => e.Shift == input.ShiftFilter)
						.WhereIf(input.IsEmployeeFilter > -1,  e => (input.IsEmployeeFilter == 1 && e.IsEmployee) || (input.IsEmployeeFilter == 0 && !e.IsEmployee) )
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter),  e => e.EmployeeName == input.EmployeeNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DetailInformationFilter),  e => e.DetailInformation == input.DetailInformationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentCategoryCategoryNameFilter), e => e.IncidentCategoryFk != null && e.IncidentCategoryFk.CategoryName == input.IncidentCategoryCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentSubCategoryNameFilter), e => e.IncidentSubCategoryFk != null && e.IncidentSubCategoryFk.Name == input.IncidentSubCategoryNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReportedByFk != null && e.ReportedByFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.EmployeeFk != null && e.EmployeeFk.Name == input.UserName3Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentAnalysisNameFilter), e => e.IncidentAnalysisFk != null && e.IncidentAnalysisFk.Name == input.IncidentAnalysisNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter);

			var query = (from o in filteredIncidents
                         join o1 in _lookup_userRepository.GetAll() on o.Assignee equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _lookup_incidentSubCategoryRepository.GetAll() on o.IncidentSubCategoryId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_userRepository.GetAll() on o.ReportedById equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_userRepository.GetAll() on o.EmployeeId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         join o6 in _lookup_incidentAnalysisRepository.GetAll() on o.IncidentAnalysisId equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()
                         
                         join o7 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o7.Id into j7
                         from s7 in j7.DefaultIfEmpty()
                         
                         select new GetIncidentForViewDto() { 
							Incident = new IncidentDto
							{
                                Priority = o.Priority,
                                Status = o.Status,
                                DueDate = o.DueDate,
                                IncidentName = o.IncidentName,
                                IncidentDescription = o.IncidentDescription,
                                NameReportedby = o.NameReportedby,
                                Location = o.Location,
                                Latitude = o.Latitude,
                                Longitude = o.Longitude,
                                IncidentDate = o.IncidentDate,
                                Shift = o.Shift,
                                IsEmployee = o.IsEmployee,
                                EmployeeName = o.EmployeeName,
                                DetailInformation = o.DetailInformation,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString(),
                         	IncidentSubCategoryName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                         	UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                         	IncidentAnalysisName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	IncidentTreatmentName = s7 == null || s7.Name == null ? "" : s7.Name.ToString()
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
							
			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentSubCategoryLookupTableDto>> GetAllIncidentSubCategoryForTableDropdown()
			{
				return await _lookup_incidentSubCategoryRepository.GetAll()
					.Select(incidentSubCategory => new IncidentIncidentSubCategoryLookupTableDto
					{
						Id = incidentSubCategory.Id,
						DisplayName = incidentSubCategory == null || incidentSubCategory.Name == null ? "" : incidentSubCategory.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentAnalysisLookupTableDto>> GetAllIncidentAnalysisForTableDropdown()
			{
				return await _lookup_incidentAnalysisRepository.GetAll()
					.Select(incidentAnalysis => new IncidentIncidentAnalysisLookupTableDto
					{
						Id = incidentAnalysis.Id,
						DisplayName = incidentAnalysis == null || incidentAnalysis.Name == null ? "" : incidentAnalysis.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentTreatmentLookupTableDto>> GetAllIncidentTreatmentForTableDropdown()
			{
				return await _lookup_incidentTreatmentRepository.GetAll()
					.Select(incidentTreatment => new IncidentIncidentTreatmentLookupTableDto
					{
						Id = incidentTreatment.Id,
						DisplayName = incidentTreatment == null || incidentTreatment.Name == null ? "" : incidentTreatment.Name.ToString()
					}).ToListAsync();
			}
							
    }
}