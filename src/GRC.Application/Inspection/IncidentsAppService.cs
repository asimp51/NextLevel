using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Extensions;
using Abp.Linq;
using Abp.Linq.Extensions;
using Abp.Localization;
using Abp.Net.Mail;
using Abp.Notifications;
using Abp.Organizations;
using Abp.Timing;
using GRC.Authorization;
using GRC.Authorization.Roles;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.CAR.Dtos;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using GRC.FileStorage;
using GRC.Inpection;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.Inspection.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.LookUps;
using GRC.MOC;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Notifications;
using GRC.QMS.App.InternalAudit.Importing;
using GRC.StoreProcedure;
using GRC.TrainingManagement.Dtos;
using GRC.WorkManagement;
using IdentityServer4.Test;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using NUglify.Helpers;
using PayPalCheckoutSdk.Orders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using static Abp.Zero.Configuration.AbpZeroSettingNames;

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
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<PossibleCause> _possibleCauseRepository;
        private readonly IRepository<IncidentAssault> _incidentAssaultRepository;
        private readonly IRepository<InjuryClassification, int> _lookup_injuryClassificationRepository;
        private readonly IRepository<BodyPart, int> _lookup_bodyPartRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;

        private readonly IRepository<EnvironmentCondition, int> _lookup_incidentEnvironmentConditionRepository;
		private readonly IRepository<IncidentUnsafeWorkplace> _incidentUnsafeWorkplaceRepository;
		private readonly IRepository<SuggestedChange> _suggestedChangeRepository;
		private readonly IRepository<IncidentUnsafePractice> _incidentUnsafePracticeRepository;
		 private readonly IRepository<IncidentCollaboration> _incidentCollaborationRepository;
		private readonly IEmailSender _emailSender;
		private readonly IRepository<IncidentResponce> _incidentResponceRepository;
		private readonly IRepository<EventSubCategory> _eventSubCategoryRepository;
        private readonly IBlobMethods _blobMethods;


        private readonly IRepository<LTDesignation> _ltdesignationRepository;
        private readonly IUserEmailer _userEmailer;
		private readonly IAppNotifier _appNotifier;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<TodoAssignee> _todoAssigneeRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IRepository<IncidentVehicle> _incidentVehicleRepository;

        public IAsyncQueryableExecuter AsyncQueryableExecuter
        {
            get;
            set;
        }
        public IncidentsAppService(IRepository<IncidentVehicle> incidentVehicleRepository,IRepository<IncidentAssault> incidentAssaultRepository,IHttpContextAccessor httpContextAccessor,IUnitOfWorkManager unitOfWorkManager,IRepository<TodoAssignee> todoAssigneeRepository,IRepository<Todolist> todolistRepository,IRepository<PossibleCause> possibleCauseRepository,IBlobMethods blobMethods,IRepository<Project> projectRepository,IRepository<EventSubCategory> eventSubCategoryRepository,IRepository<IncidentResponce> incidentResponceRepository,IRepository<IncidentInjuryTreatment> incidentInjuryTreatmentRepository,IRepository<IncidentinjuryNature> incidentinjuryNatureRepository,IAppNotifier appNotifier,IUserEmailer userEmailer,IEmailSender emailSender,IRepository<IncidentCollaboration> incidentCollaborationRepository,IRepository<IncidentUnsafePractice> incidentUnsafePracticeRepository,IRepository<SuggestedChange> suggestedChangeRepository,IRepository<IncidentUnsafeWorkplace> incidentUnsafeWorkplaceRepository,IRepository<IncidentInjusryBodyPart> incidentInjusryBodyPartRepository,IRepository<IncidentTreatment> incidentTreatmentRepository,IRepository<InjuryNature> injuryNatureRepository,IRepository<IncidentInjury> incidentInjuryRepository,IRepository<IncidentHarm> incidentHarmRepository,IStoreProcedureRepository storeProcedureRepository,IRepository<EnvironmentCondition, int> lookup_incidentEnvironmentConditionRepository,IRepository<IncidentClassification, int> lookup_incidentClassificationRepository,IRepository<EventSubCategory, int> lookup_eventSubCategoryRepository,IRepository<Incident> incidentRepository, IIncidentsExcelExporter incidentsExcelExporter , IRepository<User, long> lookup_userRepository, IRepository<IncidentCategory, int> lookup_incidentCategoryRepository, IRepository<IncidentSubCategory, int> lookup_incidentSubCategoryRepository, IRepository<IncidentAnalysis, int> lookup_incidentAnalysisRepository, IRepository<IncidentTreatment, int> lookup_incidentTreatmentRepository, IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<IncidentUnsafeCondition, int> lookup_incidentUnsafeConditionRepository, IRepository<IncidentUnsafePeople, int> lookup_incidentUnsafePeopleRepository, IRepository<IncidentPrevention, int> lookup_incidentPreventionRepository, IRepository<LTDesignation> ltdesignationRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<InjuryClassification, int> lookup_injuryClassificationRepository, IRepository<BodyPart, int> lookup_bodyPartRepository) 
		  {
            _incidentVehicleRepository = incidentVehicleRepository;
            _incidentAssaultRepository = incidentAssaultRepository;
            _httpContextAccessor = httpContextAccessor;
            _unitOfWorkManager = unitOfWorkManager;
            _todoAssigneeRepository = todoAssigneeRepository;
            _possibleCauseRepository = possibleCauseRepository;
            _blobMethods = blobMethods;
            _projectRepository = projectRepository;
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
            _todolistRepository = todolistRepository;
            _ltdesignationRepository = ltdesignationRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _lookup_injuryClassificationRepository = lookup_injuryClassificationRepository;
            _lookup_bodyPartRepository = lookup_bodyPartRepository;

        }

        public async Task<PagedResultDto<GetIncidentForViewDto>> GetAll(GetAllIncidentsInput input)
         {
            if (await UserManager.IsInRoleAsync(await UserManager.FindByIdAsync(AbpSession.UserId.ToString()), "Admin"))
            {
                var filteredIncidents = _incidentRepository.GetAll()
                        .Include(e => e.AssigneeFk)
                        .Include(e => e.OrganizationUnitFk)
                        .Include(e => e.ReportedByFk)
                        .Include(e => e.EmployeeFk)
                        .Include(e => e.IncidentAnalysisFk)
                        .Include(e => e.IncidentTreatmentFk)
                        .Include(e => e.AssaultUserFk)
                        .Include(e => e.AssaultDepartmentFk)
                        .Include(e => e.IncidentUnsafeConditionFk)
                        .Include(e => e.IncidentUnsafePeopleFk)
                        .Include(e => e.IncidentPreventionFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter) || e.Site.Contains(input.Filter) || e.ObservationSituation.Contains(input.Filter) || e.ObservationInvolved.Contains(input.Filter) || e.ObservationLocation.Contains(input.Filter) || e.ObservationShift.Contains(input.Filter) || e.ObservationWintnessName.Contains(input.Filter) || e.Activities.Contains(input.Filter) || e.Equipment.Contains(input.Filter) || e.WhatHappend.Contains(input.Filter) || e.IncidentNotifiedName.Contains(input.Filter) || e.IncidentWitnessName.Contains(input.Filter) || e.PoliceDescription.Contains(input.Filter) || e.PossibleCause.Contains(input.Filter) || e.PossibleAction.Contains(input.Filter))
                        .WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
                        .WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
                        .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        .WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
                        .WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter), e => e.IncidentName == input.IncidentNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter), e => e.IncidentDescription == input.IncidentDescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameReportedbyFilter), e => e.NameReportedby == input.NameReportedbyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
                        .WhereIf(input.MinIncidentDateFilter != null, e => e.IncidentDate >= input.MinIncidentDateFilter)
                        .WhereIf(input.MaxIncidentDateFilter != null, e => e.IncidentDate <= input.MaxIncidentDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter), e => e.Shift == input.ShiftFilter)
                        .WhereIf(input.IsEmployeeFilter > -1, e => (input.IsEmployeeFilter == 1 && e.IsEmployee) || (input.IsEmployeeFilter == 0 && !e.IsEmployee))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter), e => e.EmployeeName == input.EmployeeNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DetailInformationFilter), e => e.DetailInformation == input.DetailInformationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SiteFilter), e => e.Site == input.SiteFilter)
                        .WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
                        .WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
                        .WhereIf(input.MinIsSafeFilter != null, e => e.IsSafe >= input.MinIsSafeFilter)
                        .WhereIf(input.MaxIsSafeFilter != null, e => e.IsSafe <= input.MaxIsSafeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationSituationFilter), e => e.ObservationSituation == input.ObservationSituationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationInvolvedFilter), e => e.ObservationInvolved == input.ObservationInvolvedFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationLocationFilter), e => e.ObservationLocation == input.ObservationLocationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationShiftFilter), e => e.ObservationShift == input.ObservationShiftFilter)
                        .WhereIf(input.MinObservationWitnessFilter != null, e => e.ObservationWitness >= input.MinObservationWitnessFilter)
                        .WhereIf(input.MaxObservationWitnessFilter != null, e => e.ObservationWitness <= input.MaxObservationWitnessFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationWintnessNameFilter), e => e.ObservationWintnessName == input.ObservationWintnessNameFilter)
                        .WhereIf(input.MinObservationNotificationFilter != null, e => e.ObservationNotification >= input.MinObservationNotificationFilter)
                        .WhereIf(input.MaxObservationNotificationFilter != null, e => e.ObservationNotification <= input.MaxObservationNotificationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ActivitiesFilter), e => e.Activities == input.ActivitiesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentFilter), e => e.Equipment == input.EquipmentFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.WhatHappendFilter), e => e.WhatHappend == input.WhatHappendFilter)
                        .WhereIf(input.MinEquipSpecifiedFilter != null, e => e.EquipSpecified >= input.MinEquipSpecifiedFilter)
                        .WhereIf(input.MaxEquipSpecifiedFilter != null, e => e.EquipSpecified <= input.MaxEquipSpecifiedFilter)
                        .WhereIf(input.MinEquipAvailableFilter != null, e => e.EquipAvailable >= input.MinEquipAvailableFilter)
                        .WhereIf(input.MaxEquipAvailableFilter != null, e => e.EquipAvailable <= input.MaxEquipAvailableFilter)
                        .WhereIf(input.MinEquipUsedFilter != null, e => e.EquipUsed >= input.MinEquipUsedFilter)
                        .WhereIf(input.MaxEquipUsedFilter != null, e => e.EquipUsed <= input.MaxEquipUsedFilter)
                        .WhereIf(input.MinIncidentNotifiedFilter != null, e => e.IncidentNotified >= input.MinIncidentNotifiedFilter)
                        .WhereIf(input.MaxIncidentNotifiedFilter != null, e => e.IncidentNotified <= input.MaxIncidentNotifiedFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNotifiedNameFilter), e => e.IncidentNotifiedName == input.IncidentNotifiedNameFilter)
                        .WhereIf(input.MinIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness >= input.MinIncidentAnyWitnessFilter)
                        .WhereIf(input.MaxIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness <= input.MaxIncidentAnyWitnessFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentWitnessNameFilter), e => e.IncidentWitnessName == input.IncidentWitnessNameFilter)
                        .WhereIf(input.MinWeatherConditionFilter != null, e => e.WeatherCondition >= input.MinWeatherConditionFilter)
                        .WhereIf(input.MaxWeatherConditionFilter != null, e => e.WeatherCondition <= input.MaxWeatherConditionFilter)
                        .WhereIf(input.MinPoliceCalledFilter != null, e => e.PoliceCalled >= input.MinPoliceCalledFilter)
                        .WhereIf(input.MaxPoliceCalledFilter != null, e => e.PoliceCalled <= input.MaxPoliceCalledFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PoliceDescriptionFilter), e => e.PoliceDescription == input.PoliceDescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PossibleCauseFilter), e => e.PossibleCause == input.PossibleCauseFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PossibleActionFilter), e => e.PossibleAction == input.PossibleActionFilter)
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
                    .OrderBy(input.Sorting ?? "id desc")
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

                              
                                join o14 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o14.Id into j14
                                from s14 in j14.DefaultIfEmpty()

                                join o15 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o15.Id into j15
                                from s15 in j15.DefaultIfEmpty()

                                let taskCount = _todolistRepository.GetAll().Where(c => !c.IsCompleted && c.Type == null && c.MasterRecordId == o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).Count()

                                select new GetIncidentForViewDto()
                                {
                                    Incident = new IncidentDto
                                    {
                                        AutoCode = o.AutoCode,
                                        IncidentCategoryId = o.IncidentCategoryId,
                                        IncidentSubCategoryId = o.IncidentSubCategoryId,
                                        Priority = o.Priority,
                                        Status = o.Status,
                                        OrganizationUnitId = o.OrganizationUnitId,
                                        DueDate = o.DueDate,
                                        IncidentName = o.IncidentName,
                                        IncidentDescription = o.IncidentDescription,
                                        NameReportedby = o.NameReportedby,
                                        Location = o.Location,
                                        IsSubmit = o.IsSubmit,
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
                                        Reportable = o.Reportable,
                                        CreationTime = o.CreationTime,
                                        CreatorUserId = o.CreatorUserId

                                    },
                                    UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                    IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString(),
                                    IncidentSubCategoryName = s3 == null || s3.SubCategory == null ? "" : s3.SubCategory.ToString(),
                                    UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                                    UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                                    IncidentAnalysisName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                                    IncidentTreatmentName = s7 == null || s7.Name == null ? "" : s7.Name.ToString(),
                                    UserName4 = s15 == null || s15.FullName == null ? "" : s15.FullName.ToString(),
                                    OrganizationUnitDisplayName = s14 == null || s14.DisplayName == null ? "" : s14.DisplayName.ToString(),
                                    IncidentUnsafeConditionName = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                                    IncidentUnsafePeopleName = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                                    IncidentPreventionName = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                                    IsReviewer = IsReviewer(),
                                    TaskCount = taskCount
                                };

                var totalCount = await filteredIncidents.CountAsync();

                return new PagedResultDto<GetIncidentForViewDto>(
                    totalCount,
                    await incidents.ToListAsync()
                );
            }
            else
            {
                var claims = _httpContextAccessor.HttpContext.User.Claims;

                // Extract claims for Application_OrganizationUnits (array of numbers)
                var organizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                var parentOrganizationUnitsClaims = claims
                    .Where(c => c.Type == "Application_ParentOrganizationUnits")
                    .Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value))
                    .SelectMany(c => c);
                organizationUnitsClaims.Concat(parentOrganizationUnitsClaims).ToList();
                var parentOrganizationUnitClaims = claims
                   .Where(c => c.Type == "Application_UserParentOrganizationUnit")
                   .Select(c => Convert.ToInt64(c.Value));
                organizationUnitsClaims.Concat(parentOrganizationUnitClaims).ToList();


                // Extract claim for Application_OrganizationUnit (single number)
                var singleUnitClaims = claims
                    .Where(c => c.Type == "Application_OrganizationUnit")
                    .Select(c => Convert.ToInt64(c.Value));

                // Combine both lists
                var organizationUnitIds = organizationUnitsClaims.Concat(singleUnitClaims).ToList();


                //  var organizationUnitIds = _httpContextAccessor.HttpContext.User.Claims
                //.Where(c => c.Type == "Application_OrganizationUnits" && c.Type == "Application_OrganizationUnit").Select(c => JsonConvert.DeserializeObject<IEnumerable<long>>(c.Value)).FirstOrDefault().ToList();

                var filteredIncidents = _incidentRepository.GetAll()
         .Include(e => e.AssigneeFk)
         .Include(e => e.OrganizationUnitFk)
         .Include(e => e.ReportedByFk)
         .Include(e => e.EmployeeFk)
         .Include(e => e.IncidentAnalysisFk)
         .Include(e => e.IncidentTreatmentFk)
         .Include(e => e.AssaultUserFk)
         .Include(e => e.AssaultDepartmentFk)
         .Include(e => e.IncidentUnsafeConditionFk)
         .Include(e => e.IncidentUnsafePeopleFk)
         .Include(e => e.IncidentPreventionFk)
         .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter) || e.Site.Contains(input.Filter) || e.ObservationSituation.Contains(input.Filter) || e.ObservationInvolved.Contains(input.Filter) || e.ObservationLocation.Contains(input.Filter) || e.ObservationShift.Contains(input.Filter) || e.ObservationWintnessName.Contains(input.Filter) || e.Activities.Contains(input.Filter) || e.Equipment.Contains(input.Filter) || e.WhatHappend.Contains(input.Filter) || e.IncidentNotifiedName.Contains(input.Filter) || e.IncidentWitnessName.Contains(input.Filter) || e.PoliceDescription.Contains(input.Filter) || e.PossibleCause.Contains(input.Filter) || e.PossibleAction.Contains(input.Filter))
         .WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
         .WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
         .WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
         .WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
         .WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
         .WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter), e => e.IncidentName == input.IncidentNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter), e => e.IncidentDescription == input.IncidentDescriptionFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.NameReportedbyFilter), e => e.NameReportedby == input.NameReportedbyFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
         .WhereIf(input.MinIncidentDateFilter != null, e => e.IncidentDate >= input.MinIncidentDateFilter)
         .WhereIf(input.MaxIncidentDateFilter != null, e => e.IncidentDate <= input.MaxIncidentDateFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter), e => e.Shift == input.ShiftFilter)
         .WhereIf(input.IsEmployeeFilter > -1, e => (input.IsEmployeeFilter == 1 && e.IsEmployee) || (input.IsEmployeeFilter == 0 && !e.IsEmployee))
         .WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter), e => e.EmployeeName == input.EmployeeNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.DetailInformationFilter), e => e.DetailInformation == input.DetailInformationFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.SiteFilter), e => e.Site == input.SiteFilter)
         .WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
         .WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
         .WhereIf(input.MinIsSafeFilter != null, e => e.IsSafe >= input.MinIsSafeFilter)
         .WhereIf(input.MaxIsSafeFilter != null, e => e.IsSafe <= input.MaxIsSafeFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationSituationFilter), e => e.ObservationSituation == input.ObservationSituationFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationInvolvedFilter), e => e.ObservationInvolved == input.ObservationInvolvedFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationLocationFilter), e => e.ObservationLocation == input.ObservationLocationFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationShiftFilter), e => e.ObservationShift == input.ObservationShiftFilter)
         .WhereIf(input.MinObservationWitnessFilter != null, e => e.ObservationWitness >= input.MinObservationWitnessFilter)
         .WhereIf(input.MaxObservationWitnessFilter != null, e => e.ObservationWitness <= input.MaxObservationWitnessFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ObservationWintnessNameFilter), e => e.ObservationWintnessName == input.ObservationWintnessNameFilter)
         .WhereIf(input.MinObservationNotificationFilter != null, e => e.ObservationNotification >= input.MinObservationNotificationFilter)
         .WhereIf(input.MaxObservationNotificationFilter != null, e => e.ObservationNotification <= input.MaxObservationNotificationFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.ActivitiesFilter), e => e.Activities == input.ActivitiesFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentFilter), e => e.Equipment == input.EquipmentFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.WhatHappendFilter), e => e.WhatHappend == input.WhatHappendFilter)
         .WhereIf(input.MinEquipSpecifiedFilter != null, e => e.EquipSpecified >= input.MinEquipSpecifiedFilter)
         .WhereIf(input.MaxEquipSpecifiedFilter != null, e => e.EquipSpecified <= input.MaxEquipSpecifiedFilter)
         .WhereIf(input.MinEquipAvailableFilter != null, e => e.EquipAvailable >= input.MinEquipAvailableFilter)
         .WhereIf(input.MaxEquipAvailableFilter != null, e => e.EquipAvailable <= input.MaxEquipAvailableFilter)
         .WhereIf(input.MinEquipUsedFilter != null, e => e.EquipUsed >= input.MinEquipUsedFilter)
         .WhereIf(input.MaxEquipUsedFilter != null, e => e.EquipUsed <= input.MaxEquipUsedFilter)
         .WhereIf(input.MinIncidentNotifiedFilter != null, e => e.IncidentNotified >= input.MinIncidentNotifiedFilter)
         .WhereIf(input.MaxIncidentNotifiedFilter != null, e => e.IncidentNotified <= input.MaxIncidentNotifiedFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNotifiedNameFilter), e => e.IncidentNotifiedName == input.IncidentNotifiedNameFilter)
         .WhereIf(input.MinIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness >= input.MinIncidentAnyWitnessFilter)
         .WhereIf(input.MaxIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness <= input.MaxIncidentAnyWitnessFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentWitnessNameFilter), e => e.IncidentWitnessName == input.IncidentWitnessNameFilter)
         .WhereIf(input.MinWeatherConditionFilter != null, e => e.WeatherCondition >= input.MinWeatherConditionFilter)
         .WhereIf(input.MaxWeatherConditionFilter != null, e => e.WeatherCondition <= input.MaxWeatherConditionFilter)
         .WhereIf(input.MinPoliceCalledFilter != null, e => e.PoliceCalled >= input.MinPoliceCalledFilter)
         .WhereIf(input.MaxPoliceCalledFilter != null, e => e.PoliceCalled <= input.MaxPoliceCalledFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.PoliceDescriptionFilter), e => e.PoliceDescription == input.PoliceDescriptionFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.PossibleCauseFilter), e => e.PossibleCause == input.PossibleCauseFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.PossibleActionFilter), e => e.PossibleAction == input.PossibleActionFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReportedByFk != null && e.ReportedByFk.Name == input.UserName2Filter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.EmployeeFk != null && e.EmployeeFk.Name == input.UserName3Filter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentAnalysisNameFilter), e => e.IncidentAnalysisFk != null && e.IncidentAnalysisFk.Name == input.IncidentAnalysisNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.AssaultUserFk != null && e.AssaultUserFk.Name == input.UserName4Filter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.AssaultDepartmentFk != null && e.AssaultDepartmentFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafeConditionNameFilter), e => e.IncidentUnsafeConditionFk != null && e.IncidentUnsafeConditionFk.Name == input.IncidentUnsafeConditionNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafePeopleNameFilter), e => e.IncidentUnsafePeopleFk != null && e.IncidentUnsafePeopleFk.Name == input.IncidentUnsafePeopleNameFilter)
         .WhereIf(!string.IsNullOrWhiteSpace(input.IncidentPreventionNameFilter), e => e.IncidentPreventionFk != null && e.IncidentPreventionFk.Name == input.IncidentPreventionNameFilter)
         .Where(c => organizationUnitIds.Contains((long)c.OrganizationUnitId));


                var pagedAndFilteredIncidents = filteredIncidents
                    .OrderBy(input.Sorting ?? "id desc")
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

                                join o14 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o14.Id into j14
                                from s14 in j14.DefaultIfEmpty()

                                join o15 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o15.Id into j15
                                from s15 in j15.DefaultIfEmpty()

                                let taskCount = _todolistRepository.GetAll().Where(c => !c.IsCompleted && c.Type == null && c.MasterRecordId == o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).Count()

                                select new GetIncidentForViewDto()
                                {
                                    Incident = new IncidentDto
                                    {
                                        AutoCode = o.AutoCode,
                                        IncidentCategoryId = o.IncidentCategoryId,
                                        IncidentSubCategoryId = o.IncidentSubCategoryId,
                                        Priority = o.Priority,
                                        Status = o.Status,
                                        OrganizationUnitId = o.OrganizationUnitId,
                                        DueDate = o.DueDate,
                                        IncidentName = o.IncidentName,
                                        IncidentDescription = o.IncidentDescription,
                                        NameReportedby = o.NameReportedby,
                                        Location = o.Location,
                                        IsSubmit = o.IsSubmit,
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
                                        Reportable = s13.Reportable,
                                        CreationTime = o.CreationTime,
                                        CreatorUserId = o.CreatorUserId

                                    },
                                    UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                    IncidentCategoryCategoryName = s2 == null || s2.CategoryName == null ? "" : s2.CategoryName.ToString(),
                                    IncidentSubCategoryName = s3 == null || s3.SubCategory == null ? "" : s3.SubCategory.ToString(),
                                    UserName2 = s4 == null || s4.Name == null ? "" : s4.Name.ToString(),
                                    UserName3 = s5 == null || s5.Name == null ? "" : s5.Name.ToString(),
                                    IncidentAnalysisName = s6 == null || s6.Name == null ? "" : s6.Name.ToString(),
                                    IncidentTreatmentName = s7 == null || s7.Name == null ? "" : s7.Name.ToString(),
                                    UserName4 = s15 == null || s15.FullName == null ? "" : s15.FullName.ToString(),
                                    OrganizationUnitDisplayName = s14 == null || s14.DisplayName == null ? "" : s14.DisplayName.ToString(),
                                    IncidentUnsafeConditionName = s10 == null || s10.Name == null ? "" : s10.Name.ToString(),
                                    IncidentUnsafePeopleName = s11 == null || s11.Name == null ? "" : s11.Name.ToString(),
                                    IncidentPreventionName = s12 == null || s12.Name == null ? "" : s12.Name.ToString(),
                                    IsReviewer = IsReviewer(),
                                    TaskCount = taskCount
                                };

                var totalCount = await filteredIncidents.CountAsync();

                return new PagedResultDto<GetIncidentForViewDto>(
                    totalCount,
                    await incidents.ToListAsync()
                );
            }
         }
		 
        public bool IsReviewer()
        {
            var Reviewer = Task.Run(async () => await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer)).Result;
            if (Reviewer == null)
                return false;
            else
                return Reviewer.Any(user => user.Id == AbpSession.UserId);


        }

        public async Task<List<IncidentReportViewModel>> GetIncidentReport(int id)
        {
            var filteredIncidents = _incidentRepository.GetAll()
                        .Include(e => e.AssigneeFk)

                        .Include(e => e.ReportedByFk)
                        .Include(e => e.EmployeeFk)
                        .Include(e => e.IncidentAnalysisFk)
                        .Include(e => e.IncidentTreatmentFk)
                        .Include(e => e.AssaultUserFk)
                        .Include(e => e.AssaultDepartmentFk)
                        .Include(e => e.IncidentUnsafeConditionFk)
                        .Include(e => e.IncidentUnsafePeopleFk)
                        .Include(e => e.IncidentPreventionFk);
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.IncidentName.Contains(input.Filter) || e.IncidentDescription.Contains(input.Filter) || e.NameReportedby.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Shift.Contains(input.Filter) || e.EmployeeName.Contains(input.Filter) || e.DetailInformation.Contains(input.Filter) || e.Site.Contains(input.Filter) || e.ObservationSituation.Contains(input.Filter) || e.ObservationInvolved.Contains(input.Filter) || e.ObservationLocation.Contains(input.Filter) || e.ObservationShift.Contains(input.Filter) || e.ObservationWintnessName.Contains(input.Filter) || e.Activities.Contains(input.Filter) || e.Equipment.Contains(input.Filter) || e.WhatHappend.Contains(input.Filter) || e.IncidentNotifiedName.Contains(input.Filter) || e.IncidentWitnessName.Contains(input.Filter) || e.PoliceDescription.Contains(input.Filter) || e.PossibleCause.Contains(input.Filter) || e.PossibleAction.Contains(input.Filter))
                        //.WhereIf(input.MinPriorityFilter != null, e => e.Priority >= input.MinPriorityFilter)
                        //.WhereIf(input.MaxPriorityFilter != null, e => e.Priority <= input.MaxPriorityFilter)
                        //.WhereIf(input.MinStatusFilter != null, e => e.Status >= input.MinStatusFilter)
                        //.WhereIf(input.MaxStatusFilter != null, e => e.Status <= input.MaxStatusFilter)
                        //.WhereIf(input.MinDueDateFilter != null, e => e.DueDate >= input.MinDueDateFilter)
                        //.WhereIf(input.MaxDueDateFilter != null, e => e.DueDate <= input.MaxDueDateFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNameFilter), e => e.IncidentName == input.IncidentNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentDescriptionFilter), e => e.IncidentDescription == input.IncidentDescriptionFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.NameReportedbyFilter), e => e.NameReportedby == input.NameReportedbyFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
                        //.WhereIf(input.MinIncidentDateFilter != null, e => e.IncidentDate >= input.MinIncidentDateFilter)
                        //.WhereIf(input.MaxIncidentDateFilter != null, e => e.IncidentDate <= input.MaxIncidentDateFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ShiftFilter), e => e.Shift == input.ShiftFilter)
                        //.WhereIf(input.IsEmployeeFilter > -1, e => (input.IsEmployeeFilter == 1 && e.IsEmployee) || (input.IsEmployeeFilter == 0 && !e.IsEmployee))
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeNameFilter), e => e.EmployeeName == input.EmployeeNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.DetailInformationFilter), e => e.DetailInformation == input.DetailInformationFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.SiteFilter), e => e.Site == input.SiteFilter)
                        //.WhereIf(input.MinClassificationFilter != null, e => e.Classification >= input.MinClassificationFilter)
                        //.WhereIf(input.MaxClassificationFilter != null, e => e.Classification <= input.MaxClassificationFilter)
                        //.WhereIf(input.MinIsSafeFilter != null, e => e.IsSafe >= input.MinIsSafeFilter)
                        //.WhereIf(input.MaxIsSafeFilter != null, e => e.IsSafe <= input.MaxIsSafeFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationSituationFilter), e => e.ObservationSituation == input.ObservationSituationFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationInvolvedFilter), e => e.ObservationInvolved == input.ObservationInvolvedFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationLocationFilter), e => e.ObservationLocation == input.ObservationLocationFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationShiftFilter), e => e.ObservationShift == input.ObservationShiftFilter)
                        //.WhereIf(input.MinObservationWitnessFilter != null, e => e.ObservationWitness >= input.MinObservationWitnessFilter)
                        //.WhereIf(input.MaxObservationWitnessFilter != null, e => e.ObservationWitness <= input.MaxObservationWitnessFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ObservationWintnessNameFilter), e => e.ObservationWintnessName == input.ObservationWintnessNameFilter)
                        //.WhereIf(input.MinObservationNotificationFilter != null, e => e.ObservationNotification >= input.MinObservationNotificationFilter)
                        //.WhereIf(input.MaxObservationNotificationFilter != null, e => e.ObservationNotification <= input.MaxObservationNotificationFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.ActivitiesFilter), e => e.Activities == input.ActivitiesFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentFilter), e => e.Equipment == input.EquipmentFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.WhatHappendFilter), e => e.WhatHappend == input.WhatHappendFilter)
                        //.WhereIf(input.MinEquipSpecifiedFilter != null, e => e.EquipSpecified >= input.MinEquipSpecifiedFilter)
                        //.WhereIf(input.MaxEquipSpecifiedFilter != null, e => e.EquipSpecified <= input.MaxEquipSpecifiedFilter)
                        //.WhereIf(input.MinEquipAvailableFilter != null, e => e.EquipAvailable >= input.MinEquipAvailableFilter)
                        //.WhereIf(input.MaxEquipAvailableFilter != null, e => e.EquipAvailable <= input.MaxEquipAvailableFilter)
                        //.WhereIf(input.MinEquipUsedFilter != null, e => e.EquipUsed >= input.MinEquipUsedFilter)
                        //.WhereIf(input.MaxEquipUsedFilter != null, e => e.EquipUsed <= input.MaxEquipUsedFilter)
                        //.WhereIf(input.MinIncidentNotifiedFilter != null, e => e.IncidentNotified >= input.MinIncidentNotifiedFilter)
                        //.WhereIf(input.MaxIncidentNotifiedFilter != null, e => e.IncidentNotified <= input.MaxIncidentNotifiedFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentNotifiedNameFilter), e => e.IncidentNotifiedName == input.IncidentNotifiedNameFilter)
                        //.WhereIf(input.MinIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness >= input.MinIncidentAnyWitnessFilter)
                        //.WhereIf(input.MaxIncidentAnyWitnessFilter != null, e => e.IncidentAnyWitness <= input.MaxIncidentAnyWitnessFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentWitnessNameFilter), e => e.IncidentWitnessName == input.IncidentWitnessNameFilter)
                        //.WhereIf(input.MinWeatherConditionFilter != null, e => e.WeatherCondition >= input.MinWeatherConditionFilter)
                        //.WhereIf(input.MaxWeatherConditionFilter != null, e => e.WeatherCondition <= input.MaxWeatherConditionFilter)
                        //.WhereIf(input.MinPoliceCalledFilter != null, e => e.PoliceCalled >= input.MinPoliceCalledFilter)
                        //.WhereIf(input.MaxPoliceCalledFilter != null, e => e.PoliceCalled <= input.MaxPoliceCalledFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.PoliceDescriptionFilter), e => e.PoliceDescription == input.PoliceDescriptionFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.PossibleCauseFilter), e => e.PossibleCause == input.PossibleCauseFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.PossibleActionFilter), e => e.PossibleAction == input.PossibleActionFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.AssigneeFk != null && e.AssigneeFk.Name == input.UserNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.ReportedByFk != null && e.ReportedByFk.Name == input.UserName2Filter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName3Filter), e => e.EmployeeFk != null && e.EmployeeFk.Name == input.UserName3Filter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentAnalysisNameFilter), e => e.IncidentAnalysisFk != null && e.IncidentAnalysisFk.Name == input.IncidentAnalysisNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentTreatmentNameFilter), e => e.IncidentTreatmentFk != null && e.IncidentTreatmentFk.Name == input.IncidentTreatmentNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.UserName4Filter), e => e.AssaultUserFk != null && e.AssaultUserFk.Name == input.UserName4Filter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.OrganizationUnitDisplayNameFilter), e => e.AssaultDepartmentFk != null && e.AssaultDepartmentFk.DisplayName == input.OrganizationUnitDisplayNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafeConditionNameFilter), e => e.IncidentUnsafeConditionFk != null && e.IncidentUnsafeConditionFk.Name == input.IncidentUnsafeConditionNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentUnsafePeopleNameFilter), e => e.IncidentUnsafePeopleFk != null && e.IncidentUnsafePeopleFk.Name == input.IncidentUnsafePeopleNameFilter)
                        //.WhereIf(!string.IsNullOrWhiteSpace(input.IncidentPreventionNameFilter), e => e.IncidentPreventionFk != null && e.IncidentPreventionFk.Name == input.IncidentPreventionNameFilter);

          

            var incidents = (from o in filteredIncidents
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


                            join o14 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o14.Id into j14
                            from s14 in j14.DefaultIfEmpty()

                            join o15 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o15.Id into j15
                            from s15 in j15.DefaultIfEmpty()
                             select new
                             {
                                 o,
                                 s1,
                                 s2,
                                 s3,
                                 s4,
                                 s5,
                                 s6,
                                 s7,
                                 s8,
                                 s9,
                                 s10,
                                 s11,
                                 s12,
                                 s14,
                                 s15,
                             }).ToList();

            var incidentReportViewModels = new List<IncidentReportViewModel>(); 
            foreach (var x in incidents)
            {
                var incidentReport = new IncidentReportViewModel
                {
                    Incident = new IncidentDto { AutoCode = x.o.AutoCode, IncidentCategoryId = x.o.IncidentCategoryId, Category = x.o.IncidentCategoryId == 1 ? "Accident" : x.o.IncidentCategoryId == 2 ? "Near Miss" : "Observation", IncidentSubCategoryId = x.o.IncidentSubCategoryId, Priority = x.o.Priority, Status = x.o.Status, OrganizationUnitId = x.o.OrganizationUnitId, DueDate = x.o.DueDate, IncidentName = x.o.IncidentName, IncidentDescription = x.o.IncidentDescription, NameReportedby = x.o.NameReportedby, Location = x.o.Location, IsSubmit = x.o.IsSubmit, Latitude = x.o.Latitude, Longitude = x.o.Longitude, IncidentDate = x.o.IncidentDate, Shift = x.o.Shift, IsEmployee = x.o.IsEmployee, EmployeeName = x.o.EmployeeName, DetailInformation = x.o.DetailInformation, Site = x.o.Site, Classification = x.o.Classification, IsSafe = x.o.IsSafe, ObservationSituation = x.o.ObservationSituation, ObservationInvolved = x.o.ObservationInvolved, ObservationLocation = x.o.ObservationLocation, ObservationShift = x.o.ObservationShift, ObservationWitness = x.o.ObservationWitness, ObservationWintnessName = x.o.ObservationWintnessName, ObservationNotification = x.o.ObservationNotification, Activities = x.o.Activities, Equipment = x.o.Equipment, WhatHappend = x.o.WhatHappend, EquipSpecified = x.o.EquipSpecified, EquipAvailable = x.o.EquipAvailable, EquipUsed = x.o.EquipUsed, IncidentNotified = x.o.IncidentNotified, IncidentNotifiedName = x.o.IncidentNotifiedName, IncidentAnyWitness = x.o.IncidentAnyWitness, IncidentWitnessName = x.o.IncidentWitnessName, WeatherCondition = x.o.WeatherCondition, PoliceCalled = x.o.PoliceCalled, PoliceDescription = x.o.PoliceDescription, PossibleCause = x.o.PossibleCause, PossibleAction = x.o.PossibleAction, Id = x.o.Id, Reportable = x.o.Reportable, CreationTime = x.o.CreationTime, CreatorUserId = x.o.CreatorUserId },
                    UserName = x.s1?.Name ?? string.Empty,
                    IncidentCategoryCategoryName = x.s2?.CategoryName ?? string.Empty,
                    IncidentSubCategoryName = x.s3?.SubCategory ?? string.Empty,
                    UserName2 = x.s4?.Name ?? string.Empty,
                    UserName3 = x.s5?.Name ?? string.Empty,
                    IncidentAnalysisName = x.s6?.Name ?? string.Empty,
                    IncidentTreatmentName = x.s7?.Name ?? string.Empty,
                    UserName4 = x.s15?.FullName ?? string.Empty,
                    OrganizationUnitDisplayName = x.s14?.DisplayName ?? string.Empty,
                    IncidentUnsafeConditionName = x.s10?.Name ?? string.Empty,
                    IncidentUnsafePeopleName = x.s11?.Name ?? string.Empty,
                    IncidentPreventionName = x.s12?.Name ?? string.Empty,
                    TaskCount = _todolistRepository.GetAll().Count(c => !c.IsCompleted && c.Type == null && c.MasterRecordId == x.o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident),
                    MyFiles = await GetFilesInSubfolder("Incident/" + (x.o.IncidentCategoryId == 1 ? "Accident" : x.o.IncidentCategoryId == 2 ? "Near Miss" : "Observation") + "/" + x.o.AutoCode)  //.Count() == 0 ? await GetFilesInSubfolder("Incident/" + (x.o.IncidentCategoryId == 1 ? "Accident" : x.o.IncidentCategoryId == 2 ? "Near Miss" : "Observation") + "/" + x.o.AutoCode) : await GetFilesInSubfolder(x.s14?.DisplayName + "/Incident/" + (x.o.IncidentCategoryId == 1 ? "Accident" : x.o.IncidentCategoryId == 2 ? "Near Miss" : "Observation") + "/" + x.o.AutoCode)

                }; incidentReportViewModels.Add(incidentReport);
            }
            return incidentReportViewModels;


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
            var incidenttask = await _todolistRepository.GetAll().Include(c=>c.TodoAssignees)
                .Where(c => c.Type==null && c.MasterRecordId == input.Id && c.ModuleId==(int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).ToListAsync();
            string category;
            List<User> Involved = new List<User>();

            List<DocumentManagementUserLookupTableDto> approver = await GetSelectedUserForDM(input.Id) ?? new List<DocumentManagementUserLookupTableDto>();
            
            var output = new GetIncidentForEditOutput { Incident = ObjectMapper.Map<CreateOrEditIncidentDto>(incident)};

            if (incident.IncidentCategoryId == 1)
            {
                category = "Accident";
               
            }
            else if (incident.IncidentCategoryId == 2)
            {
                category = "Near Miss";
              
            }
            else
            {
                category = "Observation";
              
            }
            //string Department=string.Empty;
            //if (output.Incident.OrganizationUnitId != null)
            //{
            //    var _lookupOU = await _organizationUnitRepository.FirstOrDefaultAsync((int)output.Incident.OrganizationUnitId);
            //    Department = _lookupOU?.DisplayName?.ToString();
            //}
            output.MyFiles = await GetFilesInSubfolder("Incident/" + category + "/" + incident.AutoCode);
            output.Incident.IsTask= (incidenttask.All(c=>c.IsCompleted) ? true: false);
            output.Incident.TaskCount = (incidenttask.Count > 0 ? true : false);

            output.Approver = approver;
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.CreatorUserId);
                Involved.Add(_lookupUser);
            var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer);
            if (data.Count > 0)
                Involved.AddRange(data);
            if (incidenttask.Count > 0)
            {
                var assignees= incidenttask.SelectMany(c => c.TodoAssignees);
              var taskUser= (from iu in assignees
                join u in _lookup_userRepository.GetAll() on iu.UserId equals u.Id
                select u).ToList();
                Involved.AddRange(taskUser);

            }
            output.Involved = ObjectMapper.Map<List<UserEditDto>>(Involved.Distinct().ToList());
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
            if (output.Incident.InvestigationRequired!=null && output.Incident.InvestigationRequired==1)
            {
                output.PeopleEvidence = new List<PeopleEvidence>();
                if (incident.PeopleEvidence == null)
                {
                    var _incidentInjury = _incidentInjuryRepository.GetAll().Where(c => c.IncidentId == (int)output.Incident.Id);
                    if (_incidentInjury != null && _incidentInjury.Count() > 0)
                    {
                        var injuredName = _incidentInjury.Select(c => c.EmployeeName).ToList();
                        foreach (var name in injuredName)
                        {
                            output.PeopleEvidence.Add(new PeopleEvidence { Name = name, Statement = "" });
                        }
                    }
                    if (incident.IncidentWitnessName != null)
                    {
                        var witness = incident.IncidentWitnessName.Split(",");
                        foreach (var name in witness)
                        {
                            output.PeopleEvidence.Add(new PeopleEvidence { Name = name, Statement = "" });
                        }
                    }
                }
                else
                {
                    output.PeopleEvidence = JsonConvert.DeserializeObject<List<PeopleEvidence>>(incident.PeopleEvidence);
                }
            }



            return output;
         }


      

        public async Task<List<IncidentFileDto>> GetIncidentFiles(int? id)
        {
            string category;

            List<IncidentFileDto> Files = new List<IncidentFileDto>();
            var incident = await _incidentRepository.FirstOrDefaultAsync((int)id);
            if (incident.IncidentCategoryId == 1)
            {
                category = "Accident";

            }
            else if (incident.IncidentCategoryId == 2)
            {
                category = "Near Miss";

            }
            else
            {
                category = "Observation";

            }
            //string Department = string.Empty;
            //if (incident.OrganizationUnitId != null)
            //{
            //    var _lookupOU = await _organizationUnitRepository.FirstOrDefaultAsync((int)incident.OrganizationUnitId);
            //    Department = _lookupOU?.DisplayName?.ToString();
            //}
           
            Files = await GetFilesInSubfolder("Incident/" + category + "/" + incident.AutoCode);
            return Files.ToList();
        }

        public async Task<List<UserEditDto>> GetIncidentUsers(int? id)
        {
            List<UserEditDto> Involved= new List<UserEditDto>();
            var incident = await _incidentRepository.FirstOrDefaultAsync((int)id);
            var incidenttask = await _todolistRepository.GetAll().Include(c => c.TodoAssignees)
             .Where(c => c.Type == null && c.MasterRecordId == id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).ToListAsync();

            var _lookupUser = ObjectMapper.Map<UserEditDto>(await _lookup_userRepository.FirstOrDefaultAsync((long)incident.CreatorUserId));
            Involved.Add(_lookupUser);
            var data = ObjectMapper.Map<List<UserEditDto>>(await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer));
            if (data.Count > 0)
                Involved.AddRange(data);
            if (incidenttask.Count > 0)
            {
                var assignees = incidenttask.SelectMany(c => c.TodoAssignees);
                var taskUser = ObjectMapper.Map<List<UserEditDto>>((from iu in assignees
                                join u in _lookup_userRepository.GetAll() on iu.UserId equals u.Id
                                select u).ToList());
                Involved.AddRange(taskUser);

            }
            return Involved.Distinct().ToList();
        }

        public async Task<bool> ShowHideClosure(int? id)
        {
            var incident = await _incidentRepository.FirstOrDefaultAsync((int)id);
            if (incident.Status == 3)
            {
                incident.Status = 2;

            }
            else
            {
                incident.Status = 3;
            }
            await _incidentRepository.UpdateAsync(incident);
            //    using (var unitOfWork = _unitOfWorkManager.Begin())
            //    {
            var incidenttask = await _todolistRepository.GetAll().Include(c => c.TodoAssignees)
                   .Where(c => c.Type == null && c.MasterRecordId == id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).ToListAsync();
            var showHide = (incidenttask.All(c => c.IsCompleted) ? true : false);
            if (showHide)
            {
                var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer);
                foreach (var itm in data)
                {
                    var user = await UserManager.GetUserByIdAsync(itm.Id);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                  //  await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "Incident's invesgation and Root cause is completed with Id" + incident.AutoCode + "", NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("IncidentsinvesgationandRootcauseiscompletedwithId{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", incident.AutoCode } }, Abp.Notifications.NotificationSeverity.Info);

                }
            }
            //      unitOfWork.Complete();
            return showHide;
          //  }

            
        }

        public async Task<object> CreateOrEdit(CreateOrEditIncidentDto1 input)
         {
			if (input.Id == null){
				return await Create(input);
			}
			else{
				return await Update(input);
			}

		}

		[AbpAuthorize(AppPermissions.Pages_Incidents_Create)]
		 protected virtual async Task<object> Create(CreateOrEditIncidentDto1 input)
         {
            var incident = ObjectMapper.Map<Incident>(input);
            if (input.UnsafeWorkplaces != null)
            {
                incident.UnsafeWorkplaceData = string.Join(",", input.UnsafeWorkplaces);

            }
            if (input.IncidentNotifiedNameList != null)
            {
                incident.IncidentNotifiedName = string.Join(",", input.IncidentNotifiedNameList);

            }
            if (input.IncidentWitnessNameList != null)
            {
                incident.IncidentWitnessName = string.Join(",", input.IncidentWitnessNameList);

            }
            if (input.ObservationInvolvedList != null)
            {
                incident.ObservationInvolved = string.Join(",", input.ObservationInvolvedList);

            }
            if (input.ObservationWintnessList != null)
            {
                incident.ObservationWintnessName = string.Join(",", input.ObservationWintnessList);

            }
            if (input.ObservationCommunicatedToList != null)
            {
                incident.ObservationCommunicatedTo = string.Join(",", input.ObservationCommunicatedToList);

            }
            if (input.UnsafePractices != null)
            {
                incident.UnsafePracticeData = string.Join(",", input.UnsafePractices);

            }
            if (input.Prevention != null)
            {
                incident.PreventionData = string.Join(",", input.Prevention);

            }
            if (input.Incidentharm != null)
            {
                incident.IncidentHarmData = string.Join(",", input.Incidentharm);

            }
            if (input.IncidentCollaborations != null)
            {
                incident.IncidentCollaborationData = string.Join(",", input.IncidentCollaborations);

            }

            if (AbpSession.TenantId != null)
			{
				incident.TenantId = (int?) AbpSession.TenantId;
			}
            if(input.IsSubmit)
            {
                incident.Status = 2;
              
            }

            var id = await _incidentRepository.InsertAndGetIdAsync(incident);
            if (input.IsSubmit)
            {
                var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer);
                foreach (var itm in data)
                {
                    
                    var user = await UserManager.GetUserByIdAsync(itm.Id);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                 //   await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "An incident is reported with Id" + incident.AutoCode, NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(usermain.ToUserIdentifier(), new LocalizableString("AnincidentisreportedwithId{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", incident.AutoCode } }, Abp.Notifications.NotificationSeverity.Info);

                }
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



            if (input.Repeated != null)
			{
                foreach (var itm in input.Repeated)
                {
                    if (itm.IsInternal != null)
                    { 
                    var incidentInjury = ObjectMapper.Map<IncidentInjury>(itm);

                    incidentInjury.IncidentId = id;
                    if (AbpSession.TenantId != null)
                    {
                        incidentInjury.TenantId = (int?)AbpSession.TenantId;
                    }
                        if (itm.injurypart != null)
                        {
                            incidentInjury.BodyPartData = string.Join(",", itm.injurypart);

                        }
                        if (itm.incidentTreatment != null)
                        {
                            incidentInjury.IncidentTreatmentData = string.Join(",", itm.incidentTreatment);

                        }
                        if (itm.injuryNature != null)
                        {
                            incidentInjury.InjuryNatureData = string.Join(",", itm.injuryNature);

                        }
                       

                        var Id = await _incidentInjuryRepository.InsertAndGetIdAsync(incidentInjury);

                       
                    }
				}
			}

            if (input.Repeated1 != null)
            {
                foreach (var itm in input.Repeated1)
                {
                
                        var incidentAssault = ObjectMapper.Map<IncidentAssault>(itm);

                        incidentAssault.IncidentId = id;
                        if (AbpSession.TenantId != null)
                        {
                            incidentAssault.TenantId = (int?)AbpSession.TenantId;
                        }
                        var Id = await _incidentAssaultRepository.InsertAndGetIdAsync(incidentAssault);

                    
                  
                }
            }

            if (input.Repeated2 != null)
            {
                foreach (var itm in input.Repeated2)
                {
                  
                        var incidentVehicle = ObjectMapper.Map<IncidentVehicle>(itm);

                    incidentVehicle.IncidentId = id;
                        if (AbpSession.TenantId != null)
                        {
                        incidentVehicle.TenantId = (int?)AbpSession.TenantId;
                        }
                        var Id = await _incidentVehicleRepository.InsertAndGetIdAsync(incidentVehicle);


                    
                }
            }

            return incident;

		}

		[AbpAuthorize(AppPermissions.Pages_Incidents_Edit)]
		 protected virtual async Task<object> Update(CreateOrEditIncidentDto1 input)
         {
            var incident = await _incidentRepository.FirstOrDefaultAsync((int)input.Id);
            if (input.UnsafeWorkplaces != null)
            {
                input.UnsafeWorkplaceData = string.Join(",", input.UnsafeWorkplaces);

            }
            if (input.IncidentNotifiedNameList != null)
            {
                input.IncidentNotifiedName = string.Join(",", input.IncidentNotifiedNameList);

            }
            if (input.IncidentWitnessNameList != null)
            {
                input.IncidentWitnessName = string.Join(",", input.IncidentWitnessNameList);

            }
            if (input.WhoNoifiedList != null)
            {
                input.WhoNoified = string.Join(",", input.WhoNoifiedList);

            }
            if (input.ObservationInvolvedList != null)
            {
                input.ObservationInvolved = string.Join(",", input.ObservationInvolvedList);

            }
            if (input.ObservationWintnessList != null)
            {
                input.ObservationWintnessName = string.Join(",", input.ObservationWintnessList);

            }
            if (input.UnsafePractices != null)
            {
                input.UnsafePracticeData = string.Join(",", input.UnsafePractices);

            }
            if (input.Prevention != null)
            {
                input.PreventionData = string.Join(",", input.Prevention);

            }
            if (input.Incidentharm != null)
            {
                input.IncidentHarmData = string.Join(",", input.Incidentharm);

            }
            if (input.IncidentCollaborations != null)
            {
                input.IncidentCollaborationData = string.Join(",", input.IncidentCollaborations);

            }
            if (input.Repeated4 != null)
            {
                var repeaterValues = new List<PeopleEvidence>();
                foreach (var itm in input.Repeated4)
                {
                    var name = itm.Name; 
                    var statement = itm.Statement; 
                    repeaterValues.Add(new PeopleEvidence { Name = name, Statement = statement });

                }
                     input.PeopleEvidence= JsonConvert.SerializeObject(repeaterValues, Formatting.Indented);
            }
            if (input.IsSubmit && input.Status < 2)
            {
                input.Status = 2;
                var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer);
                foreach (var itm in data)
                {
                    var user = await UserManager.GetUserByIdAsync(itm.Id);
                    var usermain = await UserManager.GetUserByIdAsync(AbpSession.UserId.Value);
                 //   await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), "An incident is reported with Id" + incident.AutoCode, NotificationSeverity.Info);
                    await _appNotifier.SendMessageAsync(user.ToUserIdentifier(), new LocalizableString("AnincidentisreportedwithId{0}", GRCConsts.LocalizationSourceName), new Dictionary<string, object> { { "0", incident.AutoCode } }, Abp.Notifications.NotificationSeverity.Info);

                }
            }
            if (input.InvestigationRequired != null && input.InvestigationRequired==1 && input.Status!=4)
            {
                input.Status = 3;

            }
            ObjectMapper.Map(input, incident);

            //if(input.IncidentResponce !=null)
            //{
            //  var response=  await _incidentResponceRepository.FirstOrDefaultAsync(c => c.IncidentId == input.Id);
            //    if(response==null)
            //    {
            //        var IncidentResponce = ObjectMapper.Map<IncidentResponce>(input.IncidentResponce);
            //        if (AbpSession.TenantId != null)
            //        {
            //            IncidentResponce.TenantId = (int?)AbpSession.TenantId;
            //        }
            //        await _incidentResponceRepository.InsertAsync(IncidentResponce);

            //    }
            //    else
            //    {
            //        ObjectMapper.Map(input.IncidentResponce, response);

            //    }

            //}

            if (input.Repeated != null)
            {
                await _incidentInjuryRepository.DeleteAsync(c => c.IncidentId == input.Id);

                foreach (var itm in input.Repeated)
                {
                    if (itm.IsInternal != null)
                    {
                        var incidentInjury = ObjectMapper.Map<IncidentInjury>(itm);

                        incidentInjury.IncidentId = input.Id;
                        if (AbpSession.TenantId != null)
                        {
                            incidentInjury.TenantId = (int?)AbpSession.TenantId;
                        }
                        if (itm.injurypart != null)
                        {
                            incidentInjury.BodyPartData = string.Join(",", itm.injurypart);

                        }
                        if (itm.incidentTreatment != null)
                        {
                            incidentInjury.IncidentTreatmentData = string.Join(",", itm.incidentTreatment);

                        }
                        if (itm.injuryNature != null)
                        {
                            incidentInjury.InjuryNatureData = string.Join(",", itm.injuryNature);

                        }


                        var Id = await _incidentInjuryRepository.InsertAndGetIdAsync(incidentInjury);


                    }
                }
            }

            if (input.Repeated1 != null)
            {
                await _incidentAssaultRepository.DeleteAsync(c => c.IncidentId == input.Id);

                foreach (var itm in input.Repeated1)
                {

                    var incidentAssault = ObjectMapper.Map<IncidentAssault>(itm);

                    incidentAssault.IncidentId = input.Id;
                    if (AbpSession.TenantId != null)
                    {
                        incidentAssault.TenantId = (int?)AbpSession.TenantId;
                    }
                    var Id = await _incidentAssaultRepository.InsertAndGetIdAsync(incidentAssault);



                }
            }

            if (input.Repeated2 != null)
            {
                await _incidentVehicleRepository.DeleteAsync(c => c.IncidentId == input.Id);

                foreach (var itm in input.Repeated2)
                {

                    var incidentVehicle = ObjectMapper.Map<IncidentVehicle>(itm);

                    incidentVehicle.IncidentId = input.Id;
                    if (AbpSession.TenantId != null)
                    {
                        incidentVehicle.TenantId = (int?)AbpSession.TenantId;
                    }
                    var Id = await _incidentVehicleRepository.InsertAndGetIdAsync(incidentVehicle);



                }
            }

            return incident;

		}
        public async Task<Tuple<Byte[], string>> DownloadDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DownloadToByteArray(container, url);


            return blob;
        }

        public async Task<bool> DeleteDocument(string url)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blob = await _blobMethods.DeleteBlob(container, url);


            return blob;
        }
        public async Task<int> MakeFolder(int? Id)
        {
            string[] array = { "Accident", "Observation", "Near Miss" };

            var projectChk = await _projectRepository.FirstOrDefaultAsync(c => c.Name == "Incident" && c.ParentId == Id);
            if (projectChk == null)
            {
                var project = new Project();
                project.Name = "Incident";
                project.ParentId = Id;
                project.Icon = "fas fa-folder text-warning";
                if (AbpSession.TenantId != null)
                {
                    project.TenantId = (int?)AbpSession.TenantId;
                }

                project.Code = await GetNextChildCodeAsync(project.ParentId);
                project.AccessType = 2;
                project.Type = 3;
                var Pid = await _projectRepository.InsertAndGetIdAsync(project);

                var project1 = new Project();
                project1.Name = "Accident";
                project1.Icon = "fas fa-folder text-warning";
                project1.ParentId = Pid;
                if (AbpSession.TenantId != null)
                {
                    project1.TenantId = (int?)AbpSession.TenantId;
                }

                project1.Code = await GetNextChildCodeAsync(project1.ParentId);
                project1.AccessType = 2;
                project1.Type = 3;
                await _projectRepository.InsertAsync(project1);
                await CurrentUnitOfWork.SaveChangesAsync();

                var project3 = new Project();
                project3.Name = "Observation";
                project3.Icon = "fas fa-folder text-warning";
                project3.ParentId = Pid;
                if (AbpSession.TenantId != null)
                {
                    project3.TenantId = (int?)AbpSession.TenantId;
                }

                project3.Code = await GetNextChildCodeAsync(project3.ParentId);
                project3.AccessType = 2;
                project3.Type = 3;
                await _projectRepository.InsertAsync(project3);
                await CurrentUnitOfWork.SaveChangesAsync();

                var project2 = new Project();
                project2.Name = "Near Miss";
                project2.Icon = "fas fa-folder text-warning";
                project2.ParentId = Pid;

                if (AbpSession.TenantId != null)
                {
                    project2.TenantId = (int?)AbpSession.TenantId;
                }

                project2.Code = await GetNextChildCodeAsync(project2.ParentId);
                project2.AccessType = 2;
                project2.Type = 3;
                await _projectRepository.InsertAsync(project2);
                return Pid;
            }
            else
            {
                return projectChk.Id;
            }
        }


        public async Task<string> UploadDocument(IFormFile files, string documentFolder)
        {
            var URL = "";

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            if (files.Length > 0)
            {
                //process file
                using (var ms = new MemoryStream())
                {
                    var FileName = files.FileName;
                    //take out the timestamp
                    //  var Timestamp = FindTextBetween(FileName, "[", "]");
                    //   FileName = FileName.Replace("[" + Timestamp + "]", "");

                    var FileNameWithoutExtension = Path.GetFileNameWithoutExtension(FileName);
                    var Extension = Path.GetExtension(FileName);
                    //put the timestamp back in
                    //   FileName = documentFolder + "/" + FileNameWithoutExtension + "[" + GetTimestamp() + "]" + Extension;

                    FileName = documentFolder + "/" + FileNameWithoutExtension + Extension;

                    var DisplayString = L("DocumentUploadedBy", UserManager.GetUserById((long)AbpSession.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));
                    var MediaType = files.ContentType;

                    files.CopyTo(ms);
                    var fileBytes = ms.ToArray();

                    // post to BlobStorage
                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", MediaType);
                    metaData.Add("TenantId", AbpSession.TenantId.ToString());
                    metaData.Add("UserId", AbpSession.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", documentFolder);

                    var blob = await _blobMethods.UploadFromByteArray(fileBytes, FileName, MediaType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(files.FileName);
                    URL = blob.Uri.ToString();
                }
            }
            return URL;
        }

        public async Task<List<IncidentFileDto>> GetFilesInSubfolder(string directoryName)
        {

            //https://developer.telerik.com/products/kendo-ui/file-uploads-azure-asp-angular/
            // Connect to Azure
            var container = await _blobMethods.SetUpContainer();

            var blobs = await _blobMethods.GetFilesInSubfolder(directoryName);
            var model = new List<IncidentFileDto>();

            foreach (IListBlobItem blobItem in blobs)
            {
                CloudBlockBlob blob = (CloudBlockBlob)blobItem;
                await blob.FetchAttributesAsync();
                var obj = new IncidentFileDto();

                obj.URL = blob.Uri.ToString();
                obj.FileName = Path.GetFileNameWithoutExtension(blob.Name);
                obj.FileExtension = Path.GetExtension(blob.Name);
                model.Add(obj);

            }

            return model;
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


			public async Task<List<IncidentUserLookupTableDto1>> GetAllUserForTableDropdown()
			{
				return await (from u in  _lookup_userRepository.GetAll()
						select new IncidentUserLookupTableDto1
                        {
							Id = u.FullName,
							Text = u.FullName
						}).ToListAsync();
			}
        public async Task UpdateFive(CreateOrEditIncidentDto input)
        {

            var correctiveAction = await _incidentRepository.FirstOrDefaultAsync((int)input.Id);
            correctiveAction.FiveId = input.FiveId;
            await _incidentRepository.UpdateAsync(correctiveAction);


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


        public async Task<List<DocumentManagementUserLookupTableDto>> GetSelectedUserForDM(int Id)
        {

            return (from u in _lookup_userRepository.GetAll()
                    join ta in _todoAssigneeRepository.GetAll() on u.Id equals ta.UserId into userAssignees
                    from ua in userAssignees.DefaultIfEmpty()
                    join oc in _todolistRepository.GetAll() on ua.TodolistId equals oc.Id into todoAssignees
                    from sub in todoAssignees.DefaultIfEmpty()
                    where u.Id == (ua == null ? 0 : ua.UserId)
                          && sub.MasterRecordId == Id
                          && sub.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident
                          && sub.Type==1
                    select new DocumentManagementUserLookupTableDto
                    {
                        Id = u.Id,
                        DisplayName = u.FullName,
                        Status = sub.Status,
                        Date = sub.CreationTime
                    }).ToList();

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
        public async Task<List<IncidentIncidentUnsafeConditionLookupTableDto>> GetAllIncidentPossibleCauseForTableDropdown()
        {
            return await _possibleCauseRepository.GetAll()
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

        public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
        {
            Project project = await GetLastChildOrNullAsync(parentId);
            if (project == null)
            {
                string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
                return Project.AppendCode(parentCode, Project.CreateCode(1));
            }

            return Project.CalculateNextCode(project.Code);
        }
        public virtual async Task<Project> GetLastChildOrNullAsync(int? parentId)
        {
            IOrderedQueryable<Project> queryable = from ou in _projectRepository.GetAll()
                                                   where ou.ParentId == parentId
                                                   orderby ou.Code descending
                                                   select ou;
            return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
        }

        public virtual async Task<string> GetCodeAsync(int id)
        {
            return (await _projectRepository.GetAsync(id)).Code;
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
        public async Task<List<IncidentReportViewModel>> GetIncidentByReport(int? id)
        {
            var filteredIncidents = _incidentRepository.GetAll()
                        .Include(e => e.AssigneeFk)
                        .Include(e => e.AssaultDepartmentFk)
                        .Include(e => e.ReportedByFk)
                        .Include(e => e.EmployeeFk)
                        .Include(e => e.IncidentAnalysisFk)
                        .Include(e => e.IncidentTreatmentFk)
                        .Include(e => e.IncidentUnsafeConditionFk)
                        .Include(e => e.IncidentUnsafePeopleFk)
                        .Include(e => e.IncidentPreventionFk);
          
            var incidents = (from o in filteredIncidents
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


                             join o14 in _lookup_organizationUnitRepository.GetAll() on o.OrganizationUnitId equals o14.Id into j14
                             from s14 in j14.DefaultIfEmpty()

                             join o15 in _lookup_userRepository.GetAll() on o.CreatorUserId equals o15.Id into j15
                             from s15 in j15.DefaultIfEmpty()
                             select new
                             {
                                 o,
                                 s1,
                                 s2,
                                 s3,
                                 s4,
                                 s5,
                                 s6,
                                 s7,
                                 s8,
                                 s9,
                                 s10,
                                 s11,
                                 s12,
                                 s14,
                                 s15,
                             }).ToList();

            var incidentReportViewModels = new List<IncidentReportViewModel>();
            foreach (var x in incidents)
            {
                var incidentReport = new IncidentReportViewModel
                {
                    Incident = new IncidentDto { AutoCode = x.o.AutoCode, IncidentCategoryId = x.o.IncidentCategoryId, Category = x.o.IncidentCategoryId == 1 ? "Accident" : x.o.IncidentCategoryId == 2 ? "Near Miss" : "Observation", IncidentSubCategoryId = x.o.IncidentSubCategoryId, Priority = x.o.Priority, Status = x.o.Status, OrganizationUnitId = x.o.OrganizationUnitId, DueDate = x.o.DueDate, IncidentName = x.o.IncidentName, IncidentDescription = x.o.IncidentDescription, NameReportedby = x.o.NameReportedby, Location = x.o.Location, IsSubmit = x.o.IsSubmit, Latitude = x.o.Latitude, Longitude = x.o.Longitude, IncidentDate = x.o.IncidentDate, Shift = x.o.Shift, IsEmployee = x.o.IsEmployee, EmployeeName = x.o.EmployeeName, DetailInformation = x.o.DetailInformation, Site = x.o.Site, Classification = x.o.Classification, IsSafe = x.o.IsSafe, ObservationSituation = x.o.ObservationSituation, ObservationInvolved = x.o.ObservationInvolved, ObservationLocation = x.o.ObservationLocation, ObservationShift = x.o.ObservationShift, ObservationWitness = x.o.ObservationWitness, ObservationWintnessName = x.o.ObservationWintnessName, ObservationNotification = x.o.ObservationNotification, Activities = x.o.Activities, Equipment = x.o.Equipment, WhatHappend = x.o.WhatHappend, EquipSpecified = x.o.EquipSpecified, EquipAvailable = x.o.EquipAvailable, EquipUsed = x.o.EquipUsed, IncidentNotified = x.o.IncidentNotified, IncidentNotifiedName = x.o.IncidentNotifiedName, IncidentAnyWitness = x.o.IncidentAnyWitness, IncidentWitnessName = x.o.IncidentWitnessName, WeatherCondition = x.o.WeatherCondition, PoliceCalled = x.o.PoliceCalled, PoliceDescription = x.o.PoliceDescription, PossibleCause = x.o.PossibleCause, PossibleAction = x.o.PossibleAction, Id = x.o.Id, Reportable = x.o.Reportable, CreationTime = x.o.CreationTime, CreatorUserId = x.o.CreatorUserId },
                    UserName = x.s1?.Name ?? string.Empty,
                    IncidentCategoryCategoryName = x.s2?.CategoryName ?? string.Empty,
                    IncidentSubCategoryName = x.s3?.SubCategory ?? string.Empty,
                    UserName2 = x.s4?.Name ?? string.Empty,
                    UserName3 = x.s5?.Name ?? string.Empty,
                    IncidentAnalysisName = x.s6?.Name ?? string.Empty,
                    IncidentTreatmentName = x.s7?.Name ?? string.Empty,
                    UserName4 = x.s15?.FullName ?? string.Empty,
                    OrganizationUnitDisplayName = x.s14?.DisplayName ?? string.Empty,
                    IncidentUnsafeConditionName = x.s10?.Name ?? string.Empty,
                    IncidentUnsafePeopleName = x.s11?.Name ?? string.Empty,
                    IncidentPreventionName = x.s12?.Name ?? string.Empty,
                    TaskCount = _todolistRepository.GetAll().Count(c => !c.IsCompleted && c.Type == null && c.MasterRecordId == x.o.Id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident),
                    MyFiles = await GetFilesInSubfolder("Incident/" + (x.o.IncidentCategoryId == 1 ? "Accident" : x.o.IncidentCategoryId == 2 ? "Near Miss" : "Observation") + "/" + x.o.AutoCode)

                }; incidentReportViewModels.Add(incidentReport);
            }
            return incidentReportViewModels;


        }

        public Task<IncidentGeneralInfoReport> generaInformationIncident(int? id)
        {
            throw new NotImplementedException();
        }
        //public async Task<IncidentReportViewDto> GetIncidentReportView(int id)
        //{
        //    var incident = await _incidentRepository.GetAsync(id);
        //    var incidentInjury =  _incidentInjuryRepository.GetAll().Where(x=>x.IncidentId==id).ToListAsync();


        //    var output = new IncidentReportViewDto { Incident = ObjectMapper.Map<IncidentDto>(incident) };
        //    var outputincidentInjury = new IncidentReportViewDto { IncidentInjury = ObjectMapper.Map<IncidentInjuryDto>(incidentInjury) };

        //    if (output.Incident.Assignee != null)
        //    {
        //        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.Assignee);
        //        output.UserName = _lookupUser?.Name?.ToString();
        //    }

        //    if (output.Incident.IncidentCategoryId != null)
        //    {
        //        if(output.Incident.IncidentCategoryId==1)
        //        {
        //            output.IncidentCategoryCategoryName = "Accident";
        //        }
        //        if (output.Incident.IncidentCategoryId == 2)
        //        {
        //            output.IncidentCategoryCategoryName = "Near Miss";
        //        }
        //        if (output.Incident.IncidentCategoryId == 3)
        //        {
        //            output.IncidentCategoryCategoryName = "Observation";
        //        }

        //        //var _lookupIncidentCategory = await _lookup_incidentCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentCategoryId);
        //        //output.IncidentCategoryCategoryName = _lookupIncidentCategory?.CategoryName?.ToString();
        //    }

        //    if (output.Incident.IncidentSubCategoryId != null)
        //    {
        //        output.IncidentSubCategoryName = _lookup_eventSubCategoryRepository.GetAll().Where(c => c.Id == output.Incident.IncidentSubCategoryId)
        //             .Select(x => x.SubCategory).FirstOrDefault();
        //        //var _lookupIncidentSubCategory = await _lookup_incidentSubCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentSubCategoryId);
        //        //output.IncidentSubCategoryName = _lookupIncidentSubCategory?.Name?.ToString();
        //    }
        //    if (output.Incident.Classification != null)
        //    {
        //        output.ClassificationName = _lookup_incidentClassificationRepository.GetAll().Where(c => c.Id == output.Incident.Classification)
        //             .Select(x => x.Name).FirstOrDefault();
        //        //var _lookupIncidentSubCategory = await _lookup_incidentSubCategoryRepository.FirstOrDefaultAsync((int)output.Incident.IncidentSubCategoryId);
        //        //output.IncidentSubCategoryName = _lookupIncidentSubCategory?.Name?.ToString();
        //    }

        //    if (output.Incident.ReportedById != null)
        //    {
        //        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.ReportedById);
        //        output.UserName2 = _lookupUser?.Name?.ToString();
        //    }
        //    if (output.Incident.EmployeeId != null)
        //    {
        //        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.EmployeeId);
        //        output.UserName3 = _lookupUser?.Name?.ToString();
        //    }

        //    if (output.Incident.IncidentAnalysisId != null)
        //    {
        //        var _lookupIncidentAnalysis = await _lookup_incidentAnalysisRepository.FirstOrDefaultAsync((int)output.Incident.IncidentAnalysisId);
        //        output.IncidentAnalysisName = _lookupIncidentAnalysis?.Name?.ToString();
        //    }

        //    if (output.Incident.IncidentTreatmentId != null)
        //    {
        //        var _lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.Incident.IncidentTreatmentId);
        //        output.IncidentTreatmentName = _lookupIncidentTreatment?.Name?.ToString();
        //    }

        //    if (output.Incident.AssaultUserId != null)
        //    {
        //        var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.AssaultUserId);
        //        output.UserName4 = _lookupUser?.Name?.ToString();
        //    }

        //    if (output.Incident.AssaultDepartmentId != null)
        //    {
        //        var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Incident.AssaultDepartmentId);
        //        output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
        //    }

        //    if (output.Incident.IncidentUnsafeConditionId != null)
        //    {
        //        var _lookupIncidentUnsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafeConditionId);
        //        output.IncidentUnsafeConditionName = _lookupIncidentUnsafeCondition?.Name?.ToString();
        //    }

        //    if (output.Incident.IncidentUnsafePeopleId != null)
        //    {
        //        var _lookupIncidentUnsafePeople = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafePeopleId);
        //        output.IncidentUnsafePeopleName = _lookupIncidentUnsafePeople?.Name?.ToString();
        //    }

        //    if (output.Incident.IncidentPreventionId != null)
        //    {
        //        var _lookupIncidentPrevention = await _lookup_incidentPreventionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentPreventionId);
        //        output.IncidentPreventionName = _lookupIncidentPrevention?.Name?.ToString();
        //    }
        //    if (output.Incident.WeatherCondition != null)
        //    {
        //        var _lookupIncidentWeatherCondition = await _lookup_incidentEnvironmentConditionRepository.FirstOrDefaultAsync((int)output.Incident.WeatherCondition);
        //        output.WeatherConditionName = _lookupIncidentWeatherCondition?.Name?.ToString();
        //    }
        //    if (output.Incident.OrganizationUnitId != null)
        //    {
        //        var _lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Incident.OrganizationUnitId);
        //        output.OrganizationUnitDisplayName = _lookupOrganizationUnit?.DisplayName?.ToString();
        //    }

        //    if (output.Incident.PreventionData != null)
        //    {
        //        var preventionDataArray = output.Incident.PreventionData.Split(',').Select(item => item.Trim()).ToArray();
        //        var preventionDataNames = new List<string>();
        //        foreach (var preId in preventionDataArray)
        //        {
        //            if (int.TryParse(preId, out int preventionId))
        //            {
        //                var incidentPrevention = await _lookup_incidentPreventionRepository.FirstOrDefaultAsync(preventionId);
        //                if (incidentPrevention != null)
        //                {
        //                    preventionDataNames.Add(incidentPrevention.Name.ToString());
        //                }
        //            }
        //        }
        //        output.IncidentPreventionData = string.Join(", ", preventionDataNames);         
        //    }
        //    if (outputincidentInjury.IncidentInjury.LTDesignationId != null)
        //    {
        //        var _lookupDesignation = await _ltdesignationRepository.FirstOrDefaultAsync((int)outputincidentInjury.IncidentInjury.LTDesignationId);
        //        outputincidentInjury.InjuryDesignation = _lookupDesignation?.DesignationTitle?.ToString();
        //    }
        //    if (outputincidentInjury.IncidentInjury.OrganizationUnitId != null)
        //    {
        //        var _lookupDepartment = await _organizationUnitRepository.FirstOrDefaultAsync((long)outputincidentInjury.IncidentInjury.OrganizationUnitId);
        //        outputincidentInjury.InjuryDepartment = _lookupDepartment?.DisplayName?.ToString();
        //    }
        //    if (outputincidentInjury.IncidentInjury.InjuryClassificationId != null)
        //    {
        //        var _lookupDepartment = await _organizationUnitRepository.FirstOrDefaultAsync((long)outputincidentInjury.IncidentInjury.OrganizationUnitId);
        //        outputincidentInjury.InjuryDepartment = _lookupDepartment?.DisplayName?.ToString();
        //    }
        //    if (outputincidentInjury.IncidentInjury.InjuryNatureData != null)
        //    {
        //        var injuryNatureDataArray = outputincidentInjury.IncidentInjury.InjuryNatureData.Split(',').Select(item => item.Trim()).ToArray();
        //        var injuryNatureDataNames = new List<string>();
        //        foreach (var injNatId in injuryNatureDataArray)
        //        {
        //            if (int.TryParse(injNatId, out int injuryNatureId))
        //            {
        //                var incidentinjury = await _injuryNatureRepository.FirstOrDefaultAsync(injuryNatureId);
        //                if (incidentinjury != null)
        //                {
        //                    injuryNatureDataNames.Add(incidentinjury.InjuryNatureName.ToString());
        //                }
        //            }
        //        }
        //        outputincidentInjury.InjuryNatureDataName = string.Join(", ", injuryNatureDataNames);
        //    }
        //    if (outputincidentInjury.IncidentInjury.IncidentTreatmentData != null)
        //    {
        //        var incidentTreatementDataArray = outputincidentInjury.IncidentInjury.IncidentTreatmentData.Split(',').Select(item => item.Trim()).ToArray();
        //        var incidentTreatementDataNames = new List<string>();
        //        foreach (var injtreId in incidentTreatementDataArray)
        //        {
        //            if (int.TryParse(injtreId, out int incidentTreatementId))
        //            {
        //                var incidenttretment = await _incidentTreatmentRepository.FirstOrDefaultAsync(incidentTreatementId);
        //                if (incidenttretment != null)
        //                {
        //                    incidentTreatementDataNames.Add(incidenttretment.Name.ToString());
        //                }
        //            }
        //        }
        //        outputincidentInjury.IncidentTreatmentDataName = string.Join(", ", incidentTreatementDataNames);
        //    }
        //    if (outputincidentInjury.IncidentInjury.InjuryClassificationId != null)
        //    {
        //        var _lookupInjurycalssification = await _lookup_injuryClassificationRepository.FirstOrDefaultAsync((int)outputincidentInjury.IncidentInjury.InjuryClassificationId);
        //        outputincidentInjury.InjuryClassificationName = _lookupInjurycalssification?.Name?.ToString();
        //    }
        //    if (outputincidentInjury.IncidentInjury.BodyPartData != null)
        //    {
        //        var bodyPartDataArray = outputincidentInjury.IncidentInjury.BodyPartData.Split(',').Select(item => item.Trim()).ToArray();
        //        var bodyPartDataDataNames = new List<string>();
        //        foreach (var bodypartId in bodyPartDataArray)
        //        {
        //            if (int.TryParse(bodypartId, out int injurybodypartId))
        //            {
        //                var injurybodypart = await _lookup_bodyPartRepository.FirstOrDefaultAsync(injurybodypartId);
        //                if (injurybodypart != null)
        //                {
        //                    bodyPartDataDataNames.Add(injurybodypart.BodyName.ToString());
        //                }
        //            }
        //        }
        //        outputincidentInjury.BodyPartDataName = string.Join(", ", bodyPartDataDataNames);
        //    }
        //    return output;
        //}
        public async Task<IncidentReportViewDto> GetIncidentReportView(int id)
        {
            var incident = await _incidentRepository.GetAsync(id);
            var incidentInjuries = await _incidentInjuryRepository.GetAll()
                                      .Where(x => x.IncidentId == id)
                                      .ToListAsync();
            var taskList = await _todolistRepository.GetAll().Include(c => c.TodoAssignees)
                .Where(c => c.Type == null && c.MasterRecordId == id && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).ToListAsync();
            var showHide = (taskList.All(c => c.IsCompleted) ? true : false);
            List<User> Involved = new List<User>();
            List<DocumentManagementUserLookupTableDto> approver = await GetSelectedUserForDM(id) ?? new List<DocumentManagementUserLookupTableDto>();

            var output = new IncidentReportViewDto
            {
                Incident = ObjectMapper.Map<IncidentDto>(incident),
                IncidentInjury = ObjectMapper.Map<List<IncidentInjuryDto>>(incidentInjuries) // Map list correctly
            };
            string category;
            if (output.Incident.IncidentCategoryId == 1)
            {
                category = "Accident";

            }
            else if (output.Incident.IncidentCategoryId == 2)
            {
                category = "Near Miss";

            }
            else
            {
                category = "Observation";

            }
            output.MyFiles = await GetFilesInSubfolder("Incident/" + category + "/" + incident.AutoCode);
            output.IsTask = (taskList.All(c => c.IsCompleted) ? true : false);
            output.TaskCount = (taskList.Count > 0 ? true : false);

            output.Approver = approver;
            var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.CreatorUserId);
            Involved.Add(_lookupUser);
            var data = await UserManager.GetUsersInRoleAsync(StaticRoleNames.Tenants.QHSEReviewer);
            if (data.Count > 0)
                Involved.AddRange(data);
            if (taskList.Count > 0)
            {
                var assignees = taskList.SelectMany(c => c.TodoAssignees);
                var taskUser = (from iu in assignees
                                join u in _lookup_userRepository.GetAll() on iu.UserId equals u.Id
                                select u).ToList();
                Involved.AddRange(taskUser);

            }
            var userAssigne = await _lookup_userRepository.GetAll().ToListAsync();
            output.Involved = ObjectMapper.Map<List<UserEditDto>>(Involved.Distinct().ToList());
            output.Task = taskList.Select(x => new TodolistTaskIncidentDto
            {
                Id=x.Id,
                Title = x.Title,
                Description = x.Description,
                Startdate = x.Startdate,
                DueDate = x.DueDate,
                Status = x.Status,
                Progress = x.Progress,
                Priority = x.Priority,
                AssignedName = x.TodoAssignees.Select(a => userAssigne.FirstOrDefault(u => u.Id == a.UserId)?.FullName).FirstOrDefault()
            }).ToList();
            if (output.Incident.Assignee != null)
            {
                var lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.Assignee);
                output.UserName = lookupUser?.Name?.ToString();
            }
            if (!string.IsNullOrEmpty(output.Incident.IncidentNotifiedName))
            {
                
                var names = output.Incident.IncidentNotifiedName.Split(',', StringSplitOptions.RemoveEmptyEntries);

                // Assign values to UserName12 and UserName13 based on available names
                output.NotifiedUserName1 = names.Length > 0 ? names[0].Trim() : null;
                output.NotifiedUserName2 = names.Length > 1 ? names[1].Trim() : null;
                output.NotifiedUserName3 = names.Length > 2 ? names[2].Trim() : null;
                output.NotifiedUserName4 = names.Length > 3 ? names[3].Trim() : null;
                output.NotifiedUserName5 = names.Length > 4 ? names[4].Trim() : null;
                output.NotifiedUserName6 = names.Length > 5 ? names[5].Trim() : null;
                output.NotifiedUserName7 = names.Length > 6 ? names[6].Trim() : null;
                var users = await _lookup_userRepository.GetAllListAsync();
                var deparment = await _lookup_organizationUnitRepository.GetAllListAsync();
                var designation = await _ltdesignationRepository.GetAllListAsync();


                for (int i = 0; i < names.Length; i++)
                {
                    var trimmedName = names[i].Trim();
                    var lookupUser = users.FirstOrDefault(x => x.FullName == trimmedName);
                  
                    if (lookupUser != null)
                    {
                        if (i == 0)
                        {
                            output.NotifiedUserNameId1 = lookupUser.Id;
                            output.DepartmentId1 = lookupUser.OrganizationUnitId;
                            output.DepartmentName1 = deparment.Where(x => x.Id == output.DepartmentId1).Select(x=>x.DisplayName).First();
                            output.DesignationId1 = lookupUser.DesignationId;
                            output.DesignationName1 = designation.Where(x => x.Id == output.DesignationId1).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 1)
                        {
                            output.NotifiedUserNameId2 = lookupUser.Id;
                            output.DepartmentId2 = lookupUser.OrganizationUnitId;
                            output.DepartmentName2 = deparment.Where(x => x.Id == output.DepartmentId2).Select(x => x.DisplayName).First();
                            output.DesignationId2 = lookupUser.DesignationId;
                            output.DesignationName2 = designation.Where(x => x.Id == output.DesignationId2).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 2)
                        {
                            output.NotifiedUserNameId3 = lookupUser.Id;
                            output.DepartmentId3 = lookupUser.OrganizationUnitId;
                            output.DepartmentName3 = deparment.Where(x => x.Id == output.DepartmentId3).Select(x => x.DisplayName).First();
                            output.DesignationId3 = lookupUser.DesignationId;
                            output.DepartmentName3 = designation.Where(x => x.Id == output.DesignationId3).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 3)
                        {
                            output.NotifiedUserNameId4 = lookupUser.Id;
                            output.DepartmentId4 = lookupUser.OrganizationUnitId;
                            output.DepartmentName4 = deparment.Where(x => x.Id == output.DepartmentId4).Select(x => x.DisplayName).First();
                            output.DesignationId4 = lookupUser.DesignationId;
                            output.DepartmentName4 = designation.Where(x => x.Id == output.DesignationId4).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 4)
                        {
                            output.NotifiedUserNameId5 = lookupUser.Id;
                            output.DepartmentId5 = lookupUser.OrganizationUnitId;
                            output.DepartmentName5 = deparment.Where(x => x.Id == output.DepartmentId5).Select(x => x.DisplayName).First();
                            output.DesignationId5 = lookupUser.DesignationId;
                            output.DepartmentName5 = designation.Where(x => x.Id == output.DesignationId5).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 5)
                        {
                            output.NotifiedUserNameId6 = lookupUser.Id;
                            output.DepartmentId6 = lookupUser.OrganizationUnitId;
                            output.DepartmentName6 = deparment.Where(x => x.Id == output.DepartmentId6).Select(x => x.DisplayName).First();
                            output.DesignationId6 = lookupUser.DesignationId;
                            output.DepartmentName6 = designation.Where(x => x.Id == output.DesignationId6).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 6)
                        {
                            output.NotifiedUserNameId7 = lookupUser.Id;
                            output.DepartmentId7 = lookupUser.OrganizationUnitId;
                            output.DepartmentName7 = deparment.Where(x => x.Id == output.DepartmentId7).Select(x => x.DisplayName).First();
                            output.DesignationId7 = lookupUser.DesignationId;
                            output.DepartmentName7 = designation.Where(x => x.Id == output.DesignationId7).Select(x => x.DesignationTitle).First();

                        }


                    }
                }
            }

            if (!string.IsNullOrEmpty(output.Incident.IncidentWitnessName))
            {

                var names = output.Incident.IncidentWitnessName.Split(',', StringSplitOptions.RemoveEmptyEntries);

                // Assign values to UserName12 and UserName13 based on available names
                output.WitnessUserName1 = names.Length > 0 ? names[0].Trim() : null;
                output.WitnessUserName2 = names.Length > 1 ? names[1].Trim() : null;
                output.WitnessUserName3 = names.Length > 2 ? names[2].Trim() : null;
                output.WitnessUserName4 = names.Length > 3 ? names[3].Trim() : null;
                output.WitnessUserName5 = names.Length > 4 ? names[4].Trim() : null;
               
                var users = await _lookup_userRepository.GetAllListAsync();
                var deparment = await _lookup_organizationUnitRepository.GetAllListAsync();
                var designation = await _ltdesignationRepository.GetAllListAsync();


                for (int i = 0; i < names.Length; i++)
                {
                    var trimmedName = names[i].Trim();
                    var lookupUser = users.FirstOrDefault(x => x.FullName == trimmedName);

                    if (lookupUser != null)
                    {
                        if (i == 0)
                        {
                            output.WitnessUserNameId1 = lookupUser.Id;
                            output.WitnessDepartmentId1 = lookupUser.OrganizationUnitId;
                            output.WitnessDepartment1 = deparment.Where(x => x.Id == output.WitnessDepartmentId1).Select(x => x.DisplayName).First();
                            output.WitnessDesignationId1 = lookupUser.DesignationId;
                            output.WitnessDesignationName1 = designation.Where(x => x.Id == output.DesignationId1).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 1)
                        {
                            output.WitnessUserNameId2 = lookupUser.Id;
                            output.WitnessDepartmentId2 = lookupUser.OrganizationUnitId;
                            output.WitnessDepartment2 = deparment.Where(x => x.Id == output.WitnessDepartmentId2).Select(x => x.DisplayName).First();
                            output.WitnessDesignationId2 = lookupUser.DesignationId;
                            output.WitnessDesignationName2 = designation.Where(x => x.Id == output.WitnessDesignationId2).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 2)
                        {
                            output.WitnessUserNameId3 = lookupUser.Id;
                            output.WitnessDepartmentId3 = lookupUser.OrganizationUnitId;
                            output.WitnessDepartment3 = deparment.Where(x => x.Id == output.WitnessDepartmentId3).Select(x => x.DisplayName).First();
                            output.WitnessDesignationId3 = lookupUser.DesignationId;
                            output.WitnessDesignationName3 = designation.Where(x => x.Id == output.WitnessDesignationId3).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 3)
                        {
                            output.WitnessUserNameId4 = lookupUser.Id;
                            output.WitnessDepartmentId4 = lookupUser.OrganizationUnitId;
                            output.WitnessDepartment4 = deparment.Where(x => x.Id == output.WitnessDepartmentId4).Select(x => x.DisplayName).First();
                            output.WitnessDesignationId4 = lookupUser.DesignationId;
                            output.WitnessDesignationName4 = designation.Where(x => x.Id == output.WitnessDesignationId4).Select(x => x.DesignationTitle).First();

                        }
                        else if (i == 4)
                        {
                            output.WitnessUserNameId5 = lookupUser.Id;
                            output.WitnessDepartmentId5 = lookupUser.OrganizationUnitId;
                            output.WitnessDepartment5 = deparment.Where(x => x.Id == output.WitnessDepartmentId5).Select(x => x.DisplayName).First();
                            output.WitnessDesignationId5 = lookupUser.DesignationId;
                            output.WitnessDesignationName5 = designation.Where(x => x.Id == output.WitnessDesignationId5).Select(x => x.DesignationTitle).First();

                        }
                       


                    }
                }
            }

            if (output.Incident.IncidentCategoryId != null)
            {
                output.IncidentCategoryCategoryName = output.Incident.IncidentCategoryId switch
                {
                    1 => "Accident",
                    2 => "Near Miss",
                    3 => "Observation",
                    _ => null
                };
            }

            if (output.Incident.IncidentSubCategoryId != null)
            {
                output.IncidentSubCategoryName = _lookup_eventSubCategoryRepository.GetAll()
                    .Where(c => c.Id == output.Incident.IncidentSubCategoryId)
                    .Select(x => x.SubCategory)
                    .FirstOrDefault();
            }

            if (output.Incident.Classification != null)
            {
                output.ClassificationName = _lookup_incidentClassificationRepository.GetAll()
                    .Where(c => c.Id == output.Incident.Classification)
                    .Select(x => x.Name)
                    .FirstOrDefault();
            }

            if (output.Incident.ReportedById != null)
            {
                var lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.ReportedById);
                output.UserName2 = lookupUser?.Name?.ToString();
            }

            if (output.Incident.EmployeeId != null)
            {
                var lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.EmployeeId);
                output.UserName3 = lookupUser?.Name?.ToString();
            }

            if (output.Incident.IncidentAnalysisId != null)
            {
                var lookupIncidentAnalysis = await _lookup_incidentAnalysisRepository.FirstOrDefaultAsync((int)output.Incident.IncidentAnalysisId);
                output.IncidentAnalysisName = lookupIncidentAnalysis?.Name?.ToString();
            }

            if (output.Incident.IncidentTreatmentId != null)
            {
                var lookupIncidentTreatment = await _lookup_incidentTreatmentRepository.FirstOrDefaultAsync((int)output.Incident.IncidentTreatmentId);
                output.IncidentTreatmentName = lookupIncidentTreatment?.Name?.ToString();
            }

            if (output.Incident.AssaultUserId != null)
            {
                var lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.Incident.AssaultUserId);
                output.UserName4 = lookupUser?.Name?.ToString();
            }

            if (output.Incident.AssaultDepartmentId != null)
            {
                var lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Incident.AssaultDepartmentId);
                output.OrganizationUnitDisplayName = lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.Incident.IncidentUnsafeConditionId != null)
            {
                var lookupIncidentUnsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafeConditionId);
                output.IncidentUnsafeConditionName = lookupIncidentUnsafeCondition?.Name?.ToString();
            }

            if (output.Incident.IncidentUnsafePeopleId != null)
            {
                var lookupIncidentUnsafePeople = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync((int)output.Incident.IncidentUnsafePeopleId);
                output.IncidentUnsafePeopleName = lookupIncidentUnsafePeople?.Name?.ToString();
            }

            if (output.Incident.IncidentPreventionId != null)
            {
                var lookupIncidentPrevention = await _lookup_incidentPreventionRepository.FirstOrDefaultAsync((int)output.Incident.IncidentPreventionId);
                output.IncidentPreventionName = lookupIncidentPrevention?.Name?.ToString();
            }

            if (output.Incident.WeatherCondition != null)
            {
                var lookupIncidentWeatherCondition = await _lookup_incidentEnvironmentConditionRepository.FirstOrDefaultAsync((int)output.Incident.WeatherCondition);
                output.WeatherConditionName = lookupIncidentWeatherCondition?.Name?.ToString();
            }

            if (output.Incident.OrganizationUnitId != null)
            {
                var lookupOrganizationUnit = await _lookup_organizationUnitRepository.FirstOrDefaultAsync((long)output.Incident.OrganizationUnitId);
                output.OrganizationUnitDisplayName = lookupOrganizationUnit?.DisplayName?.ToString();
            }

            if (output.Incident.PreventionData != null)
            {
                var preventionDataArray = output.Incident.PreventionData.Split(',').Select(item => item.Trim()).ToArray();
                var preventionDataNames = new List<string>();

                foreach (var preId in preventionDataArray)
                {
                    if (int.TryParse(preId, out int preventionId))
                    {
                        var incidentPrevention = await _lookup_incidentPreventionRepository.FirstOrDefaultAsync(preventionId);
                        if (incidentPrevention != null)
                        {
                            preventionDataNames.Add(incidentPrevention.Name.ToString());
                        }
                    }
                }
                output.IncidentPreventionData = string.Join(", ", preventionDataNames);
            }

            if(output.IncidentInjury.Count()==0)
            {
                output.IncidentInjuryCount = 0;
            }
            else
            {
                // Process IncidentInjury list
                foreach (var injury in output.IncidentInjury)
                {
                    if (injury.LTDesignationId != null)
                    {
                        var lookupDesignation = await _ltdesignationRepository.FirstOrDefaultAsync((int)injury.LTDesignationId);
                        injury.InjuryDesignation = lookupDesignation?.DesignationTitle?.ToString();
                    }

                    if (injury.OrganizationUnitId != null)
                    {
                        var lookupDepartment = await _organizationUnitRepository.FirstOrDefaultAsync((long)injury.OrganizationUnitId);
                        injury.InjuryDepartment = lookupDepartment?.DisplayName?.ToString();
                    }
                    if (injury.InjuryClassificationId != null)
                    {
                        var _lookupInjurycalssification = await _lookup_injuryClassificationRepository.FirstOrDefaultAsync((int)injury.InjuryClassificationId);
                        injury.InjuryClassificationName = _lookupInjurycalssification?.Name?.ToString();
                    }
                    if (injury.BodyPartData != null)
                    {
                        var bodyPartDataArray = injury.BodyPartData.Split(',').Select(item => item.Trim()).ToArray();
                        var bodyPartDataNames = new List<string>();
                        var i = 0;

                        foreach (var bodypartId in bodyPartDataArray)
                        {
                            if(i==0)
                            {
                                if (int.TryParse(bodypartId, out int injuryBodyPartId))
                                {

                                    switch (injuryBodyPartId)
                                    {
                                        case 1:
                                            bodyPartDataNames.Add("Head");
                                            break;
                                        case 2:
                                            bodyPartDataNames.Add("Neck");
                                            break;
                                        case 3:
                                            bodyPartDataNames.Add("Face");
                                            break;
                                        case 4:
                                            bodyPartDataNames.Add("Left Shoulder");
                                            break;
                                        case 5:
                                            bodyPartDataNames.Add("Chest");
                                            break;
                                        case 6:
                                            bodyPartDataNames.Add("Right Shoulder");
                                            break;
                                        case 7:
                                            bodyPartDataNames.Add("Left Arm");
                                            break;
                                        case 8:
                                            bodyPartDataNames.Add("Back");
                                            break;
                                        case 9:
                                            bodyPartDataNames.Add("Right Arm");
                                            break;
                                        case 10:
                                            bodyPartDataNames.Add("Left Hand");
                                            break;
                                        case 11:
                                            bodyPartDataNames.Add("Right Hand");
                                            break;
                                        case 12:
                                            bodyPartDataNames.Add("Left Thigh");
                                            break;
                                        case 13:
                                            bodyPartDataNames.Add("Right Thigh");
                                            break;
                                        case 14:
                                            bodyPartDataNames.Add("Left Knee");
                                            break;
                                        case 15:
                                            bodyPartDataNames.Add("Right Knee");
                                            break;
                                        case 16:
                                            bodyPartDataNames.Add("Left Leg");
                                            break;
                                        case 17:
                                            bodyPartDataNames.Add("Right Leg");
                                            break;
                                        case 18:
                                            bodyPartDataNames.Add("Left Foot");
                                            break;
                                        case 19:
                                            bodyPartDataNames.Add("Right Foot");
                                            break;
                                        default:
                                            // Handle unknown harmDataId if necessary
                                            break;
                                    }

                                    //var injuryBodyPart = await _lookup_bodyPartRepository.FirstOrDefaultAsync(injuryBodyPartId);
                                    //if (injuryBodyPart != null)
                                    //{
                                    //    bodyPartDataNames.Add(injuryBodyPart.BodyName.ToString());
                                    //}
                                }
                            }
                            else
                            {
                                if (int.TryParse(bodypartId, out int injuryBodyPartId))
                                {

                                    switch (injuryBodyPartId)
                                    {
                                        case 1:
                                            bodyPartDataNames.Add("Head");
                                            break;
                                        case 2:
                                            bodyPartDataNames.Add("Neck");
                                            break;
                                        case 3:
                                            bodyPartDataNames.Add("Face");
                                            break;
                                        case 4:
                                            bodyPartDataNames.Add("Left Shoulder");
                                            break;
                                        case 5:
                                            bodyPartDataNames.Add("Chest");
                                            break;
                                        case 6:
                                            bodyPartDataNames.Add("Right Shoulder");
                                            break;
                                        case 7:
                                            bodyPartDataNames.Add("Left Arm");
                                            break;
                                        case 8:
                                            bodyPartDataNames.Add("Back");
                                            break;
                                        case 9:
                                            bodyPartDataNames.Add("Right Arm");
                                            break;
                                        case 10:
                                            bodyPartDataNames.Add("Left Hand");
                                            break;
                                        case 11:
                                            bodyPartDataNames.Add("Right Hand");
                                            break;
                                        case 12:
                                            bodyPartDataNames.Add("Left Thigh");
                                            break;
                                        case 13:
                                            bodyPartDataNames.Add("Right Thigh");
                                            break;
                                        case 14:
                                            bodyPartDataNames.Add("Left Knee");
                                            break;
                                        case 15:
                                            bodyPartDataNames.Add("Right Knee");
                                            break;
                                        case 16:
                                            bodyPartDataNames.Add("Left Leg");
                                            break;
                                        case 17:
                                            bodyPartDataNames.Add("Right Leg");
                                            break;
                                        case 18:
                                            bodyPartDataNames.Add("Left Foot");
                                            break;
                                        case 19:
                                            bodyPartDataNames.Add("Right Foot");
                                            break;
                                        default:
                                            // Handle unknown harmDataId if necessary
                                            break;
                                    }

                                    //var injuryBodyPart = await _lookup_bodyPartRepository.FirstOrDefaultAsync(injuryBodyPartId);
                                    //if (injuryBodyPart != null)
                                    //{
                                    //    bodyPartDataNames.Add(injuryBodyPart.BodyName.ToString());
                                    //}
                                }
                            }
                            i = i + 1;
                        }
                        injury.BodyPartDataName = string.Join(", ", bodyPartDataNames);
                    }
                    if (injury.InjuryNatureData != null)
                    {
                        var injuryNatureDataArray = injury.InjuryNatureData.Split(',').Select(item => item.Trim()).ToArray();
                        var injuryNatureDataNames = new List<string>();

                        foreach (var injNatId in injuryNatureDataArray)
                        {
                            if (int.TryParse(injNatId, out int injuryNatureId))
                            {
                                var incidentInjuryNature = await _injuryNatureRepository.FirstOrDefaultAsync(injuryNatureId);
                                if (incidentInjuryNature != null)
                                {
                                    injuryNatureDataNames.Add(incidentInjuryNature.InjuryNatureName.ToString());
                                }
                            }
                        }
                        injury.InjuryNatureDataName = string.Join(", ", injuryNatureDataNames);
                    }
                    if (injury.IncidentTreatmentData != null)
                    {
                        var incidentTreatementDataArray = injury.IncidentTreatmentData.Split(',').Select(item => item.Trim()).ToArray();
                        var incidentTreatementDataNames = new List<string>();
                        foreach (var injtreId in incidentTreatementDataArray)
                        {
                            if (int.TryParse(injtreId, out int incidentTreatementId))
                            {
                                var incidenttretment = await _incidentTreatmentRepository.FirstOrDefaultAsync(incidentTreatementId);
                                if (incidenttretment != null)
                                {
                                    incidentTreatementDataNames.Add(incidenttretment.Name.ToString());
                                }
                            }
                        }
                        injury.IncidentTreatmentDataName = string.Join(", ", incidentTreatementDataNames);
                    }
                   
                }


            }

            if (output.Incident.UnsafeWorkplaceData != null)
            {
                var unsafeWorkplaceDataArray = output.Incident.UnsafeWorkplaceData.Split(',').Select(item => item.Trim()).ToArray();
                var unsafeWorkplaceDataNames = new List<string>();

                foreach (var unsafeWorkId in unsafeWorkplaceDataArray)
                {
                    if (int.TryParse(unsafeWorkId, out int unsafeWorkConditionId))
                    {
                        var incidentunsafeCondition = await _lookup_incidentUnsafeConditionRepository.FirstOrDefaultAsync(unsafeWorkConditionId);
                        if (incidentunsafeCondition != null)
                        {
                            unsafeWorkplaceDataNames.Add(incidentunsafeCondition.Name.ToString());
                        }
                    }
                }
                output.UnsafeWorkplaceDataNames = string.Join(", ", unsafeWorkplaceDataNames);
            }
            if (output.Incident.UnsafePracticeData != null)
            {
                var unsafePraticeDataArray = output.Incident.UnsafePracticeData.Split(',').Select(item => item.Trim()).ToArray();
                var unsafePraticeDataNames = new List<string>();

                foreach (var unsafePraticeId in unsafePraticeDataArray)
                {
                    if (int.TryParse(unsafePraticeId, out int unsafePraticeDataId))
                    {
                        var incidentunsafeParactice = await _lookup_incidentUnsafePeopleRepository.FirstOrDefaultAsync(unsafePraticeDataId);
                        if (incidentunsafeParactice != null)
                        {
                            unsafePraticeDataNames.Add(incidentunsafeParactice.Name.ToString());
                        }
                    }
                }
                output.UnsafePracticeDataNames = string.Join(", ", unsafePraticeDataNames);
            }
            
            
            if (output.Incident.ObservationCommunicatedTo != null && output.Incident.ObservationCommunicated == 1)
            {
                var observationcommToNameArray = output.Incident.ObservationCommunicatedTo.Split(',').Select(item => item.Trim()).ToArray();
                var observationcommToNameDataNames = new List<string>();

                foreach (var obcomToId in observationcommToNameArray)
                {
                    if (int.TryParse(obcomToId, out int obcommToDataId))
                    {
                        var obwitness = await _lookup_userRepository.FirstOrDefaultAsync(obcommToDataId);
                        if (obwitness != null)
                        {
                            observationcommToNameDataNames.Add(obwitness.FullName.ToString());
                        }
                    }
                }
                output.ObservationCommunicationDataNames = string.Join(", ", observationcommToNameDataNames);
            }
            if (output.Incident.IncidentHarmData != null)
            {
                var incidentHarmDataArray = output.Incident.IncidentHarmData.Split(',').Select(item => item.Trim()).ToArray();

                var incidentHarmDataNames = new List<string>();

                foreach (var harmId in incidentHarmDataArray)
                {
                    if (int.TryParse(harmId, out int harmDataId))
                    {
                        switch (harmDataId)
                        {
                            case 1:
                                incidentHarmDataNames.Add("Fatality/ Death");
                                break;
                            case 2:
                                incidentHarmDataNames.Add("Major Injury");
                                output.IncidentHarmDataMajorInjury = 2;
                                break;
                            case 3:
                                incidentHarmDataNames.Add("Minor Injury");
                                output.IncidentHarmDataMinorInjury = 3;
                                break;
                            case 4:
                                incidentHarmDataNames.Add("Illness");
                                break;
                            case 5:
                                incidentHarmDataNames.Add("Major structural failure or collapse");
                                break;
                            case 6:
                                incidentHarmDataNames.Add("Property, material, or equipment Damage");
                                break;
                            case 7:
                                incidentHarmDataNames.Add("Environmental Impact");
                                break;
                            case 8:
                                incidentHarmDataNames.Add("Reputational Damage");
                                break;
                            default:
                                // Handle unknown harmDataId if necessary
                                break;
                        }
                    }
                }
                
                output.IncidentHarmDataName = string.Join(", ", incidentHarmDataNames);
            }

            return output;
        }
        public async Task<List<CreateOrEditIncidentVehicleDto>> GetVehicles(int incidentId)
        {
            return ObjectMapper.Map<List<CreateOrEditIncidentVehicleDto>>(await _incidentVehicleRepository.GetAll().Where(c => c.IncidentId == incidentId).ToListAsync());

        }
        public async Task<dynamic> DMCategoryByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("DMCategoryByDepartmentChart", parameters);

            return data;

        }
       
        public async Task<dynamic> DMTypeByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("DMTypeByDepartmentChart", parameters);

            return data;

        }
        public async Task<dynamic> IncidentByDepartmentChart()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentDepartmentStatusCounts", parameters);

            return data;
        }
        public async Task<dynamic> IncidentByType()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentType", parameters);

            return data;
        }
        public async Task<dynamic> GetMonthlyIncidentCounts()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetMonthlyIncidentCounts", parameters);

            return data;
        }
        public async Task<dynamic> GetIncidentCategoryCounts()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentCategoryCounts", parameters);

            return data;
        }
        public async Task<dynamic> GetTotalIncidentCountsBySite()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsBySite", parameters);

            return data;
        }
        public async Task<dynamic> GetTotalIncidentCountsByShift()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsByShift", parameters);

            return data;
        }
        public async Task<dynamic> GetTotalIncidentCountsByClassification()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsByClassification", parameters);

            return data;
        }
        public async Task<dynamic> GetIncidentTaskCountsByStatus()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };

            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentTaskCountsByStatus", parameters);

            return data;
        }

        public async Task<GetIncidentCountAndPercentageDto> GetIncidentDashboard()
        {
            var incident =  await _incidentRepository.GetAll().ToListAsync();
            var now = DateTime.Now;
            var lastMonth = now.AddMonths(-1);

            int lastMonthIncidents = incident.Count(x => x.IncidentDate.HasValue && x.IncidentDate.Value.Month == lastMonth.Month && x.IncidentDate.Value.Year == lastMonth.Year);
            int thisMonthIncidents = incident.Count(x => x.IncidentDate.HasValue && x.IncidentDate.Value.Month == now.Month && x.IncidentDate.Value.Year == now.Year);
            
            int lastMonthTask = _todolistRepository.GetAll().Count(c =>
                !c.IsCompleted &&
                c.Type == null &&
                c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident &&
                c.CreationTime.Month == lastMonth.Month &&
                c.CreationTime.Year == lastMonth.Year);

            int thisMonthTask = _todolistRepository.GetAll().Count(c =>
                !c.IsCompleted &&
                c.Type == null &&
                c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident &&
                c.CreationTime.Month == now.Month &&
                c.CreationTime.Year == now.Year);
            // LWD
            double lastMonthLwd = (double)incident.Where(x => x.IncidentDate.HasValue &&
                                  x.IncidentDate.Value.Month == lastMonth.Month &&
                                  x.IncidentDate.Value.Year == lastMonth.Year).Sum(x => x.LWD ?? 0);

            double thisMonthLwd = (double)incident.Where(x => x.IncidentDate.HasValue &&
                                  x.IncidentDate.Value.Month == now.Month &&
                                  x.IncidentDate.Value.Year == now.Year).Sum(x => x.LWD ?? 0);

            double incidentPercentage = 0.0;
            double incidentTaskPercentage = 0.0;
            double incidentLWDPercentage = 0.0;
            int isArrow ;
            int isTaskArrow;
            int isLWDArrow;
            incidentTaskPercentage = lastMonthTask != 0? Math.Abs(((thisMonthTask - lastMonthTask) / (double)lastMonthTask) * 100) : 0;
            incidentLWDPercentage = lastMonthLwd != 0 ? Math.Round(((thisMonthLwd - lastMonthLwd) / lastMonthLwd) * 100, 2) : 0;
            
            isArrow = lastMonthIncidents > thisMonthIncidents ? 1 :
                      lastMonthIncidents < thisMonthIncidents ? 2 : 0;

            isTaskArrow = lastMonthTask > thisMonthTask ? 1 :
                          lastMonthTask < thisMonthTask ? 2 : 0;

            isLWDArrow = lastMonthLwd > thisMonthLwd ? 1 :
                         lastMonthLwd < thisMonthLwd ? 2 : 0;


            var result = new GetIncidentCountAndPercentageDto
                {
                    TotalIncidentCount = incident.Count(),

                    TaskCount = _todolistRepository.GetAll().Where(c => !c.IsCompleted && c.Type == null && c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident).Count(),

                    LWD = (double?)incident.Sum(x => x.LWD ?? 0),
                    IsArrow = isArrow,
                    IncidentPercentage = ((thisMonthIncidents - lastMonthIncidents) / (double)lastMonthIncidents) * 100,
                    IncidentTaskPercentage = incidentTaskPercentage,
                    IsTaskArrow = isTaskArrow,
                    IncidentLWDPercentage = Math.Abs(incidentLWDPercentage),
                    IsLwdArrow = isLWDArrow
            };
            return result;
        }
        public async Task<GetIncidentCountAndPercentageDto> IncidentfilterData(string filterType)
        {
            var incident = await _incidentRepository.GetAll().ToListAsync();
            if(filterType == "lastmonth")
            {
                var lastMonthStart = DateTime.UtcNow.AddMonths(-1).Date;
                var lastMonthEnd = DateTime.UtcNow.Date.AddDays(-DateTime.UtcNow.Day);

                var lastmontdata = incident.Where(k => k.IncidentDate >= lastMonthStart && k.IncidentDate <= lastMonthEnd);

                return new GetIncidentCountAndPercentageDto
                {
                    TotalIncidentCount = lastmontdata.Count(),
                    IncidentPercentage = lastmontdata.Count() > 0 ? ((double)lastmontdata.Count() / incident.Count()) * 100 : 0,

                };
            }else if (filterType == "ytd")
            {
                var utcNow = DateTime.UtcNow; 
                var firstDayOfYear = new DateTime(utcNow.Year, 1, 1);

                var ytdData = incident.Where(k => k.IncidentDate >= firstDayOfYear && k.IncidentDate <= utcNow);
                return new GetIncidentCountAndPercentageDto
                {
                    TotalIncidentCount = ytdData.Count(),
                    IncidentPercentage = ytdData.Count() > 0 ? ((double)ytdData.Count() / incident.Count()) * 100 : 0,

                };
            }
            else 
            {

                return new GetIncidentCountAndPercentageDto
                {
                    TotalIncidentCount = incident.Count(),
                    IncidentPercentage = 100, 

                };
            }

        }
        
        public async Task<GetIncidentCountAndPercentageDto> IncidentOpenfilterData(string openfilter)
        {
            var incident = await _incidentRepository.GetAll().ToListAsync();
            if (openfilter == "all")
            {
                var openTask = _todolistRepository.GetAll().Where(c =>
                !c.IsCompleted &&
                c.Type == null &&
                c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident);

                return new GetIncidentCountAndPercentageDto
                {
                    TaskCount = openTask.Count(),
                    IncidentTaskPercentage = openTask.Count() > 0 ? ((double)openTask.Count() / incident.Count()) * 100 : 0,

                };
            }
            else
            {
                var allStatus = _todolistRepository.GetAll().Where(c =>
                !c.IsCompleted &&
                c.Type == null &&
                c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident);
                var statusesToInclude = openfilter.Split(',')
                                      .Select(s => int.TryParse(s, out int num) ? num : (int?)null)
                                      .Where(num => num.HasValue)
                                      .Select(num => num.Value)
                                      .ToList();
                int.TryParse(openfilter, out int status);
                var openTask = allStatus.Where(c =>
                !c.IsCompleted &&
                c.Type == null &&
                c.ModuleId == (int)GRC.Status.ModuleStatusNames.ChatModuleName.Incident && statusesToInclude.Contains((int)c.Status));

                return new GetIncidentCountAndPercentageDto
                {
                    TaskCount = openTask.Count(),
                    IncidentTaskPercentage = openTask.Count() > 0 ? ((double)openTask.Count() / incident.Count()) * 100 : 0,

                };
            }


        }
        public async Task<GetIncidentCountAndPercentageDto> IncidentLwdfilterData(string lwdfilter)
        {
            var incident = await _incidentRepository.GetAll().ToListAsync();
            
          
            if (lwdfilter == "lastmonth")
            {
                var lastMonthStart = DateTime.UtcNow.AddMonths(-1).Date;
                var lastMonthEnd = DateTime.UtcNow.Date.AddDays(-DateTime.UtcNow.Day);

                var totallwddata = (double)incident.Sum(x => x.LWD ?? 0);

                var lastmonthlwddata = (double)incident.Where(k => k.IncidentDate >= lastMonthStart && k.IncidentDate <= lastMonthEnd).Sum(x=>x.LWD ?? 0);


                return new GetIncidentCountAndPercentageDto
                {
                    LWD = lastmonthlwddata,
                    IncidentLWDPercentage =  ((double)lastmonthlwddata / totallwddata) * 100,

                };
            }
            else if (lwdfilter == "ytd")
            {
                var utcNow = DateTime.UtcNow;
                var firstDayOfYear = new DateTime(utcNow.Year, 1, 1);

                var totallwddata = (double)incident.Sum(x => x.LWD ?? 0);
                var ytdLWDData = incident.Where(k => k.IncidentDate >= firstDayOfYear && k.IncidentDate <= utcNow).Sum(x => x.LWD ?? 0);
                return new GetIncidentCountAndPercentageDto
                {
                    LWD = totallwddata,
                    IncidentLWDPercentage = ytdLWDData > 0 ? ((double)ytdLWDData / totallwddata) * 100 : 0,
                };
            }
            else 
            {

                return new GetIncidentCountAndPercentageDto
                {
                    LWD = (double?)incident.Sum(x => x.LWD ?? 0),
                    IncidentLWDPercentage = 100,

                };
            }

        }
      
        public async Task<dynamic> GetIncidentTrend(string timeRange)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@TimeRange", timeRange)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentCountsByTimeRange", parameters);
            return data;
        }
        public async Task<dynamic> GetIncidentCategory(string incidentcategory)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@category", incidentcategory)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentCategoryByOwnCounts", parameters);
            return data;
        }
        public async Task<dynamic> GetIncidentCountBySite(string incidentSite)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@Site", incidentSite)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsByOwnSite", parameters);
            return data;
        }
        public async Task<dynamic> GetIncidentCountByShift(string incidentShift)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@Shift", incidentShift)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsByOwnShift", parameters);
            return data;
        }
        public async Task<dynamic> GetIncidentCountByClassification(string incidentClassification)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@Calasification", incidentClassification)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsByOwnClassification", parameters);
            return data;
        }
        public async Task<dynamic> GetIncidentCountByStatus(string incidentStatus)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@Status", incidentStatus)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetTotalIncidentCountsByOwnStatus", parameters);
            return data;
        }
        public async Task<List<DepartmentDto>> GetIncidentDepartment()
        {
            var department = await (from c in _incidentRepository.GetAll()
                                    join d in _organizationUnitRepository.GetAll()
                                    on c.OrganizationUnitId equals d.Id
                                    select new DepartmentDto
                                    {
                                       Id = d.Id,
                                       DisplayName = d.DisplayName 
                                    }).Distinct().ToListAsync();
            return department;
        }
        public async Task<dynamic> GetIncidentCountByDepartment(string incidentDepartment)
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0),
                new SqlParameter("@Department", incidentDepartment)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetIncidentDepartmentCounts", parameters);
            return data;
        }
    }
}