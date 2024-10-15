using GRC.Authorization.Users;
using GRC.Inspection;
using GRC.Inpection;
using Abp.Organizations;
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
using GRC.StoreProcedure;
using Microsoft.Data.SqlClient;
using Abp.Net.Mail;
using GRC.Notifications;
using Abp.Notifications;
using GRC.MOC;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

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
		private readonly IRepository<EventSubCategory, int> _lookup_eventSubCategoryRepository;
		private readonly IRepository<IncidentClassification, int> _lookup_incidentClassificationRepository;
		private readonly IRepository<IncidentAnalysis,int> _lookup_incidentAnalysisRepository;
		 private readonly IRepository<IncidentTreatment,int> _lookup_incidentTreatmentRepository;
		 private readonly IRepository<OrganizationUnit,long> _lookup_organizationUnitRepository;
		 private readonly IRepository<IncidentUnsafeCondition,int> _lookup_incidentUnsafeConditionRepository;
		 private readonly IRepository<IncidentUnsafePeople,int> _lookup_incidentUnsafePeopleRepository;
		 private readonly IRepository<IncidentPrevention,int> _lookup_incidentPreventionRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IRepository<IncidentHarm> _incidentHarmRepository;
		private readonly IRepository<IncidentInjury> _incidentInjuryRepository;
		private readonly IRepository<InjuryNature> _injuryNatureRepository;
		private readonly IRepository<IncidentTreatment> _incidentTreatmentRepository;
		private readonly IRepository<IncidentInjusryBodyPart> _incidentInjusryBodyPartRepository;
		private readonly IRepository<IncidentinjuryNature> _incidentinjuryNatureRepository;
		private readonly IRepository<IncidentInjuryTreatment> _incidentInjuryTreatmentRepository;


		private readonly IRepository<EnvironmentCondition, int> _lookup_incidentEnvironmentConditionRepository;
		private readonly IRepository<IncidentUnsafeWorkplace> _incidentUnsafeWorkplaceRepository;
		private readonly IRepository<SuggestedChange> _suggestedChangeRepository;
		private readonly IRepository<IncidentUnsafePractice> _incidentUnsafePracticeRepository;
		 private readonly IRepository<IncidentCollaboration> _incidentCollaborationRepository;
		private readonly IEmailSender _emailSender;
		private readonly IRepository<IncidentResponce> _incidentResponceRepository;
		private readonly IRepository<EventSubCategory> _eventSubCategoryRepository;


		private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
		public IncidentsAppService(IRepository<EventSubCategory> eventSubCategoryRepository,IRepository<IncidentResponce> incidentResponceRepository,IRepository<IncidentInjuryTreatment> incidentInjuryTreatmentRepository,IRepository<IncidentinjuryNature> incidentinjuryNatureRepository,IAppNotifier appNotifier,IUserEmailer userEmailer,IEmailSender emailSender,IRepository<IncidentCollaboration> incidentCollaborationRepository,IRepository<IncidentUnsafePractice> incidentUnsafePracticeRepository,IRepository<SuggestedChange> suggestedChangeRepository,IRepository<IncidentUnsafeWorkplace> incidentUnsafeWorkplaceRepository,IRepository<IncidentInjusryBodyPart> incidentInjusryBodyPartRepository,IRepository<IncidentTreatment> incidentTreatmentRepository,IRepository<InjuryNature> injuryNatureRepository,IRepository<IncidentInjury> incidentInjuryRepository,IRepository<IncidentHarm> incidentHarmRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<EnvironmentCondition, int> lookup_incidentEnvironmentConditionRepository,IRepository<IncidentClassification, int> lookup_incidentClassificationRepository,IRepository<EventSubCategory, int> lookup_eventSubCategoryRepository,IRepository<Incident> incidentRepository, IIncidentsExcelExporter incidentsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<IncidentCategory, int> lookup_incidentCategoryRepository, IRepository<IncidentSubCategory, int> lookup_incidentSubCategoryRepository, IRepository<IncidentAnalysis, int> lookup_incidentAnalysisRepository, IRepository<IncidentTreatment, int> lookup_incidentTreatmentRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<IncidentUnsafeCondition, int> lookup_incidentUnsafeConditionRepository, IRepository<IncidentUnsafePeople, int> lookup_incidentUnsafePeopleRepository, IRepository<IncidentPrevention, int> lookup_incidentPreventionRepository) 
		  {
			_incidentInjuryTreatmentRepository = incidentInjuryTreatmentRepository;
			_incidentinjuryNatureRepository = incidentinjuryNatureRepository;
			_emailSender = emailSender;
			_userEmailer = userEmailer;
			_appNotifier = appNotifier;
			_incidentRepository = incidentRepository;
			_incidentsExcelExporter = incidentsExcelExporter;
			_lookup_userRepository = lookup_userRepository;
		_lookup_incidentCategoryRepository = lookup_incidentCategoryRepository;
		_lookup_incidentSubCategoryRepository = lookup_incidentSubCategoryRepository;
		_lookup_incidentAnalysisRepository = lookup_incidentAnalysisRepository;
		_lookup_incidentTreatmentRepository = lookup_incidentTreatmentRepository;
		_lookup_organizationUnitRepository = lookup_organizationUnitRepository;
		_lookup_incidentUnsafeConditionRepository = lookup_incidentUnsafeConditionRepository;
		_lookup_incidentUnsafePeopleRepository = lookup_incidentUnsafePeopleRepository;
		_lookup_incidentPreventionRepository = lookup_incidentPreventionRepository;
		_lookup_eventSubCategoryRepository = lookup_eventSubCategoryRepository;
			_lookup_incidentEnvironmentConditionRepository = lookup_incidentEnvironmentConditionRepository;
			_lookup_incidentClassificationRepository = lookup_incidentClassificationRepository;
			_storeProcedureRepository = storeProcedureRepository;
			_incidentHarmRepository = incidentHarmRepository;
			_incidentInjuryRepository = incidentInjuryRepository;
			_injuryNatureRepository = injuryNatureRepository;
			_incidentTreatmentRepository = incidentTreatmentRepository;
			_incidentInjusryBodyPartRepository = incidentInjusryBodyPartRepository;
			_incidentUnsafeWorkplaceRepository = incidentUnsafeWorkplaceRepository;
			_suggestedChangeRepository = suggestedChangeRepository;
			_incidentUnsafePracticeRepository = incidentUnsafePracticeRepository;
			_incidentCollaborationRepository = incidentCollaborationRepository;
			_incidentResponceRepository = incidentResponceRepository;
			_eventSubCategoryRepository = eventSubCategoryRepository;

		  }

		 public async Task<PagedResultDto<GetIncidentForViewDto>> GetAll(GetAllIncidentsInput input)
         {
			
			var filteredIncidents = _incidentRepository.GetAll()
						.Include( e => e.AssigneeFk)
						
						.Include( e => e.ReportedByFk)
						.Include( e => e.EmployeeFk)
						.Include( e => e.IncidentAnalysisFk)
						.Include( e => e.IncidentTreatmentFk)
						.Include( e => e.AssaultUserFk)
						.Include( e => e.AssaultDepartmentFk)
						.Include( e => e.IncidentUnsafeConditionFk)
						.Include( e => e.IncidentUnsafePeopleFk)
						.Include( e => e.IncidentPreventionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter) || e.Site.Contains(input.Filter) || e.ObservationSituation.Contains(input.Filter) || e.ObservationInvolved.Contains(input.Filter) || e.ObservationLocation.Contains(input.Filter) || e.ObservationShift.Contains(input.Filter) || e.ObservationWintnessName.Contains(input.Filter) || e.Activities.Contains(input.Filter) || e.Equipment.Contains(input.Filter) || e.WhatHappend.Contains(input.Filter) || e.IncidentNotifiedName.Contains(input.Filter) || e.IncidentWitnessName.Contains(input.Filter) || e.PoliceDescription.Contains(input.Filter) || e.PossibleCause.Contains(input.Filter) || e.PossibleAction.Contains(input.Filter))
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
						.WhereIf(!string.IsNullOrWhiteSpace(input.SiteFilter),  e => e.Site == input.SiteFilter)
						.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
						.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
						.WhereIf(input.MinIsSafeFilter != null, e => e.IsSafe >= input.MinIsSafeFilter)
						.WhereIf(input.MaxIsSafeFilter != null, e => e.IsSafe <= input.MaxIsSafeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationSituationFilter),  e => e.ObservationSituation == input.ObservationSituationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationInvolvedFilter),  e => e.ObservationInvolved == input.ObservationInvolvedFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationLocationFilter),  e => e.ObservationLocation == input.ObservationLocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationShiftFilter),  e => e.ObservationShift == input.ObservationShiftFilter)
						.WhereIf(input.MinObservationWitnessFilter != null, e => e.ObservationWitness >= input.MinObservationWitnessFilter)
						.WhereIf(input.MaxObservationWitnessFilter != null, e => e.ObservationWitness <= input.MaxObservationWitnessFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationWintnessNameFilter),  e => e.ObservationWintnessName == input.ObservationWintnessNameFilter)
						.WhereIf(input.MinObservationNotificationFilter != null, e => e.ObservationNotification >= input.MinObservationNotificationFilter)
						.WhereIf(input.MaxObservationNotificationFilter != null, e => e.ObservationNotification <= input.MaxObservationNotificationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActivitiesFilter),  e => e.Activities == input.ActivitiesFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentFilter),  e => e.Equipment == input.EquipmentFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.WhatHappendFilter),  e => e.WhatHappend == input.WhatHappendFilter)
						.WhereIf(input.MinEquipSpecifiedFilter != null, e => e.EquipSpecified >= input.MinEquipSpecifiedFilter)
						.WhereIf(input.MaxEquipSpecifiedFilter != null, e => e.EquipSpecified <= input.MaxEquipSpecifiedFilter)
						.WhereIf(input.MinEquipAvailableFilter != null, e => e.EquipAvailable >= input.MinEquipAvailableFilter)
						.WhereIf(input.MaxEquipAvailableFilter != null, e => e.EquipAvailable <= input.MaxEquipAvailableFilter)
						.WhereIf(input.MinEquipUsedFilter != null, e => e.EquipUsed >= input.MinEquipUsedFilter)
						.WhereIf(input.MaxEquipUsedFilter != null, e => e.EquipUsed <= input.MaxEquipUsedFilter)
						.WhereIf(input.MinIncidentNotifiedFilter != null, e => e.IncidentNotified >= input.MinIncidentNotifiedFilter)
						.WhereIf(input.MaxIncidentNotifiedFilter != null, e => e.IncidentNotified <= input.MaxIncidentNotifiedFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNotifiedNameFilter),  e => e.IncidentNotifiedName == input.IncidentNotifiedNameFilter)
						.WhereIf(input.MinIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness >= input.MinIncidentAnyWitnessFilter)
						.WhereIf(input.MaxIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness <= input.MaxIncidentAnyWitnessFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentWitnessNameFilter),  e => e.IncidentWitnessName == input.IncidentWitnessNameFilter)
						.WhereIf(input.MinWeatherConditionFilter != null, e => e.WeatherCondition >= input.MinWeatherConditionFilter)
						.WhereIf(input.MaxWeatherConditionFilter != null, e => e.WeatherCondition <= input.MaxWeatherConditionFilter)
						.WhereIf(input.MinPoliceCalledFilter != null, e => e.PoliceCalled >= input.MinPoliceCalledFilter)
						.WhereIf(input.MaxPoliceCalledFilter != null, e => e.PoliceCalled <= input.MaxPoliceCalledFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PoliceDescriptionFilter),  e => e.PoliceDescription == input.PoliceDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PossibleCauseFilter),  e => e.PossibleCause == input.PossibleCauseFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PossibleActionFilter),  e => e.PossibleAction == input.PossibleActionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReportedByFk != null && e.ReportedByFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.EmployeeFk != null && e.EmployeeFk.Name == input.UserName3Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentAnalysisNameFilter), e => e.IncidentAnalysisFk != null && e.IncidentAnalysisFk.Name == input.IncidentAnalysisNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.AssaultUserFk != null && e.AssaultUserFk.Name == input.UserName4Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.AssaultDepartmentFk != null && e.AssaultDepartmentFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafeConditionNameFilter), e => e.IncidentUnsafeConditionFk != null && e.IncidentUnsafeConditionFk.Name == input.IncidentUnsafeConditionNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafePeopleNameFilter), e => e.IncidentUnsafePeopleFk != null && e.IncidentUnsafePeopleFk.Name == input.IncidentUnsafePeopleNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentPreventionNameFilter), e => e.IncidentPreventionFk != null && e.IncidentPreventionFk.Name == input.IncidentPreventionNameFilter);

			var pagedAndFilteredIncidents = filteredIncidents
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var incidents = from o in pagedAndFilteredIncidents
                         join o1 in _lookup_userRepository.GetAll() on o.Assignee equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_incidentCategoryRepository.GetAll() on o.IncidentCategoryId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         join o3 in _eventSubCategoryRepository.GetAll() on o.IncidentSubCategoryId equals o3.Id into j3
                         from s3 in j3.DefaultIfEmpty()
                         
                         join o4 in _lookup_userRepository.GetAll() on o.ReportedById equals o4.Id into j4
                         from s4 in j4.DefaultIfEmpty()
                         
                         join o5 in _lookup_userRepository.GetAll() on o.EmployeeId equals o5.Id into j5
                         from s5 in j5.DefaultIfEmpty()
                         
                         join o6 in _lookup_incidentAnalysisRepository.GetAll() on o.IncidentAnalysisId equals o6.Id into j6
                         from s6 in j6.DefaultIfEmpty()
                         
                         join o7 in _lookup_incidentTreatmentRepository.GetAll() on o.IncidentTreatmentId equals o7.Id into j7
                         from s7 in j7.DefaultIfEmpty()
                         
                         join o8 in _lookup_userRepository.GetAll() on o.AssaultUserId equals o8.Id into j8
                         from s8 in j8.DefaultIfEmpty()
                         
                         join o9 in _lookup_organizationUnitRepository.GetAll() on o.AssaultDepartmentId equals o9.Id into j9
                         from s9 in j9.DefaultIfEmpty()
                         
                         join o10 in _lookup_incidentUnsafeConditionRepository.GetAll() on o.IncidentUnsafeConditionId equals o10.Id into j10
                         from s10 in j10.DefaultIfEmpty()
                         
                         join o11 in _lookup_incidentUnsafePeopleRepository.GetAll() on o.IncidentUnsafePeopleId equals o11.Id into j11
                         from s11 in j11.DefaultIfEmpty()
                         
                         join o12 in _lookup_incidentPreventionRepository.GetAll() on o.IncidentPreventionId equals o12.Id into j12
                         from s12 in j12.DefaultIfEmpty()

							join o13 in _incidentResponceRepository.GetAll() on o.Id equals o13.IncidentId into j13
							from s13 in j13.DefaultIfEmpty()

							select new GetIncidentForViewDto() {
							Incident = new IncidentDto
							{
                                AutoCode = o.AutoCode,
								IncidentCategoryId=o.IncidentCategoryId,
								IncidentSubCategoryId=o.IncidentSubCategoryId,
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
                                Site = o.Site,
                                Classification = o.Classification,
                                IsSafe = o.IsSafe,
                                ObservationSituation = o.ObservationSituation,
                                ObservationInvolved = o.ObservationInvolved,
                                ObservationLocation = o.ObservationLocation,
                                ObservationShift = o.ObservationShift,
                                ObservationWitness = o.ObservationWitness,
                                ObservationWintnessName = o.ObservationWintnessName,
                                ObservationNotification = o.ObservationNotification,
                                Activities = o.Activities,
                                Equipment = o.Equipment,
                                WhatHappend = o.WhatHappend,
                                EquipSpecified = o.EquipSpecified,
                                EquipAvailable = o.EquipAvailable,
                                EquipUsed = o.EquipUsed,
                                IncidentNotified = o.IncidentNotified,
                                IncidentNotifiedName = o.IncidentNotifiedName,
                                IncidentAnyWitness = o.IncidentAnyWitness,
                                IncidentWitnessName = o.IncidentWitnessName,
                                WeatherCondition = o.WeatherCondition,
                                PoliceCalled = o.PoliceCalled,
                                PoliceDescription = o.PoliceDescription,
                                PossibleCause = o.PossibleCause,
                                PossibleAction = o.PossibleAction,
                                Id = o.Id,
								Reportable=s13.Reportable
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString(),
                         	IncidentSubCategoryName = s3 == null || s3.SubCategory == null ? "" : s3.SubCategory.ToString(),
                         	UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                         	UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                         	IncidentAnalysisName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	IncidentTreatmentName = s7 == null || s7.Name == null ? "" : s7.Name.ToString(),
                         	UserName4 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                         	OrganizationUnitDisplayName = s9 == null || s9.DisplayName == null ? "" : s9.DisplayName.ToString(),
                         	IncidentUnsafeConditionName = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                         	IncidentUnsafePeopleName = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                         	IncidentPreventionName = s12 == null || s12.Name == null ? "" : s12.Name.ToString()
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

		    if (output.Incident.AssaultUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.AssaultUserId);
                output.UserName4 = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.AssaultDepartmentId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Incident.AssaultDepartmentId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.Incident.IncidentUnsafeConditionId != null)
            {
                var _lookupIncidentUnsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafeConditionId);
                output.IncidentUnsafeConditionName = _lookupIncidentUnsafeCondition?.Name?.ToString();
            }

		    if (output.Incident.IncidentUnsafePeopleId != null)
            {
                var _lookupIncidentUnsafePeople = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafePeopleId);
                output.IncidentUnsafePeopleName = _lookupIncidentUnsafePeople?.Name?.ToString();
            }

		    if (output.Incident.IncidentPreventionId != null)
            {
                var _lookupIncidentPrevention = await _lookup_incidentPreventionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentPreventionId);
                output.IncidentPreventionName = _lookupIncidentPrevention?.Name?.ToString();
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

		    if (output.Incident.AssaultUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.AssaultUserId);
                output.UserName4 = _lookupUser?.Name?.ToString();
            }

		    if (output.Incident.AssaultDepartmentId != null)
            {
                var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Incident.AssaultDepartmentId);
                output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
            }

		    if (output.Incident.IncidentUnsafeConditionId != null)
            {
                var _lookupIncidentUnsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafeConditionId);
                output.IncidentUnsafeConditionName = _lookupIncidentUnsafeCondition?.Name?.ToString();
            }

		    if (output.Incident.IncidentUnsafePeopleId != null)
            {
                var _lookupIncidentUnsafePeople = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafePeopleId);
                output.IncidentUnsafePeopleName = _lookupIncidentUnsafePeople?.Name?.ToString();
            }

		    if (output.Incident.IncidentPreventionId != null)
            {
                var _lookupIncidentPrevention = await _lookup_incidentPreventionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentPreventionId);
                output.IncidentPreventionName = _lookupIncidentPrevention?.Name?.ToString();
            }
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditIncidentDto input)
         {
			int Id = 0;
			if (input.Id == null){
				Id = await Create(input);
			}
			else{
				Id = await Update(input);
			}
			return Id;

		}

		[AbpAuthorize(AppPermissions.Pages_Incidents_Create)]
		 protected virtual async Task<int> Create(CreateOrEditIncidentDto input)
         {
            var incident = ObjectMapper.Map<Incident>(input);
            if (input.UnsafeWorkplaces != null)
            {
              input.UnsafeWorkplaceData = string.Join(",", input.UnsafeWorkplaces);

            }
            if (input.UnsafePracticeData != null)
            {
                input.UnsafePracticeData = string.Join(",", input.UnsafePractices);

            }
            if (input.PreventionData != null)
            {
                input.PreventionData = string.Join(",", input.Prevention);

            }
            //if (input.IncidentCollaborations != null)
            //{
            //    foreach (var itm in input.IncidentCollaborations)
            //    {
            //        IncidentCollaboration incidentCollaboration = new IncidentCollaboration();
            //        incidentCollaboration.IncidentId = id;
            //        incidentCollaboration.UserId = Convert.ToInt64(itm);
            //        if (AbpSession.TenantId != null)
            //        {
            //            incidentCollaboration.TenantId = (int?)AbpSession.TenantId;
            //        }
            //        await _incidentCollaborationRepository.InsertAsync(incidentCollaboration);
            //        var user = await UserManager.GetUserByIdAsync(itm);
            //        var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);

            //        //await _userEmailer.(
            //        await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "An incident is reported", NotificationSeverity.Warn);
            //        //MailMessage mail = new MailMessage
            //        //{
            //        //    Subject = "A Corective action is Rejected",
            //        //    Body = "A Corective action is Rejected",
            //        //    IsBodyHtml = true,
            //        //    To = { user.EmailAddress },
            //        //    From = new MailAddress(usermain.EmailAddress)
            //        //};
            //        //await _emailSender.SendAsync(mail);
            //    }
            //}

            if (AbpSession.TenantId != null)
			{
				incident.TenantId = (int?) AbpSession.TenantId;
			}


			var id = await _incidentRepository.InsertAndGetIdAsync(incident);

			if (input.Incidentharm != null)
			{
				foreach (var itm in input.Incidentharm)
				{
					IncidentHarm incidentHarm = new IncidentHarm();
					incidentHarm.IncidentId = id;
					incidentHarm.HarmId = itm;
					if (AbpSession.TenantId != null)
					{
						incidentHarm.TenantId = (int?)AbpSession.TenantId;
					}
					await _incidentHarmRepository.InsertAsync(incidentHarm);
				}
			}
			
			if (input.Repeated != null)
			{
				foreach (var itm in input.Repeated)
				{
					var incidentInjury = ObjectMapper.Map<IncidentInjury>(itm);

					incidentInjury.IncidentId = id;
					if (AbpSession.TenantId != null)
					{
						incidentInjury.TenantId = (int?)AbpSession.TenantId;
					}
					var Id=await _incidentInjuryRepository.InsertAndGetIdAsync(incidentInjury);

					if (itm.injuryNature != null)
					{
						foreach (var itm1 in itm.injuryNature)
						{
							
						}
					}
					if (itm.incidentTreatment != null)
					{
						foreach (var itm1 in itm.incidentTreatment)
						{
							
						}
					}
					if (itm.injurypart != null)
					{
						
					}
				}
			}

			return id;

		}

		[AbpAuthorize(AppPermissions.Pages_Incidents_Edit)]
		 protected virtual async Task<int> Update(CreateOrEditIncidentDto input)
         {
            var incident = await _incidentRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, incident);
			return (int)input.Id;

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
						
						.Include( e => e.ReportedByFk)
						.Include( e => e.EmployeeFk)
						.Include( e => e.IncidentAnalysisFk)
						.Include( e => e.IncidentTreatmentFk)
						.Include( e => e.AssaultUserFk)
						.Include( e => e.AssaultDepartmentFk)
						.Include( e => e.IncidentUnsafeConditionFk)
						.Include( e => e.IncidentUnsafePeopleFk)
						.Include( e => e.IncidentPreventionFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter) || e.Site.Contains(input.Filter) || e.ObservationSituation.Contains(input.Filter) || e.ObservationInvolved.Contains(input.Filter) || e.ObservationLocation.Contains(input.Filter) || e.ObservationShift.Contains(input.Filter) || e.ObservationWintnessName.Contains(input.Filter) || e.Activities.Contains(input.Filter) || e.Equipment.Contains(input.Filter) || e.WhatHappend.Contains(input.Filter) || e.IncidentNotifiedName.Contains(input.Filter) || e.IncidentWitnessName.Contains(input.Filter) || e.PoliceDescription.Contains(input.Filter) || e.PossibleCause.Contains(input.Filter) || e.PossibleAction.Contains(input.Filter))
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
						.WhereIf(!string.IsNullOrWhiteSpace(input.SiteFilter),  e => e.Site == input.SiteFilter)
						.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
						.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
						.WhereIf(input.MinIsSafeFilter != null, e => e.IsSafe >= input.MinIsSafeFilter)
						.WhereIf(input.MaxIsSafeFilter != null, e => e.IsSafe <= input.MaxIsSafeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationSituationFilter),  e => e.ObservationSituation == input.ObservationSituationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationInvolvedFilter),  e => e.ObservationInvolved == input.ObservationInvolvedFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationLocationFilter),  e => e.ObservationLocation == input.ObservationLocationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationShiftFilter),  e => e.ObservationShift == input.ObservationShiftFilter)
						.WhereIf(input.MinObservationWitnessFilter != null, e => e.ObservationWitness >= input.MinObservationWitnessFilter)
						.WhereIf(input.MaxObservationWitnessFilter != null, e => e.ObservationWitness <= input.MaxObservationWitnessFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationWintnessNameFilter),  e => e.ObservationWintnessName == input.ObservationWintnessNameFilter)
						.WhereIf(input.MinObservationNotificationFilter != null, e => e.ObservationNotification >= input.MinObservationNotificationFilter)
						.WhereIf(input.MaxObservationNotificationFilter != null, e => e.ObservationNotification <= input.MaxObservationNotificationFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActivitiesFilter),  e => e.Activities == input.ActivitiesFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentFilter),  e => e.Equipment == input.EquipmentFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.WhatHappendFilter),  e => e.WhatHappend == input.WhatHappendFilter)
						.WhereIf(input.MinEquipSpecifiedFilter != null, e => e.EquipSpecified >= input.MinEquipSpecifiedFilter)
						.WhereIf(input.MaxEquipSpecifiedFilter != null, e => e.EquipSpecified <= input.MaxEquipSpecifiedFilter)
						.WhereIf(input.MinEquipAvailableFilter != null, e => e.EquipAvailable >= input.MinEquipAvailableFilter)
						.WhereIf(input.MaxEquipAvailableFilter != null, e => e.EquipAvailable <= input.MaxEquipAvailableFilter)
						.WhereIf(input.MinEquipUsedFilter != null, e => e.EquipUsed >= input.MinEquipUsedFilter)
						.WhereIf(input.MaxEquipUsedFilter != null, e => e.EquipUsed <= input.MaxEquipUsedFilter)
						.WhereIf(input.MinIncidentNotifiedFilter != null, e => e.IncidentNotified >= input.MinIncidentNotifiedFilter)
						.WhereIf(input.MaxIncidentNotifiedFilter != null, e => e.IncidentNotified <= input.MaxIncidentNotifiedFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNotifiedNameFilter),  e => e.IncidentNotifiedName == input.IncidentNotifiedNameFilter)
						.WhereIf(input.MinIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness >= input.MinIncidentAnyWitnessFilter)
						.WhereIf(input.MaxIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness <= input.MaxIncidentAnyWitnessFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentWitnessNameFilter),  e => e.IncidentWitnessName == input.IncidentWitnessNameFilter)
						.WhereIf(input.MinWeatherConditionFilter != null, e => e.WeatherCondition >= input.MinWeatherConditionFilter)
						.WhereIf(input.MaxWeatherConditionFilter != null, e => e.WeatherCondition <= input.MaxWeatherConditionFilter)
						.WhereIf(input.MinPoliceCalledFilter != null, e => e.PoliceCalled >= input.MinPoliceCalledFilter)
						.WhereIf(input.MaxPoliceCalledFilter != null, e => e.PoliceCalled <= input.MaxPoliceCalledFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PoliceDescriptionFilter),  e => e.PoliceDescription == input.PoliceDescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PossibleCauseFilter),  e => e.PossibleCause == input.PossibleCauseFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.PossibleActionFilter),  e => e.PossibleAction == input.PossibleActionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReportedByFk != null && e.ReportedByFk.Name == input.UserName2Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.EmployeeFk != null && e.EmployeeFk.Name == input.UserName3Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentAnalysisNameFilter), e => e.IncidentAnalysisFk != null && e.IncidentAnalysisFk.Name == input.IncidentAnalysisNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.AssaultUserFk != null && e.AssaultUserFk.Name == input.UserName4Filter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.AssaultDepartmentFk != null && e.AssaultDepartmentFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafeConditionNameFilter), e => e.IncidentUnsafeConditionFk != null && e.IncidentUnsafeConditionFk.Name == input.IncidentUnsafeConditionNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafePeopleNameFilter), e => e.IncidentUnsafePeopleFk != null && e.IncidentUnsafePeopleFk.Name == input.IncidentUnsafePeopleNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentPreventionNameFilter), e => e.IncidentPreventionFk != null && e.IncidentPreventionFk.Name == input.IncidentPreventionNameFilter);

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
                         
                         join o8 in _lookup_userRepository.GetAll() on o.AssaultUserId equals o8.Id into j8
                         from s8 in j8.DefaultIfEmpty()
                         
                         join o9 in _lookup_organizationUnitRepository.GetAll() on o.AssaultDepartmentId equals o9.Id into j9
                         from s9 in j9.DefaultIfEmpty()
                         
                         join o10 in _lookup_incidentUnsafeConditionRepository.GetAll() on o.IncidentUnsafeConditionId equals o10.Id into j10
                         from s10 in j10.DefaultIfEmpty()
                         
                         join o11 in _lookup_incidentUnsafePeopleRepository.GetAll() on o.IncidentUnsafePeopleId equals o11.Id into j11
                         from s11 in j11.DefaultIfEmpty()
                         
                         join o12 in _lookup_incidentPreventionRepository.GetAll() on o.IncidentPreventionId equals o12.Id into j12
                         from s12 in j12.DefaultIfEmpty()
                         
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
                                Site = o.Site,
                                Classification = o.Classification,
                                IsSafe = o.IsSafe,
                                ObservationSituation = o.ObservationSituation,
                                ObservationInvolved = o.ObservationInvolved,
                                ObservationLocation = o.ObservationLocation,
                                ObservationShift = o.ObservationShift,
                                ObservationWitness = o.ObservationWitness,
                                ObservationWintnessName = o.ObservationWintnessName,
                                ObservationNotification = o.ObservationNotification,
                                Activities = o.Activities,
                                Equipment = o.Equipment,
                                WhatHappend = o.WhatHappend,
                                EquipSpecified = o.EquipSpecified,
                                EquipAvailable = o.EquipAvailable,
                                EquipUsed = o.EquipUsed,
                                IncidentNotified = o.IncidentNotified,
                                IncidentNotifiedName = o.IncidentNotifiedName,
                                IncidentAnyWitness = o.IncidentAnyWitness,
                                IncidentWitnessName = o.IncidentWitnessName,
                                WeatherCondition = o.WeatherCondition,
                                PoliceCalled = o.PoliceCalled,
                                PoliceDescription = o.PoliceDescription,
                                PossibleCause = o.PossibleCause,
                                PossibleAction = o.PossibleAction,
                                Id = o.Id
							},
                         	UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                         	IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString(),
                         	IncidentSubCategoryName = s3 == null || s3.Name == null ? "" : s3.Name.ToString(),
                         	UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                         	UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                         	IncidentAnalysisName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                         	IncidentTreatmentName = s7 == null || s7.Name == null ? "" : s7.Name.ToString(),
                         	UserName4 = s8 == null || s8.Name == null ? "" : s8.Name.ToString(),
                         	OrganizationUnitDisplayName = s9 == null || s9.DisplayName == null ? "" : s9.DisplayName.ToString(),
                         	IncidentUnsafeConditionName = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                         	IncidentUnsafePeopleName = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                         	IncidentPreventionName = s12 == null || s12.Name == null ? "" : s12.Name.ToString()
						 });


            var incidentListDtos = await query.ToListAsync();

            return _incidentsExcelExporter.ExportToFile(incidentListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentUserLookupTableDto>> GetAllUserForTableDropdown()
			{
				return await (from u in  _lookup_userRepository.GetAll()
						join i in  _incidentInjuryRepository.GetAll() on u.Id equals i.UserId
						select new IncidentUserLookupTableDto
						{
							Id = u.Id,
							DisplayName = u.FullName
						}).ToListAsync();
			}


		public async Task<IEnumerable<Employee>> UserListWithDepartment()
		{
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = ObjectMapper.Map<List<Employee>>(await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters));
            var groupedData = data.GroupBy(c => new { c.DisplayName, c.Id, c.ParentId }).ToList();
            List<Employee> result = new List<Employee>();

            foreach (var group in groupedData)
            {
                var parentNode = new Employee
                {
                    Id = group.Key.Id,
                    ParentId = group.Key.ParentId,
                    Fullname = group.Key.DisplayName,
                    Icon = "home",
                    Expanded = false,
                    HasTeam = true,
                    selectable = false,
                };
                result.Add(parentNode);
                if (group.Key.ParentId != null)
                {
                    foreach (var itm in group)
                    {
                        var childNode = new Employee
                        {
                            Id = (itm.Id + "-" + itm.UserId),
                            ParentId = group.Key.Id,
                            UserId = itm.UserId,
                            Fullname = itm.Fullname,
                            DesignationTitle = itm.DesignationTitle,
                            Expanded = false,
                            HasTeam = true,
                            selectable = true,
                        };
                        result.Add(childNode);
                    }
                }
              

            }
            return result;

        }

        [AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentCategoryLookupTableDto>> GetAllIncidentCategoryForTableDropdown()
			{
				return await _lookup_incidentClassificationRepository.GetAll()
					.Select(incidentCategory => new IncidentIncidentCategoryLookupTableDto
					{
						Id = incidentCategory.Id,
						DisplayName = incidentCategory == null || incidentCategory.Name == null ? "" : incidentCategory.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentSubCategoryLookupTableDto>> GetAllIncidentSubCategoryForTableDropdown(int id)
			{
				return await _lookup_eventSubCategoryRepository.GetAll().Where(c=>c.EventId==id)
					.Select(incidentSubCategory => new IncidentIncidentSubCategoryLookupTableDto
					{
						Id = incidentSubCategory.Id,
						DisplayName = incidentSubCategory == null || incidentSubCategory.SubCategory == null ? "" : incidentSubCategory.SubCategory.ToString()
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
							
			public async Task<IEnumerable<SelectListItem>> GetAllOrganizationUnitForTableDropdown()
			{
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllDepartmentByCompany", parameters);


            var selectListGroups = data
            .Where(c => c.ParentId == null)
            .Select(i => new
            {
                Code = i.Code,
                Group = new SelectListGroup { Name = i.DisplayName }
            })
            .ToDictionary(x => x.Code, x => x.Group);

            // Create the SelectListItems with appropriate groups  
            var selectListItems = data
            .Where(user => user.ParentId != null) // Exclude parent items from the dropdown  
            .Select(user => new SelectListItem
            {
                Value = user.Id.ToString(),
                Text = user.DisplayName,
                Group = selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            })
            .ToList();
            //var selectListItems = data
            //    .Where(user => user.ParentId != null || data.Any(child => child.ParentId == user.Id))
            //    .Select(user => new SelectListItem
            //    {
            //        Value = user.Id.ToString(),
            //        Text = user.DisplayName,
            //        Group = user.ParentId == null ? null : selectListGroups.FirstOrDefault(g => user.Code.StartsWith(g.Key)).Value
            //    })
            //    .ToList();

            return selectListItems;
        }

		
		[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllIncidentUnsafeConditionForTableDropdown()
			{
				return await _lookup_incidentUnsafeConditionRepository.GetAll()
					.Select(incidentUnsafeCondition => new IncidentIncidentUnsafeConditionLookupTableDto
					{
						Id = incidentUnsafeCondition.Id,
						DisplayName = incidentUnsafeCondition == null || incidentUnsafeCondition.Name == null ? "" : incidentUnsafeCondition.Name.ToString()
					}).ToListAsync();
			}
		[AbpAuthorize(AppPermissions.Pages_Incidents)]
		public async Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllEnvironmentConditionForTableDropdown()
		{
			return await _lookup_incidentEnvironmentConditionRepository.GetAll()
				.Select(incidentUnsafeCondition => new IncidentIncidentUnsafeConditionLookupTableDto
				{
					Id = incidentUnsafeCondition.Id,
					DisplayName = incidentUnsafeCondition == null || incidentUnsafeCondition.Name == null ? "" : incidentUnsafeCondition.Name.ToString()
				}).ToListAsync();
		}
           
		[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentUnsafePeopleLookupTableDto>> GetAllIncidentUnsafePeopleForTableDropdown()
			{
				return await _lookup_incidentUnsafePeopleRepository.GetAll()
					.Select(incidentUnsafePeople => new IncidentIncidentUnsafePeopleLookupTableDto
					{
						Id = incidentUnsafePeople.Id,
						DisplayName = incidentUnsafePeople == null || incidentUnsafePeople.Name == null ? "" : incidentUnsafePeople.Name.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_Incidents)]
			public async Task<List<IncidentIncidentPreventionLookupTableDto>> GetAllIncidentPreventionForTableDropdown()
			{
				return await _lookup_incidentPreventionRepository.GetAll()
					.Select(incidentPrevention => new IncidentIncidentPreventionLookupTableDto
					{
						Id = incidentPrevention.Id,
						DisplayName = incidentPrevention == null || incidentPrevention.Name == null ? "" : incidentPrevention.Name.ToString()
					}).ToListAsync();
			}
							
    }
}