using Abp.Application.Features;
using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Localization;
using Abp.MultiTenancy;
using GRC.Features;

namespace GRC.Authorization
{
    /// <summary>
    /// Application's authorization provider.
    /// Defines permissions for the application.
    /// See <see cref="AppPermissions"/> for all permission names.
    /// </summary>
    public class AppAuthorizationProvider : AuthorizationProvider
    {
        private readonly bool _isMultiTenancyEnabled;

        public AppAuthorizationProvider(bool isMultiTenancyEnabled)
        {
            _isMultiTenancyEnabled = isMultiTenancyEnabled;
        }

        public AppAuthorizationProvider(IMultiTenancyConfig multiTenancyConfig)
        {
            _isMultiTenancyEnabled = multiTenancyConfig.IsEnabled;
        }

        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            //COMMON PERMISSIONS (FOR BOTH OF TENANTS AND HOST)

            var pages = context.GetPermissionOrNull(AppPermissions.Pages) ?? context.CreatePermission(AppPermissions.Pages, L("Pages"));

            //var salesReminders = pages.CreateChildPermission(AppPermissions.Pages_SalesReminders, L("SalesReminders"));
            //salesReminders.CreateChildPermission(AppPermissions.Pages_SalesReminders_Create, L("CreateNewSalesReminder"));
            //salesReminders.CreateChildPermission(AppPermissions.Pages_SalesReminders_Edit, L("EditSalesReminder"));
            //salesReminders.CreateChildPermission(AppPermissions.Pages_SalesReminders_Delete, L("DeleteSalesReminder"));

            var inspections = pages.CreateChildPermission(AppPermissions.Pages_Inspections, L("Inspections"));
            inspections.CreateChildPermission(AppPermissions.Pages_Inspections_Create, L("CreateNewInspection"));
            inspections.CreateChildPermission(AppPermissions.Pages_Inspections_Edit, L("EditInspection"));
            inspections.CreateChildPermission(AppPermissions.Pages_Inspections_Delete, L("DeleteInspection"));

            var inspectionLocations = inspections.CreateChildPermission(AppPermissions.Pages_InspectionLocations, L("InspectionLocations"));
            inspectionLocations.CreateChildPermission(AppPermissions.Pages_InspectionLocations_Create, L("CreateNewInspectionLocation"));
            inspectionLocations.CreateChildPermission(AppPermissions.Pages_InspectionLocations_Edit, L("EditInspectionLocation"));
            inspectionLocations.CreateChildPermission(AppPermissions.Pages_InspectionLocations_Delete, L("DeleteInspectionLocation"));

            var inpectionTypes = inspections.CreateChildPermission(AppPermissions.Pages_InpectionTypes, L("InpectionTypes"));
            inpectionTypes.CreateChildPermission(AppPermissions.Pages_InpectionTypes_Create, L("CreateNewInpectionType"));
            inpectionTypes.CreateChildPermission(AppPermissions.Pages_InpectionTypes_Edit, L("EditInpectionType"));
            inpectionTypes.CreateChildPermission(AppPermissions.Pages_InpectionTypes_Delete, L("DeleteInpectionType"));

            //var erGatewaies = pages.CreateChildPermission(AppPermissions.Pages_ERGatewaies, L("ERGatewaies"));
            //erGatewaies.CreateChildPermission(AppPermissions.Pages_ERGatewaies_Create, L("CreateNewERGateway"));
            //erGatewaies.CreateChildPermission(AppPermissions.Pages_ERGatewaies_Edit, L("EditERGateway"));
            //erGatewaies.CreateChildPermission(AppPermissions.Pages_ERGatewaies_Delete, L("DeleteERGateway"));

            //var kpiReportTemplates = pages.CreateChildPermission(AppPermissions.Pages_KPIReportTemplates, L("KPIReportTemplates"));
            //kpiReportTemplates.CreateChildPermission(AppPermissions.Pages_KPIReportTemplates_Create, L("CreateNewKPIReportTemplate"));
            //kpiReportTemplates.CreateChildPermission(AppPermissions.Pages_KPIReportTemplates_Edit, L("EditKPIReportTemplate"));
            //kpiReportTemplates.CreateChildPermission(AppPermissions.Pages_KPIReportTemplates_Delete, L("DeleteKPIReportTemplate"));

            var salesVisits = pages.CreateChildPermission(AppPermissions.Pages_SalesVisits, L("SalesVisits"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesVisits.CreateChildPermission(AppPermissions.Pages_SalesVisits_Create, L("CreateNewSalesVisit"));
            salesVisits.CreateChildPermission(AppPermissions.Pages_SalesVisits_Edit, L("EditSalesVisit"));
            salesVisits.CreateChildPermission(AppPermissions.Pages_SalesVisits_Delete, L("DeleteSalesVisit"));

            var salesVisitServices = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesVisitServices, L("SalesVisitServices"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesVisitServices.CreateChildPermission(AppPermissions.Pages_SalesVisitServices_Create, L("CreateNewSalesVisitService"));
            salesVisitServices.CreateChildPermission(AppPermissions.Pages_SalesVisitServices_Edit, L("EditSalesVisitService"));
            salesVisitServices.CreateChildPermission(AppPermissions.Pages_SalesVisitServices_Delete, L("DeleteSalesVisitService"));

            var salesWeeklyPlanItems = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlanItems, L("SalesWeeklyPlanItems"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesWeeklyPlanItems.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlanItems_Create, L("CreateNewSalesWeeklyPlanItem"));
            salesWeeklyPlanItems.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlanItems_Edit, L("EditSalesWeeklyPlanItem"));
            salesWeeklyPlanItems.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlanItems_Delete, L("DeleteSalesWeeklyPlanItem"));

            var salesWeeklyPlans = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlans, L("SalesWeeklyPlans"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesWeeklyPlans.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlans_Create, L("CreateNewSalesWeeklyPlan"));
            salesWeeklyPlans.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlans_Edit, L("EditSalesWeeklyPlan"));
            salesWeeklyPlans.CreateChildPermission(AppPermissions.Pages_SalesWeeklyPlans_Delete, L("DeleteSalesWeeklyPlan"));

            var salesTargets = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesTargets, L("SalesTargets"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesTargets.CreateChildPermission(AppPermissions.Pages_SalesTargets_Create, L("CreateNewSalesTarget"));
            salesTargets.CreateChildPermission(AppPermissions.Pages_SalesTargets_Edit, L("EditSalesTarget"));
            salesTargets.CreateChildPermission(AppPermissions.Pages_SalesTargets_Delete, L("DeleteSalesTarget"));

            var salesCompanies = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesCompanies, L("SalesCompanies"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesCompanies.CreateChildPermission(AppPermissions.Pages_SalesCompanies_Create, L("CreateNewSalesCompany"));
            salesCompanies.CreateChildPermission(AppPermissions.Pages_SalesCompanies_Edit, L("EditSalesCompany"));
            salesCompanies.CreateChildPermission(AppPermissions.Pages_SalesCompanies_Delete, L("DeleteSalesCompany"));

            var salesTeamMembers = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesTeamMembers, L("SalesTeamMembers"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesTeamMembers.CreateChildPermission(AppPermissions.Pages_SalesTeamMembers_Create, L("CreateNewSalesTeamMember"));
            salesTeamMembers.CreateChildPermission(AppPermissions.Pages_SalesTeamMembers_Edit, L("EditSalesTeamMember"));
            salesTeamMembers.CreateChildPermission(AppPermissions.Pages_SalesTeamMembers_Delete, L("DeleteSalesTeamMember"));

            var salesTeams = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesTeams, L("SalesTeams"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesTeams.CreateChildPermission(AppPermissions.Pages_SalesTeams_Create, L("CreateNewSalesTeam"));
            salesTeams.CreateChildPermission(AppPermissions.Pages_SalesTeams_Edit, L("EditSalesTeam"));
            salesTeams.CreateChildPermission(AppPermissions.Pages_SalesTeams_Delete, L("DeleteSalesTeam"));

            var salesServices = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesServices, L("SalesServices"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesServices.CreateChildPermission(AppPermissions.Pages_SalesServices_Create, L("CreateNewSalesService"));
            salesServices.CreateChildPermission(AppPermissions.Pages_SalesServices_Edit, L("EditSalesService"));
            salesServices.CreateChildPermission(AppPermissions.Pages_SalesServices_Delete, L("DeleteSalesService"));

            var salesCompanyTypes = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesCompanyTypes, L("SalesCompanyTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesCompanyTypes.CreateChildPermission(AppPermissions.Pages_SalesCompanyTypes_Create, L("CreateNewSalesCompanyType"));
            salesCompanyTypes.CreateChildPermission(AppPermissions.Pages_SalesCompanyTypes_Edit, L("EditSalesCompanyType"));
            salesCompanyTypes.CreateChildPermission(AppPermissions.Pages_SalesCompanyTypes_Delete, L("DeleteSalesCompanyType"));

            var salesAreas = salesVisits.CreateChildPermission(AppPermissions.Pages_SalesAreas, L("SalesAreas"), featureDependency: new SimpleFeatureDependency(AppFeatures.SalesVisitManager));
            salesAreas.CreateChildPermission(AppPermissions.Pages_SalesAreas_Create, L("CreateNewSalesArea"));
            salesAreas.CreateChildPermission(AppPermissions.Pages_SalesAreas_Edit, L("EditSalesArea"));
            salesAreas.CreateChildPermission(AppPermissions.Pages_SalesAreas_Delete, L("DeleteSalesArea"));

            //var kpiFormulaDependencies = pages.CreateChildPermission(AppPermissions.Pages_KPIFormulaDependencies, L("KPIFormulaDependencies"));
            //kpiFormulaDependencies.CreateChildPermission(AppPermissions.Pages_KPIFormulaDependencies_Create, L("CreateNewKPIFormulaDependency"));
            //kpiFormulaDependencies.CreateChildPermission(AppPermissions.Pages_KPIFormulaDependencies_Edit, L("EditKPIFormulaDependency"));
            //kpiFormulaDependencies.CreateChildPermission(AppPermissions.Pages_KPIFormulaDependencies_Delete, L("DeleteKPIFormulaDependency"));

            //var biVendors = pages.CreateChildPermission(AppPermissions.Pages_BIVendors, L("BIVendors"));
            //biVendors.CreateChildPermission(AppPermissions.Pages_BIVendors_Create, L("CreateNewBIVendor"));
            //biVendors.CreateChildPermission(AppPermissions.Pages_BIVendors_Edit, L("EditBIVendor"));
            //biVendors.CreateChildPermission(AppPermissions.Pages_BIVendors_Delete, L("DeleteBIVendor"));

            //var biGenerals = pages.CreateChildPermission(AppPermissions.Pages_BIGenerals, L("BIGenerals"));
            //biGenerals.CreateChildPermission(AppPermissions.Pages_BIGenerals_Create, L("CreateNewBIGeneral"));
            //biGenerals.CreateChildPermission(AppPermissions.Pages_BIGenerals_Edit, L("EditBIGeneral"));
            //biGenerals.CreateChildPermission(AppPermissions.Pages_BIGenerals_Delete, L("DeleteBIGeneral"));

            //var biProcesses = pages.CreateChildPermission(AppPermissions.Pages_BIProcesses, L("BIProcesses"));
            //biProcesses.CreateChildPermission(AppPermissions.Pages_BIProcesses_Create, L("CreateNewBIProcess"));
            //biProcesses.CreateChildPermission(AppPermissions.Pages_BIProcesses_Edit, L("EditBIProcess"));
            //biProcesses.CreateChildPermission(AppPermissions.Pages_BIProcesses_Delete, L("DeleteBIProcess"));

            //var biDepartments = pages.CreateChildPermission(AppPermissions.Pages_BIDepartments, L("BIDepartments"));
            //biDepartments.CreateChildPermission(AppPermissions.Pages_BIDepartments_Create, L("CreateNewBIDepartment"));
            //biDepartments.CreateChildPermission(AppPermissions.Pages_BIDepartments_Edit, L("EditBIDepartment"));
            //biDepartments.CreateChildPermission(AppPermissions.Pages_BIDepartments_Delete, L("DeleteBIDepartment"));

            var businessImpacts = pages.CreateChildPermission(AppPermissions.Pages_BusinessImpacts, L("BusinessImpacts"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            businessImpacts.CreateChildPermission(AppPermissions.Pages_BusinessImpacts_Create, L("CreateNewBusinessImpact"));
            businessImpacts.CreateChildPermission(AppPermissions.Pages_BusinessImpacts_Edit, L("EditBusinessImpact"));
            businessImpacts.CreateChildPermission(AppPermissions.Pages_BusinessImpacts_Delete, L("DeleteBusinessImpact"));

            var bcMatrixes = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCMatrixes, L("BCMatrixes"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcMatrixes.CreateChildPermission(AppPermissions.Pages_BCMatrixes_Create, L("CreateNewBCMatrix"));
            bcMatrixes.CreateChildPermission(AppPermissions.Pages_BCMatrixes_Edit, L("EditBCMatrix"));
            bcMatrixes.CreateChildPermission(AppPermissions.Pages_BCMatrixes_Delete, L("DeleteBCMatrix"));

            var bcCriticalities = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCCriticalities, L("BCCriticalities"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcCriticalities.CreateChildPermission(AppPermissions.Pages_BCCriticalities_Create, L("CreateNewBCCriticality"));
            bcCriticalities.CreateChildPermission(AppPermissions.Pages_BCCriticalities_Edit, L("EditBCCriticality"));
            bcCriticalities.CreateChildPermission(AppPermissions.Pages_BCCriticalities_Delete, L("DeleteBCCriticality"));

            var bcRecoveryPointObjectives = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCRecoveryPointObjectives, L("BCRecoveryPointObjectives"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcRecoveryPointObjectives.CreateChildPermission(AppPermissions.Pages_BCRecoveryPointObjectives_Create, L("CreateNewBCRecoveryPointObjective"));
            bcRecoveryPointObjectives.CreateChildPermission(AppPermissions.Pages_BCRecoveryPointObjectives_Edit, L("EditBCRecoveryPointObjective"));
            bcRecoveryPointObjectives.CreateChildPermission(AppPermissions.Pages_BCRecoveryPointObjectives_Delete, L("DeleteBCRecoveryPointObjective"));

            var bcResources = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCResources, L("BCResources"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcResources.CreateChildPermission(AppPermissions.Pages_BCResources_Create, L("CreateNewBCResource"));
            bcResources.CreateChildPermission(AppPermissions.Pages_BCResources_Edit, L("EditBCResource"));
            bcResources.CreateChildPermission(AppPermissions.Pages_BCResources_Delete, L("DeleteBCResource"));

            var bcSoftwares = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCSoftwares, L("BCSoftwares"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcSoftwares.CreateChildPermission(AppPermissions.Pages_BCSoftwares_Create, L("CreateNewBCSoftware"));
            bcSoftwares.CreateChildPermission(AppPermissions.Pages_BCSoftwares_Edit, L("EditBCSoftware"));
            bcSoftwares.CreateChildPermission(AppPermissions.Pages_BCSoftwares_Delete, L("DeleteBCSoftware"));

            var bcDependencies = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCDependencies, L("BCDependencies"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcDependencies.CreateChildPermission(AppPermissions.Pages_BCDependencies_Create, L("CreateNewBCDependency"));
            bcDependencies.CreateChildPermission(AppPermissions.Pages_BCDependencies_Edit, L("EditBCDependency"));
            bcDependencies.CreateChildPermission(AppPermissions.Pages_BCDependencies_Delete, L("DeleteBCDependency"));

            var bcmsTerms = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCMSTerms, L("BCMSTerms"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcmsTerms.CreateChildPermission(AppPermissions.Pages_BCMSTerms_Create, L("CreateNewBCMSTerm"));
            bcmsTerms.CreateChildPermission(AppPermissions.Pages_BCMSTerms_Edit, L("EditBCMSTerm"));
            bcmsTerms.CreateChildPermission(AppPermissions.Pages_BCMSTerms_Delete, L("DeleteBCMSTerm"));

            var vendors = businessImpacts.CreateChildPermission(AppPermissions.Pages_Vendors, L("Vendors"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            vendors.CreateChildPermission(AppPermissions.Pages_Vendors_Create, L("CreateNewVendor"));
            vendors.CreateChildPermission(AppPermissions.Pages_Vendors_Edit, L("EditVendor"));
            vendors.CreateChildPermission(AppPermissions.Pages_Vendors_Delete, L("DeleteVendor"));
            var bcExercises = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCExercises, L("BCExercises"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcExercises.CreateChildPermission(AppPermissions.Pages_BCExercises_Create, L("CreateNewBCExercise"));
            bcExercises.CreateChildPermission(AppPermissions.Pages_BCExercises_Edit, L("EditBCExercise"));
            bcExercises.CreateChildPermission(AppPermissions.Pages_BCExercises_Delete, L("DeleteBCExercise"));

            var difficultyTypes = businessImpacts.CreateChildPermission(AppPermissions.Pages_DifficultyTypes, L("DifficultyTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            difficultyTypes.CreateChildPermission(AppPermissions.Pages_DifficultyTypes_Create, L("CreateNewDifficultyType"));
            difficultyTypes.CreateChildPermission(AppPermissions.Pages_DifficultyTypes_Edit, L("EditDifficultyType"));
            difficultyTypes.CreateChildPermission(AppPermissions.Pages_DifficultyTypes_Delete, L("DeleteDifficultyType"));

            var exerciseTypes = businessImpacts.CreateChildPermission(AppPermissions.Pages_ExerciseTypes, L("ExerciseTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            exerciseTypes.CreateChildPermission(AppPermissions.Pages_ExerciseTypes_Create, L("CreateNewExerciseType"));
            exerciseTypes.CreateChildPermission(AppPermissions.Pages_ExerciseTypes_Edit, L("EditExerciseType"));
            exerciseTypes.CreateChildPermission(AppPermissions.Pages_ExerciseTypes_Delete, L("DeleteExerciseType"));

            var bcPlans = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCPlans, L("BCPlans"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcPlans.CreateChildPermission(AppPermissions.Pages_BCPlans_Create, L("CreateNewBCPlan"));
            bcPlans.CreateChildPermission(AppPermissions.Pages_BCPlans_Edit, L("EditBCPlan"));
            bcPlans.CreateChildPermission(AppPermissions.Pages_BCPlans_Delete, L("DeleteBCPlan"));

            var bcRevoveryStrategies = businessImpacts.CreateChildPermission(AppPermissions.Pages_BCRevoveryStrategies, L("BCRevoveryStrategies"), featureDependency: new SimpleFeatureDependency(AppFeatures.BCM));
            bcRevoveryStrategies.CreateChildPermission(AppPermissions.Pages_BCRevoveryStrategies_Create, L("CreateNewBCRevoveryStrategy"));
            bcRevoveryStrategies.CreateChildPermission(AppPermissions.Pages_BCRevoveryStrategies_Edit, L("EditBCRevoveryStrategy"));
            bcRevoveryStrategies.CreateChildPermission(AppPermissions.Pages_BCRevoveryStrategies_Delete, L("DeleteBCRevoveryStrategy"));

            //var estimatesLossValues = pages.CreateChildPermission(AppPermissions.Pages_EstimatesLossValues, L("EstimatesLossValues"));
            //estimatesLossValues.CreateChildPermission(AppPermissions.Pages_EstimatesLossValues_Create, L("CreateNewEstimatesLossValue"));
            //estimatesLossValues.CreateChildPermission(AppPermissions.Pages_EstimatesLossValues_Edit, L("EditEstimatesLossValue"));
            //estimatesLossValues.CreateChildPermission(AppPermissions.Pages_EstimatesLossValues_Delete, L("DeleteEstimatesLossValue"));

            //var dashboards = pages.CreateChildPermission(AppPermissions.Pages_Dashboards, L("Dashboards"));
            //dashboards.CreateChildPermission(AppPermissions.Pages_Dashboards_Create, L("CreateNewDashboard"));
            //dashboards.CreateChildPermission(AppPermissions.Pages_Dashboards_Edit, L("EditDashboard"));
            //dashboards.CreateChildPermission(AppPermissions.Pages_Dashboards_Delete, L("DeleteDashboard"));

            //var internalAuditActivityDepartments = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments, L("InternalAuditActivityDepartments"));
            //internalAuditActivityDepartments.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments_Create, L("CreateNewInternalAuditActivityDepartment"));
            //internalAuditActivityDepartments.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments_Edit, L("EditInternalAuditActivityDepartment"));
            //internalAuditActivityDepartments.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments_Delete, L("DeleteInternalAuditActivityDepartment"));

            //var internalAuditActivityDepartments = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments, L("InternalAuditActivityDepartments"));
            //internalAuditActivityDepartments.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments_Create, L("CreateNewInternalAuditActivityDepartment"));
            //internalAuditActivityDepartments.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments_Edit, L("EditInternalAuditActivityDepartment"));
            //internalAuditActivityDepartments.CreateChildPermission(AppPermissions.Pages_InternalAuditActivityDepartments_Delete, L("DeleteInternalAuditActivityDepartment"));

            //var trainingRequireds = pages.CreateChildPermission(AppPermissions.Pages_TrainingRequireds, L("TrainingRequireds"));
            //trainingRequireds.CreateChildPermission(AppPermissions.Pages_TrainingRequireds_Create, L("CreateNewTrainingRequired"));
            //trainingRequireds.CreateChildPermission(AppPermissions.Pages_TrainingRequireds_Edit, L("EditTrainingRequired"));
            //trainingRequireds.CreateChildPermission(AppPermissions.Pages_TrainingRequireds_Delete, L("DeleteTrainingRequired"));

            //var skillSetResults = pages.CreateChildPermission(AppPermissions.Pages_SkillSetResults, L("SkillSetResults"));
            //skillSetResults.CreateChildPermission(AppPermissions.Pages_SkillSetResults_Create, L("CreateNewSkillSetResult"));
            //skillSetResults.CreateChildPermission(AppPermissions.Pages_SkillSetResults_Edit, L("EditSkillSetResult"));
            //skillSetResults.CreateChildPermission(AppPermissions.Pages_SkillSetResults_Delete, L("DeleteSkillSetResult"));

            //var trainingRegisters = pages.CreateChildPermission(AppPermissions.Pages_TrainingRegisters, L("TrainingRegisters"));
            //trainingRegisters.CreateChildPermission(AppPermissions.Pages_TrainingRegisters_Create, L("CreateNewTrainingRegister"));
            //trainingRegisters.CreateChildPermission(AppPermissions.Pages_TrainingRegisters_Edit, L("EditTrainingRegister"));
            //trainingRegisters.CreateChildPermission(AppPermissions.Pages_TrainingRegisters_Delete, L("DeleteTrainingRegister"));

            //var trainingRegisters = pages.CreateChildPermission(AppPermissions.Pages_TrainingRegisters, L("TrainingRegisters"));
            //trainingRegisters.CreateChildPermission(AppPermissions.Pages_TrainingRegisters_Create, L("CreateNewTrainingRegister"));
            //trainingRegisters.CreateChildPermission(AppPermissions.Pages_TrainingRegisters_Edit, L("EditTrainingRegister"));
            //trainingRegisters.CreateChildPermission(AppPermissions.Pages_TrainingRegisters_Delete, L("DeleteTrainingRegister"));

            //var skillSetTrainings = pages.CreateChildPermission(AppPermissions.Pages_SkillSetTrainings, L("SkillSetTrainings"));
            //skillSetTrainings.CreateChildPermission(AppPermissions.Pages_SkillSetTrainings_Create, L("CreateNewSkillSetTraining"));
            //skillSetTrainings.CreateChildPermission(AppPermissions.Pages_SkillSetTrainings_Edit, L("EditSkillSetTraining"));
            //skillSetTrainings.CreateChildPermission(AppPermissions.Pages_SkillSetTrainings_Delete, L("DeleteSkillSetTraining"));

            //var skillSetRoles = pages.CreateChildPermission(AppPermissions.Pages_SkillSetRoles, L("SkillSetRoles"));
            //skillSetRoles.CreateChildPermission(AppPermissions.Pages_SkillSetRoles_Create, L("CreateNewSkillSetRole"));
            //skillSetRoles.CreateChildPermission(AppPermissions.Pages_SkillSetRoles_Edit, L("EditSkillSetRole"));
            //skillSetRoles.CreateChildPermission(AppPermissions.Pages_SkillSetRoles_Delete, L("DeleteSkillSetRole"));

            var trainings = pages.CreateChildPermission(AppPermissions.Pages_Trainings, L("Trainings"), featureDependency: new SimpleFeatureDependency(AppFeatures.Training));
            trainings.CreateChildPermission(AppPermissions.Pages_Trainings_Create, L("CreateNewTraining"));
            trainings.CreateChildPermission(AppPermissions.Pages_Trainings_Edit, L("EditTraining"));
            trainings.CreateChildPermission(AppPermissions.Pages_Trainings_Delete, L("DeleteTraining"));

            var skillSets = trainings.CreateChildPermission(AppPermissions.Pages_SkillSets, L("SkillSets"), featureDependency: new SimpleFeatureDependency(AppFeatures.Training));
            skillSets.CreateChildPermission(AppPermissions.Pages_SkillSets_Create, L("CreateNewSkillSet"));
            skillSets.CreateChildPermission(AppPermissions.Pages_SkillSets_Edit, L("EditSkillSet"));
            skillSets.CreateChildPermission(AppPermissions.Pages_SkillSets_Delete, L("DeleteSkillSet"));

            var skillsetCategories = trainings.CreateChildPermission(AppPermissions.Pages_SkillsetCategories, L("SkillsetCategories"), featureDependency: new SimpleFeatureDependency(AppFeatures.Training));
            skillsetCategories.CreateChildPermission(AppPermissions.Pages_SkillsetCategories_Create, L("CreateNewSkillsetCategory"));
            skillsetCategories.CreateChildPermission(AppPermissions.Pages_SkillsetCategories_Edit, L("EditSkillsetCategory"));
            skillsetCategories.CreateChildPermission(AppPermissions.Pages_SkillsetCategories_Delete, L("DeleteSkillsetCategory"));

            //var locations = pages.CreateChildPermission(AppPermissions.Pages_Locations, L("Locations"));
            //locations.CreateChildPermission(AppPermissions.Pages_Locations_Create, L("CreateNewLocation"));
            //locations.CreateChildPermission(AppPermissions.Pages_Locations_Edit, L("EditLocation"));
            //locations.CreateChildPermission(AppPermissions.Pages_Locations_Delete, L("DeleteLocation"));

            //var kpiDashboardFilters = pages.CreateChildPermission(AppPermissions.Pages_KPIDashboardFilters, L("KPIDashboardFilters"));
            //kpiDashboardFilters.CreateChildPermission(AppPermissions.Pages_KPIDashboardFilters_Create, L("CreateNewKPIDashboardFilter"));
            //kpiDashboardFilters.CreateChildPermission(AppPermissions.Pages_KPIDashboardFilters_Edit, L("EditKPIDashboardFilter"));
            //kpiDashboardFilters.CreateChildPermission(AppPermissions.Pages_KPIDashboardFilters_Delete, L("DeleteKPIDashboardFilter"));

            var kpIs = pages.CreateChildPermission(AppPermissions.Pages_Administration_KPIs, L("KPIs"), featureDependency: new SimpleFeatureDependency(AppFeatures.KPIs));
            kpIs.CreateChildPermission(AppPermissions.Pages_Administration_KPIs_Create, L("CreateNewKPI"));
            kpIs.CreateChildPermission(AppPermissions.Pages_Administration_KPIs_Edit, L("EditKPI"));
            kpIs.CreateChildPermission(AppPermissions.Pages_Administration_KPIs_Delete, L("DeleteKPI"));

            var kpiCategories = kpIs.CreateChildPermission(AppPermissions.Pages_KPICategories, L("KPICategories"), featureDependency: new SimpleFeatureDependency(AppFeatures.KPIs));
            kpiCategories.CreateChildPermission(AppPermissions.Pages_KPICategories_Create, L("CreateNewKPICategory"));
            kpiCategories.CreateChildPermission(AppPermissions.Pages_KPICategories_Edit, L("EditKPICategory"));
            kpiCategories.CreateChildPermission(AppPermissions.Pages_KPICategories_Delete, L("DeleteKPICategory"));

            //var formFiles = pages.CreateChildPermission(AppPermissions.Pages_FormFiles, L("FormFiles"));
            //formFiles.CreateChildPermission(AppPermissions.Pages_FormFiles_Create, L("CreateNewFormFile"));
            //formFiles.CreateChildPermission(AppPermissions.Pages_FormFiles_Edit, L("EditFormFile"));
            //formFiles.CreateChildPermission(AppPermissions.Pages_FormFiles_Delete, L("DeleteFormFile"));

            //var formEntries = pages.CreateChildPermission(AppPermissions.Pages_FormEntries, L("FormEntries"));
            //formEntries.CreateChildPermission(AppPermissions.Pages_FormEntries_Create, L("CreateNewFormEntry"));
            //formEntries.CreateChildPermission(AppPermissions.Pages_FormEntries_Edit, L("EditFormEntry"));
            //formEntries.CreateChildPermission(AppPermissions.Pages_FormEntries_Delete, L("DeleteFormEntry"));

            var formBuilders = pages.CreateChildPermission(AppPermissions.Pages_FormBuilders, L("FormBuilders"), featureDependency: new SimpleFeatureDependency(AppFeatures.FormBuilder));
            formBuilders.CreateChildPermission(AppPermissions.Pages_FormBuilders_Create, L("CreateNewFormBuilder"));
            formBuilders.CreateChildPermission(AppPermissions.Pages_FormBuilders_Edit, L("EditFormBuilder"));
            formBuilders.CreateChildPermission(AppPermissions.Pages_FormBuilders_Delete, L("DeleteFormBuilder"));
            formBuilders.CreateChildPermission(AppPermissions.Pages_FormBuilders_Fill, L("FillFormBuilder"));
            formBuilders.CreateChildPermission(AppPermissions.Pages_FormBuilders_View, L("ViewFormBuilder"));

            var recordGroupTypes = formBuilders.CreateChildPermission(AppPermissions.Pages_RecordGroupTypes, L("RecordGroupTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.FormBuilder));
            recordGroupTypes.CreateChildPermission(AppPermissions.Pages_RecordGroupTypes_Create, L("CreateNewRecordGroupType"));
            recordGroupTypes.CreateChildPermission(AppPermissions.Pages_RecordGroupTypes_Edit, L("EditRecordGroupType"));
            recordGroupTypes.CreateChildPermission(AppPermissions.Pages_RecordGroupTypes_Delete, L("DeleteRecordGroupType"));

            var risks = pages.CreateChildPermission(AppPermissions.Pages_Risks, L("Risks"), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk));
            risks.CreateChildPermission(AppPermissions.Pages_Risks_Create, L("CreateNewRisk"));
            risks.CreateChildPermission(AppPermissions.Pages_Risks_Edit, L("EditRisk"));
            risks.CreateChildPermission(AppPermissions.Pages_Risks_Delete, L("DeleteRisk"));

            var riskChangeReasons = risks.CreateChildPermission(AppPermissions.Pages_RiskChangeReasons, L("RiskChangeReasons"), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk));
            riskChangeReasons.CreateChildPermission(AppPermissions.Pages_RiskChangeReasons_Create, L("CreateNewRiskChangeReason"));
            riskChangeReasons.CreateChildPermission(AppPermissions.Pages_RiskChangeReasons_Edit, L("EditRiskChangeReason"));
            riskChangeReasons.CreateChildPermission(AppPermissions.Pages_RiskChangeReasons_Delete, L("DeleteRiskChangeReason"));

            var riskImpacts = risks.CreateChildPermission(AppPermissions.Pages_RiskImpacts, L("RiskImpacts"), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk));
            riskImpacts.CreateChildPermission(AppPermissions.Pages_RiskImpacts_Create, L("CreateNewRiskImpact"));
            riskImpacts.CreateChildPermission(AppPermissions.Pages_RiskImpacts_Edit, L("EditRiskImpact"));
            riskImpacts.CreateChildPermission(AppPermissions.Pages_RiskImpacts_Delete, L("DeleteRiskImpact"));

            var riskCategories = risks.CreateChildPermission(AppPermissions.Pages_RiskCategories, L("RiskCategories"));
            riskCategories.CreateChildPermission(AppPermissions.Pages_RiskCategories_Create, L("CreateNewRiskCategory"));
            riskCategories.CreateChildPermission(AppPermissions.Pages_RiskCategories_Edit, L("EditRiskCategory"));
            riskCategories.CreateChildPermission(AppPermissions.Pages_RiskCategories_Delete, L("DeleteRiskCategory"));

            var riskMatrixes = risks.CreateChildPermission(AppPermissions.Pages_RiskMatrixes, L("RiskMatrixes"), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk));
            riskMatrixes.CreateChildPermission(AppPermissions.Pages_RiskMatrixes_Create, L("CreateNewRiskMatrix"));
            riskMatrixes.CreateChildPermission(AppPermissions.Pages_RiskMatrixes_Edit, L("EditRiskMatrix"));
            riskMatrixes.CreateChildPermission(AppPermissions.Pages_RiskMatrixes_Delete, L("DeleteRiskMatrix"));

            var estimatedLossValues = risks.CreateChildPermission(AppPermissions.Pages_EstimatedLossValues, L("EstimatedLossValues"), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk));
            estimatedLossValues.CreateChildPermission(AppPermissions.Pages_EstimatedLossValues_Create, L("CreateNewEstimatedLossValue"));
            estimatedLossValues.CreateChildPermission(AppPermissions.Pages_EstimatedLossValues_Edit, L("EditEstimatedLossValue"));
            estimatedLossValues.CreateChildPermission(AppPermissions.Pages_EstimatedLossValues_Delete, L("DeleteEstimatedLossValue"));

            var ermAssessments = risks.CreateChildPermission(AppPermissions.Pages_ERMCapabilityAssessment, L("ERMAssessments"), featureDependency: new SimpleFeatureDependency(AppFeatures.Risk));
            ermAssessments.CreateChildPermission(AppPermissions.Pages_ERMCapabilityAssessment_Create, L("CreateNewERMAssessment"));
            ermAssessments.CreateChildPermission(AppPermissions.Pages_ERMCapabilityAssessment_Edit, L("EditERMAssessment"));
            ermAssessments.CreateChildPermission(AppPermissions.Pages_ERMCapabilityAssessment_Delete, L("DeleteERMAssessment"));
            //var applicationReminders = pages.CreateChildPermission(AppPermissions.Pages_ApplicationReminders, L("ApplicationReminders"));
            //applicationReminders.CreateChildPermission(AppPermissions.Pages_ApplicationReminders_Create, L("CreateNewApplicationReminder"));
            //applicationReminders.CreateChildPermission(AppPermissions.Pages_ApplicationReminders_Edit, L("EditApplicationReminder"));
            //applicationReminders.CreateChildPermission(AppPermissions.Pages_ApplicationReminders_Delete, L("DeleteApplicationReminder"));

            //var projectFileWorkflows = pages.CreateChildPermission(AppPermissions.Pages_ProjectFileWorkflows, L("ProjectFileWorkflows"));
            //projectFileWorkflows.CreateChildPermission(AppPermissions.Pages_ProjectFileWorkflows_Create, L("CreateNewProjectFileWorkflow"));
            //projectFileWorkflows.CreateChildPermission(AppPermissions.Pages_ProjectFileWorkflows_Edit, L("EditProjectFileWorkflow"));
            //projectFileWorkflows.CreateChildPermission(AppPermissions.Pages_ProjectFileWorkflows_Delete, L("DeleteProjectFileWorkflow"));

            //var calenderEvents = pages.CreateChildPermission(AppPermissions.Pages_CalenderEvents, L("CalenderEvents"));
            //calenderEvents.CreateChildPermission(AppPermissions.Pages_CalenderEvents_Create, L("CreateNewCalenderEvent"));
            //calenderEvents.CreateChildPermission(AppPermissions.Pages_CalenderEvents_Edit, L("EditCalenderEvent"));
            //calenderEvents.CreateChildPermission(AppPermissions.Pages_CalenderEvents_Delete, L("DeleteCalenderEvent"));

            //var weekdays = pages.CreateChildPermission(AppPermissions.Pages_Weekdays, L("Weekdays"));
            //weekdays.CreateChildPermission(AppPermissions.Pages_Weekdays_Create, L("CreateNewWeekday"));
            //weekdays.CreateChildPermission(AppPermissions.Pages_Weekdays_Edit, L("EditWeekday"));
            //weekdays.CreateChildPermission(AppPermissions.Pages_Weekdays_Delete, L("DeleteWeekday"));

            //var projectFiles = pages.CreateChildPermission(AppPermissions.Pages_ProjectFiles, L("ProjectFiles"));
            //projectFiles.CreateChildPermission(AppPermissions.Pages_ProjectFiles_Create, L("CreateNewProjectFile"));
            //projectFiles.CreateChildPermission(AppPermissions.Pages_ProjectFiles_Edit, L("EditProjectFile"));
            //projectFiles.CreateChildPermission(AppPermissions.Pages_ProjectFiles_Delete, L("DeleteProjectFile"));

            //var projectTags = pages.CreateChildPermission(AppPermissions.Pages_ProjectTags, L("ProjectTags"));
            //projectTags.CreateChildPermission(AppPermissions.Pages_ProjectTags_Create, L("CreateNewProjectTag"));
            //projectTags.CreateChildPermission(AppPermissions.Pages_ProjectTags_Edit, L("EditProjectTag"));
            //projectTags.CreateChildPermission(AppPermissions.Pages_ProjectTags_Delete, L("DeleteProjectTag"));

            //var projectDependencies = pages.CreateChildPermission(AppPermissions.Pages_ProjectDependencies, L("ProjectDependencies"));
            //projectDependencies.CreateChildPermission(AppPermissions.Pages_ProjectDependencies_Create, L("CreateNewProjectDependency"));
            //projectDependencies.CreateChildPermission(AppPermissions.Pages_ProjectDependencies_Edit, L("EditProjectDependency"));
            //projectDependencies.CreateChildPermission(AppPermissions.Pages_ProjectDependencies_Delete, L("DeleteProjectDependency"));

            //var taskDependencies = pages.CreateChildPermission(AppPermissions.Pages_TaskDependencies, L("TaskDependencies"));
            //taskDependencies.CreateChildPermission(AppPermissions.Pages_TaskDependencies_Create, L("CreateNewTaskDependency"));
            //taskDependencies.CreateChildPermission(AppPermissions.Pages_TaskDependencies_Edit, L("EditTaskDependency"));
            //taskDependencies.CreateChildPermission(AppPermissions.Pages_TaskDependencies_Delete, L("DeleteTaskDependency"));

            //var todoAssignees = pages.CreateChildPermission(AppPermissions.Pages_TodoAssignees, L("TodoAssignees"));
            //todoAssignees.CreateChildPermission(AppPermissions.Pages_TodoAssignees_Create, L("CreateNewTodoAssignee"));
            //todoAssignees.CreateChildPermission(AppPermissions.Pages_TodoAssignees_Edit, L("EditTodoAssignee"));
            //todoAssignees.CreateChildPermission(AppPermissions.Pages_TodoAssignees_Delete, L("DeleteTodoAssignee"));

            //var projectAssignees = pages.CreateChildPermission(AppPermissions.Pages_ProjectAssignees, L("ProjectAssignees"));
            //projectAssignees.CreateChildPermission(AppPermissions.Pages_ProjectAssignees_Create, L("CreateNewProjectAssignee"));
            //projectAssignees.CreateChildPermission(AppPermissions.Pages_ProjectAssignees_Edit, L("EditProjectAssignee"));
            //projectAssignees.CreateChildPermission(AppPermissions.Pages_ProjectAssignees_Delete, L("DeleteProjectAssignee"));

            var projects = pages.CreateChildPermission(AppPermissions.Pages_Projects, L("Projects"), featureDependency: new SimpleFeatureDependency(AppFeatures.WorkManagement));
            projects.CreateChildPermission(AppPermissions.Pages_Projects_Create, L("CreateNewProject"));
            projects.CreateChildPermission(AppPermissions.Pages_Projects_Edit, L("EditProject"));
            projects.CreateChildPermission(AppPermissions.Pages_Projects_Delete, L("DeleteProject"));

            //var incidentResponces = pages.CreateChildPermission(AppPermissions.Pages_IncidentResponces, L("IncidentResponces"));
            //incidentResponces.CreateChildPermission(AppPermissions.Pages_IncidentResponces_Create, L("CreateNewIncidentResponce"));
            //incidentResponces.CreateChildPermission(AppPermissions.Pages_IncidentResponces_Edit, L("EditIncidentResponce"));
            //incidentResponces.CreateChildPermission(AppPermissions.Pages_IncidentResponces_Delete, L("DeleteIncidentResponce"));

            //var incidentFiles = pages.CreateChildPermission(AppPermissions.Pages_IncidentFiles, L("IncidentFiles"));
            //incidentFiles.CreateChildPermission(AppPermissions.Pages_IncidentFiles_Create, L("CreateNewIncidentFile"));
            //incidentFiles.CreateChildPermission(AppPermissions.Pages_IncidentFiles_Edit, L("EditIncidentFile"));
            //incidentFiles.CreateChildPermission(AppPermissions.Pages_IncidentFiles_Delete, L("DeleteIncidentFile"));

            //var analyticsTwelveDetails = pages.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelveDetails, L("AnalyticsTwelveDetails"));
            //analyticsTwelveDetails.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelveDetails_Create, L("CreateNewAnalyticsTwelveDetail"));
            //analyticsTwelveDetails.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelveDetails_Edit, L("EditAnalyticsTwelveDetail"));
            //analyticsTwelveDetails.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelveDetails_Delete, L("DeleteAnalyticsTwelveDetail"));

            var analyticsTwelves = pages.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelves, L("AnalyticsTwelves"), featureDependency: new SimpleFeatureDependency(AppFeatures.DataVisualization));
            analyticsTwelves.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelves_Create, L("CreateNewAnalyticsTwelve"));
            analyticsTwelves.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelves_Edit, L("EditAnalyticsTwelve"));
            analyticsTwelves.CreateChildPermission(AppPermissions.Pages_AnalyticsTwelves_Delete, L("DeleteAnalyticsTwelve"));

            //var analyticReportDetails = pages.CreateChildPermission(AppPermissions.Pages_AnalyticReportDetails, L("AnalyticReportDetails"));
            //analyticReportDetails.CreateChildPermission(AppPermissions.Pages_AnalyticReportDetails_Create, L("CreateNewAnalyticReportDetail"));
            //analyticReportDetails.CreateChildPermission(AppPermissions.Pages_AnalyticReportDetails_Edit, L("EditAnalyticReportDetail"));
            //analyticReportDetails.CreateChildPermission(AppPermissions.Pages_AnalyticReportDetails_Delete, L("DeleteAnalyticReportDetail"));

            //var analyticReports = pages.CreateChildPermission(AppPermissions.Pages_AnalyticReports, L("AnalyticReports"));
            //analyticReports.CreateChildPermission(AppPermissions.Pages_AnalyticReports_Create, L("CreateNewAnalyticReport"));
            //analyticReports.CreateChildPermission(AppPermissions.Pages_AnalyticReports_Edit, L("EditAnalyticReport"));
            //analyticReports.CreateChildPermission(AppPermissions.Pages_AnalyticReports_Delete, L("DeleteAnalyticReport"));

            //var anayticsCategories = pages.CreateChildPermission(AppPermissions.Pages_AnayticsCategories, L("AnayticsCategories"));
            //anayticsCategories.CreateChildPermission(AppPermissions.Pages_AnayticsCategories_Create, L("CreateNewAnayticsCategory"));
            //anayticsCategories.CreateChildPermission(AppPermissions.Pages_AnayticsCategories_Edit, L("EditAnayticsCategory"));
            //anayticsCategories.CreateChildPermission(AppPermissions.Pages_AnayticsCategories_Delete, L("DeleteAnayticsCategory"));

            //var incidentHarms = pages.CreateChildPermission(AppPermissions.Pages_IncidentHarms, L("IncidentHarms"));
            //incidentHarms.CreateChildPermission(AppPermissions.Pages_IncidentHarms_Create, L("CreateNewIncidentHarm"));
            //incidentHarms.CreateChildPermission(AppPermissions.Pages_IncidentHarms_Edit, L("EditIncidentHarm"));
            //incidentHarms.CreateChildPermission(AppPermissions.Pages_IncidentHarms_Delete, L("DeleteIncidentHarm"));

            //var linkedObjectives = pages.CreateChildPermission(AppPermissions.Pages_LinkedObjectives, L("LinkedObjectives"));
            //linkedObjectives.CreateChildPermission(AppPermissions.Pages_LinkedObjectives_Create, L("CreateNewLinkedObjective"));
            //linkedObjectives.CreateChildPermission(AppPermissions.Pages_LinkedObjectives_Edit, L("EditLinkedObjective"));
            //linkedObjectives.CreateChildPermission(AppPermissions.Pages_LinkedObjectives_Delete, L("DeleteLinkedObjective"));

            //pages.CreateChildPermission(AppPermissions.Pages_Workflows, L("Workflows"));

            //var keyResults = pages.CreateChildPermission(AppPermissions.Pages_KeyResults, L("KeyResults"));
            //keyResults.CreateChildPermission(AppPermissions.Pages_KeyResults_Create, L("CreateNewKeyResults"));
            //keyResults.CreateChildPermission(AppPermissions.Pages_KeyResults_Edit, L("EditKeyResults"));
            //keyResults.CreateChildPermission(AppPermissions.Pages_KeyResults_Delete, L("DeleteKeyResults"));

            //var linkedCorporateObjectives = pages.CreateChildPermission(AppPermissions.Pages_LinkedCorporateObjectives, L("LinkedCorporateObjectives"));
            //linkedCorporateObjectives.CreateChildPermission(AppPermissions.Pages_LinkedCorporateObjectives_Create, L("CreateNewLinkedCorporateObjective"));
            //linkedCorporateObjectives.CreateChildPermission(AppPermissions.Pages_LinkedCorporateObjectives_Edit, L("EditLinkedCorporateObjective"));
            //linkedCorporateObjectives.CreateChildPermission(AppPermissions.Pages_LinkedCorporateObjectives_Delete, L("DeleteLinkedCorporateObjective"));

            //var corporateObjectives = pages.CreateChildPermission(AppPermissions.Pages_CorporateObjectives, L("CorporateObjectives"));
            //corporateObjectives.CreateChildPermission(AppPermissions.Pages_CorporateObjectives_Create, L("CreateNewCorporateObjective"));
            //corporateObjectives.CreateChildPermission(AppPermissions.Pages_CorporateObjectives_Edit, L("EditCorporateObjective"));
            //corporateObjectives.CreateChildPermission(AppPermissions.Pages_CorporateObjectives_Delete, L("DeleteCorporateObjective"));

            //var incidentResponces = pages.CreateChildPermission(AppPermissions.Pages_IncidentResponces, L("IncidentResponces"));
            //incidentResponces.CreateChildPermission(AppPermissions.Pages_IncidentResponces_Create, L("CreateNewIncidentResponce"));
            //incidentResponces.CreateChildPermission(AppPermissions.Pages_IncidentResponces_Edit, L("EditIncidentResponce"));
            //incidentResponces.CreateChildPermission(AppPermissions.Pages_IncidentResponces_Delete, L("DeleteIncidentResponce"));

            //var incidentUnsafePractices = pages.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePractices, L("IncidentUnsafePractices"));
            //incidentUnsafePractices.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePractices_Create, L("CreateNewIncidentUnsafePractice"));
            //incidentUnsafePractices.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePractices_Edit, L("EditIncidentUnsafePractice"));
            //incidentUnsafePractices.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePractices_Delete, L("DeleteIncidentUnsafePractice"));

            //var incidentUnsafeWorkplaces = pages.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeWorkplaces, L("IncidentUnsafeWorkplaces"));
            //incidentUnsafeWorkplaces.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeWorkplaces_Create, L("CreateNewIncidentUnsafeWorkplace"));
            //incidentUnsafeWorkplaces.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeWorkplaces_Edit, L("EditIncidentUnsafeWorkplace"));
            //incidentUnsafeWorkplaces.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeWorkplaces_Delete, L("DeleteIncidentUnsafeWorkplace"));

            //var incidentInjuryTreatments = pages.CreateChildPermission(AppPermissions.Pages_IncidentInjuryTreatments, L("IncidentInjuryTreatments"));
            //incidentInjuryTreatments.CreateChildPermission(AppPermissions.Pages_IncidentInjuryTreatments_Create, L("CreateNewIncidentInjuryTreatment"));
            //incidentInjuryTreatments.CreateChildPermission(AppPermissions.Pages_IncidentInjuryTreatments_Edit, L("EditIncidentInjuryTreatment"));
            //incidentInjuryTreatments.CreateChildPermission(AppPermissions.Pages_IncidentInjuryTreatments_Delete, L("DeleteIncidentInjuryTreatment"));

            //var incidentinjuryNatures = pages.CreateChildPermission(AppPermissions.Pages_IncidentinjuryNatures, L("IncidentinjuryNatures"));
            //incidentinjuryNatures.CreateChildPermission(AppPermissions.Pages_IncidentinjuryNatures_Create, L("CreateNewIncidentinjuryNature"));
            //incidentinjuryNatures.CreateChildPermission(AppPermissions.Pages_IncidentinjuryNatures_Edit, L("EditIncidentinjuryNature"));
            //incidentinjuryNatures.CreateChildPermission(AppPermissions.Pages_IncidentinjuryNatures_Delete, L("DeleteIncidentinjuryNature"));

            //var incidentInjusryBodyParts = pages.CreateChildPermission(AppPermissions.Pages_IncidentInjusryBodyParts, L("IncidentInjusryBodyParts"));
            //incidentInjusryBodyParts.CreateChildPermission(AppPermissions.Pages_IncidentInjusryBodyParts_Create, L("CreateNewIncidentInjusryBodyPart"));
            //incidentInjusryBodyParts.CreateChildPermission(AppPermissions.Pages_IncidentInjusryBodyParts_Edit, L("EditIncidentInjusryBodyPart"));
            //incidentInjusryBodyParts.CreateChildPermission(AppPermissions.Pages_IncidentInjusryBodyParts_Delete, L("DeleteIncidentInjusryBodyPart"));

            //var incidentInjuries = pages.CreateChildPermission(AppPermissions.Pages_IncidentInjuries, L("IncidentInjuries"));
            //incidentInjuries.CreateChildPermission(AppPermissions.Pages_IncidentInjuries_Create, L("CreateNewIncidentInjury"));
            //incidentInjuries.CreateChildPermission(AppPermissions.Pages_IncidentInjuries_Edit, L("EditIncidentInjury"));
            //incidentInjuries.CreateChildPermission(AppPermissions.Pages_IncidentInjuries_Delete, L("DeleteIncidentInjury"));

            //var incidentVehicleDamages = pages.CreateChildPermission(AppPermissions.Pages_IncidentVehicleDamages, L("IncidentVehicleDamages"));
            //incidentVehicleDamages.CreateChildPermission(AppPermissions.Pages_IncidentVehicleDamages_Create, L("CreateNewIncidentVehicleDamage"));
            //incidentVehicleDamages.CreateChildPermission(AppPermissions.Pages_IncidentVehicleDamages_Edit, L("EditIncidentVehicleDamage"));
            //incidentVehicleDamages.CreateChildPermission(AppPermissions.Pages_IncidentVehicleDamages_Delete, L("DeleteIncidentVehicleDamage"));

            //var incidentVehicles = pages.CreateChildPermission(AppPermissions.Pages_IncidentVehicles, L("IncidentVehicles"));
            //incidentVehicles.CreateChildPermission(AppPermissions.Pages_IncidentVehicles_Create, L("CreateNewIncidentVehicle"));
            //incidentVehicles.CreateChildPermission(AppPermissions.Pages_IncidentVehicles_Edit, L("EditIncidentVehicle"));
            //incidentVehicles.CreateChildPermission(AppPermissions.Pages_IncidentVehicles_Delete, L("DeleteIncidentVehicle"));

            //var incidentAssaults = pages.CreateChildPermission(AppPermissions.Pages_IncidentAssaults, L("IncidentAssaults"));
            //incidentAssaults.CreateChildPermission(AppPermissions.Pages_IncidentAssaults_Create, L("CreateNewIncidentAssault"));
            //incidentAssaults.CreateChildPermission(AppPermissions.Pages_IncidentAssaults_Edit, L("EditIncidentAssault"));
            //incidentAssaults.CreateChildPermission(AppPermissions.Pages_IncidentAssaults_Delete, L("DeleteIncidentAssault"));

            var organizationalCharts = pages.CreateChildPermission(AppPermissions.Pages_OrganizationalCharts, L("OrganizationalCharts"), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationChart));
            organizationalCharts.CreateChildPermission(AppPermissions.Pages_OrganizationalCharts_Create, L("CreateNewOrganizationalChart"));
            organizationalCharts.CreateChildPermission(AppPermissions.Pages_OrganizationalCharts_Edit, L("EditOrganizationalChart"));
            organizationalCharts.CreateChildPermission(AppPermissions.Pages_OrganizationalCharts_Delete, L("DeleteOrganizationalChart"));

            //var incidentEstimators = pages.CreateChildPermission(AppPermissions.Pages_IncidentEstimators, L("IncidentEstimators"));
            //incidentEstimators.CreateChildPermission(AppPermissions.Pages_IncidentEstimators_Create, L("CreateNewIncidentEstimator"));
            //incidentEstimators.CreateChildPermission(AppPermissions.Pages_IncidentEstimators_Edit, L("EditIncidentEstimator"));
            //incidentEstimators.CreateChildPermission(AppPermissions.Pages_IncidentEstimators_Delete, L("DeleteIncidentEstimator"));

            //var incidentOtherCosts = pages.CreateChildPermission(AppPermissions.Pages_IncidentOtherCosts, L("IncidentOtherCosts"));
            //incidentOtherCosts.CreateChildPermission(AppPermissions.Pages_IncidentOtherCosts_Create, L("CreateNewIncidentOtherCost"));
            //incidentOtherCosts.CreateChildPermission(AppPermissions.Pages_IncidentOtherCosts_Edit, L("EditIncidentOtherCost"));
            //incidentOtherCosts.CreateChildPermission(AppPermissions.Pages_IncidentOtherCosts_Delete, L("DeleteIncidentOtherCost"));

            //var incidendSubCosts = pages.CreateChildPermission(AppPermissions.Pages_IncidendSubCosts, L("IncidendSubCosts"));
            //incidendSubCosts.CreateChildPermission(AppPermissions.Pages_IncidendSubCosts_Create, L("CreateNewIncidendSubCost"));
            //incidendSubCosts.CreateChildPermission(AppPermissions.Pages_IncidendSubCosts_Edit, L("EditIncidendSubCost"));
            //incidendSubCosts.CreateChildPermission(AppPermissions.Pages_IncidendSubCosts_Delete, L("DeleteIncidendSubCost"));

            //var incidentCosts = pages.CreateChildPermission(AppPermissions.Pages_IncidentCosts, L("IncidentCosts"));
            //incidentCosts.CreateChildPermission(AppPermissions.Pages_IncidentCosts_Create, L("CreateNewIncidentCost"));
            //incidentCosts.CreateChildPermission(AppPermissions.Pages_IncidentCosts_Edit, L("EditIncidentCost"));
            //incidentCosts.CreateChildPermission(AppPermissions.Pages_IncidentCosts_Delete, L("DeleteIncidentCost"));

            //var countries = pages.CreateChildPermission(AppPermissions.Pages_Countries, L("Countries"));
            //countries.CreateChildPermission(AppPermissions.Pages_Countries_Create, L("CreateNewCountry"));
            //countries.CreateChildPermission(AppPermissions.Pages_Countries_Edit, L("EditCountry"));
            //countries.CreateChildPermission(AppPermissions.Pages_Countries_Delete, L("DeleteCountry"));

            //var currencies = pages.CreateChildPermission(AppPermissions.Pages_Currencies, L("Currencies"));
            //currencies.CreateChildPermission(AppPermissions.Pages_Currencies_Create, L("CreateNewCurrency"));
            //currencies.CreateChildPermission(AppPermissions.Pages_Currencies_Edit, L("EditCurrency"));
            //currencies.CreateChildPermission(AppPermissions.Pages_Currencies_Delete, L("DeleteCurrency"));

            //var suggestedChanges = pages.CreateChildPermission(AppPermissions.Pages_SuggestedChanges, L("SuggestedChanges"));
            //suggestedChanges.CreateChildPermission(AppPermissions.Pages_SuggestedChanges_Create, L("CreateNewSuggestedChange"));
            //suggestedChanges.CreateChildPermission(AppPermissions.Pages_SuggestedChanges_Edit, L("EditSuggestedChange"));
            //suggestedChanges.CreateChildPermission(AppPermissions.Pages_SuggestedChanges_Delete, L("DeleteSuggestedChange"));

            //var incidentAnalysises = pages.CreateChildPermission(AppPermissions.Pages_IncidentAnalysises, L("IncidentAnalysises"));
            //incidentAnalysises.CreateChildPermission(AppPermissions.Pages_IncidentAnalysises_Create, L("CreateNewIncidentAnalysis"));
            //incidentAnalysises.CreateChildPermission(AppPermissions.Pages_IncidentAnalysises_Edit, L("EditIncidentAnalysis"));
            //incidentAnalysises.CreateChildPermission(AppPermissions.Pages_IncidentAnalysises_Delete, L("DeleteIncidentAnalysis"));

            //var incidentSubCategories = pages.CreateChildPermission(AppPermissions.Pages_IncidentSubCategories, L("IncidentSubCategories"));
            //incidentSubCategories.CreateChildPermission(AppPermissions.Pages_IncidentSubCategories_Create, L("CreateNewIncidentSubCategory"));
            //incidentSubCategories.CreateChildPermission(AppPermissions.Pages_IncidentSubCategories_Edit, L("EditIncidentSubCategory"));
            //incidentSubCategories.CreateChildPermission(AppPermissions.Pages_IncidentSubCategories_Delete, L("DeleteIncidentSubCategory"));

            //var hseSubs = pages.CreateChildPermission(AppPermissions.Pages_HSESubs, L("HSESubs"));
            //hseSubs.CreateChildPermission(AppPermissions.Pages_HSESubs_Create, L("CreateNewHSESub"));
            //hseSubs.CreateChildPermission(AppPermissions.Pages_HSESubs_Edit, L("EditHSESub"));
            //hseSubs.CreateChildPermission(AppPermissions.Pages_HSESubs_Delete, L("DeleteHSESub"));

            //var hseMains = pages.CreateChildPermission(AppPermissions.Pages_HSEMains, L("HSEMains"));
            //hseMains.CreateChildPermission(AppPermissions.Pages_HSEMains_Create, L("CreateNewHSEMain"));
            //hseMains.CreateChildPermission(AppPermissions.Pages_HSEMains_Edit, L("EditHSEMain"));
            //hseMains.CreateChildPermission(AppPermissions.Pages_HSEMains_Delete, L("DeleteHSEMain"));

            //var hseSites = pages.CreateChildPermission(AppPermissions.Pages_HSESites, L("HSESites"));
            //hseSites.CreateChildPermission(AppPermissions.Pages_HSESites_Create, L("CreateNewHSESite"));
            //hseSites.CreateChildPermission(AppPermissions.Pages_HSESites_Edit, L("EditHSESite"));
            //hseSites.CreateChildPermission(AppPermissions.Pages_HSESites_Delete, L("DeleteHSESite"));

            //var hseCategories = pages.CreateChildPermission(AppPermissions.Pages_HSECategories, L("HSECategories"));
            //hseCategories.CreateChildPermission(AppPermissions.Pages_HSECategories_Create, L("CreateNewHSECategory"));
            //hseCategories.CreateChildPermission(AppPermissions.Pages_HSECategories_Edit, L("EditHSECategory"));
            //hseCategories.CreateChildPermission(AppPermissions.Pages_HSECategories_Delete, L("DeleteHSECategory"));

            //var fiveWhies = pages.CreateChildPermission(AppPermissions.Pages_FiveWhies, L("FiveWhies"));
            //fiveWhies.CreateChildPermission(AppPermissions.Pages_FiveWhies_Create, L("CreateNewFiveWhy"));
            //fiveWhies.CreateChildPermission(AppPermissions.Pages_FiveWhies_Edit, L("EditFiveWhy"));
            //fiveWhies.CreateChildPermission(AppPermissions.Pages_FiveWhies_Delete, L("DeleteFiveWhy"));

            //var documentActivities = pages.CreateChildPermission(AppPermissions.Pages_DocumentActivities, L("DocumentActivities"));
            //documentActivities.CreateChildPermission(AppPermissions.Pages_DocumentActivities_Create, L("CreateNewDocumentActivity"));
            //documentActivities.CreateChildPermission(AppPermissions.Pages_DocumentActivities_Edit, L("EditDocumentActivity"));
            //documentActivities.CreateChildPermission(AppPermissions.Pages_DocumentActivities_Delete, L("DeleteDocumentActivity"));

            //var documentProcesses = pages.CreateChildPermission(AppPermissions.Pages_DocumentProcesses, L("DocumentProcesses"));
            //documentProcesses.CreateChildPermission(AppPermissions.Pages_DocumentProcesses_Create, L("CreateNewDocumentProcess"));
            //documentProcesses.CreateChildPermission(AppPermissions.Pages_DocumentProcesses_Edit, L("EditDocumentProcess"));
            //documentProcesses.CreateChildPermission(AppPermissions.Pages_DocumentProcesses_Delete, L("DeleteDocumentProcess"));

            var taskPriorities = pages.CreateChildPermission(AppPermissions.Pages_TaskPriorities, L("TaskPriorities"), featureDependency: new SimpleFeatureDependency(AppFeatures.WorkManagement));
            taskPriorities.CreateChildPermission(AppPermissions.Pages_TaskPriorities_Create, L("CreateNewTaskPriority"));
            taskPriorities.CreateChildPermission(AppPermissions.Pages_TaskPriorities_Edit, L("EditTaskPriority"));
            taskPriorities.CreateChildPermission(AppPermissions.Pages_TaskPriorities_Delete, L("DeleteTaskPriority"));

            //var taskStatuses = pages.CreateChildPermission(AppPermissions.Pages_TaskStatuses, L("TaskStatuses"));
            //taskStatuses.CreateChildPermission(AppPermissions.Pages_TaskStatuses_Create, L("CreateNewTaskStatus"));
            //taskStatuses.CreateChildPermission(AppPermissions.Pages_TaskStatuses_Edit, L("EditTaskStatus"));
            //taskStatuses.CreateChildPermission(AppPermissions.Pages_TaskStatuses_Delete, L("DeleteTaskStatus"));

            //var projectBudgets = pages.CreateChildPermission(AppPermissions.Pages_ProjectBudgets, L("ProjectBudgets"));
            //projectBudgets.CreateChildPermission(AppPermissions.Pages_ProjectBudgets_Create, L("CreateNewProjectBudget"));
            //projectBudgets.CreateChildPermission(AppPermissions.Pages_ProjectBudgets_Edit, L("EditProjectBudget"));
            //projectBudgets.CreateChildPermission(AppPermissions.Pages_ProjectBudgets_Delete, L("DeleteProjectBudget"));

            //var auditFindings = pages.CreateChildPermission(AppPermissions.Pages_AuditFindings, L("AuditFindings"));
            //auditFindings.CreateChildPermission(AppPermissions.Pages_AuditFindings_Create, L("CreateNewAuditFinding"));
            //auditFindings.CreateChildPermission(AppPermissions.Pages_AuditFindings_Edit, L("EditAuditFinding"));
            //auditFindings.CreateChildPermission(AppPermissions.Pages_AuditFindings_Delete, L("DeleteAuditFinding"));

            var managementOfChanges = pages.CreateChildPermission(AppPermissions.Pages_ManagementOfChanges, L("ManagementOfChanges"), featureDependency: new SimpleFeatureDependency(AppFeatures.MOC));
            managementOfChanges.CreateChildPermission(AppPermissions.Pages_ManagementOfChanges_Create, L("CreateNewManagementOfChange"));
            managementOfChanges.CreateChildPermission(AppPermissions.Pages_ManagementOfChanges_Edit, L("EditManagementOfChange"));
            managementOfChanges.CreateChildPermission(AppPermissions.Pages_ManagementOfChanges_Delete, L("DeleteManagementOfChange"));

            var typeOfChanges = managementOfChanges.CreateChildPermission(AppPermissions.Pages_TypeOfChanges, L("TypeOfChanges"), featureDependency: new SimpleFeatureDependency(AppFeatures.MOC));
            typeOfChanges.CreateChildPermission(AppPermissions.Pages_TypeOfChanges_Create, L("CreateNewTypeOfChange"));
            typeOfChanges.CreateChildPermission(AppPermissions.Pages_TypeOfChanges_Edit, L("EditTypeOfChange"));
            typeOfChanges.CreateChildPermission(AppPermissions.Pages_TypeOfChanges_Delete, L("DeleteTypeOfChange"));

            var mocSubCategories = managementOfChanges.CreateChildPermission(AppPermissions.Pages_MOCSubCategories, L("MOCSubCategories"));
            mocSubCategories.CreateChildPermission(AppPermissions.Pages_MOCSubCategories_Create, L("CreateNewMOCSubCategory"));
            mocSubCategories.CreateChildPermission(AppPermissions.Pages_MOCSubCategories_Edit, L("EditMOCSubCategory"));
            mocSubCategories.CreateChildPermission(AppPermissions.Pages_MOCSubCategories_Delete, L("DeleteMOCSubCategory"));

            var mocCategories = managementOfChanges.CreateChildPermission(AppPermissions.Pages_MOCCategories, L("MOCCategories"));
            mocCategories.CreateChildPermission(AppPermissions.Pages_MOCCategories_Create, L("CreateNewMOCCategory"));
            mocCategories.CreateChildPermission(AppPermissions.Pages_MOCCategories_Edit, L("EditMOCCategory"));
            mocCategories.CreateChildPermission(AppPermissions.Pages_MOCCategories_Delete, L("DeleteMOCCategory"));

            //var correctiveActionFiles = pages.CreateChildPermission(AppPermissions.Pages_CorrectiveActionFiles, L("CorrectiveActionFiles"));
            //correctiveActionFiles.CreateChildPermission(AppPermissions.Pages_CorrectiveActionFiles_Create, L("CreateNewCorrectiveActionFile"));
            //correctiveActionFiles.CreateChildPermission(AppPermissions.Pages_CorrectiveActionFiles_Edit, L("EditCorrectiveActionFile"));
            //correctiveActionFiles.CreateChildPermission(AppPermissions.Pages_CorrectiveActionFiles_Delete, L("DeleteCorrectiveActionFile"));

            //var rcaProposedPersons = pages.CreateChildPermission(AppPermissions.Pages_RCAProposedPersons, L("RCAProposedPersons"));
            //rcaProposedPersons.CreateChildPermission(AppPermissions.Pages_RCAProposedPersons_Create, L("CreateNewRCAProposedPerson"));
            //rcaProposedPersons.CreateChildPermission(AppPermissions.Pages_RCAProposedPersons_Edit, L("EditRCAProposedPerson"));
            //rcaProposedPersons.CreateChildPermission(AppPermissions.Pages_RCAProposedPersons_Delete, L("DeleteRCAProposedPerson"));

            //var proposedActionCommunicates = pages.CreateChildPermission(AppPermissions.Pages_ProposedActionCommunicates, L("ProposedActionCommunicates"));
            //proposedActionCommunicates.CreateChildPermission(AppPermissions.Pages_ProposedActionCommunicates_Create, L("CreateNewProposedActionCommunicate"));
            //proposedActionCommunicates.CreateChildPermission(AppPermissions.Pages_ProposedActionCommunicates_Edit, L("EditProposedActionCommunicate"));
            //proposedActionCommunicates.CreateChildPermission(AppPermissions.Pages_ProposedActionCommunicates_Delete, L("DeleteProposedActionCommunicate"));

            //var rcaProposeds = pages.CreateChildPermission(AppPermissions.Pages_RCAProposeds, L("RCAProposeds"));
            //rcaProposeds.CreateChildPermission(AppPermissions.Pages_RCAProposeds_Create, L("CreateNewRCAProposed"));
            //rcaProposeds.CreateChildPermission(AppPermissions.Pages_RCAProposeds_Edit, L("EditRCAProposed"));
            //rcaProposeds.CreateChildPermission(AppPermissions.Pages_RCAProposeds_Delete, L("DeleteRCAProposed"));

            //var correctiveActionCommunicates = pages.CreateChildPermission(AppPermissions.Pages_CorrectiveActionCommunicates, L("CorrectiveActionCommunicates"));
            //correctiveActionCommunicates.CreateChildPermission(AppPermissions.Pages_CorrectiveActionCommunicates_Create, L("CreateNewCorrectiveActionCommunicate"));
            //correctiveActionCommunicates.CreateChildPermission(AppPermissions.Pages_CorrectiveActionCommunicates_Edit, L("EditCorrectiveActionCommunicate"));
            //correctiveActionCommunicates.CreateChildPermission(AppPermissions.Pages_CorrectiveActionCommunicates_Delete, L("DeleteCorrectiveActionCommunicate"));

            var correctiveActions = pages.CreateChildPermission(AppPermissions.Pages_CorrectiveActions, L("CorrectiveActions"), featureDependency: new SimpleFeatureDependency(AppFeatures.CorrectiveActions));
            correctiveActions.CreateChildPermission(AppPermissions.Pages_CorrectiveActions_Create, L("CreateNewCorrectiveAction"));
            correctiveActions.CreateChildPermission(AppPermissions.Pages_CorrectiveActions_Edit, L("EditCorrectiveAction"));
            correctiveActions.CreateChildPermission(AppPermissions.Pages_CorrectiveActions_Delete, L("DeleteCorrectiveAction"));

            //var ncSources = pages.CreateChildPermission(AppPermissions.Pages_NCSources, L("NCSources"));
            //ncSources.CreateChildPermission(AppPermissions.Pages_NCSources_Create, L("CreateNewNCSource"));
            //ncSources.CreateChildPermission(AppPermissions.Pages_NCSources_Edit, L("EditNCSource"));
            //ncSources.CreateChildPermission(AppPermissions.Pages_NCSources_Delete, L("DeleteNCSource"));

            //var testers = pages.CreateChildPermission(AppPermissions.Pages_Testers, L("Testers"));
            //testers.CreateChildPermission(AppPermissions.Pages_Testers_Create, L("CreateNewTester"));
            //testers.CreateChildPermission(AppPermissions.Pages_Testers_Edit, L("EditTester"));
            //testers.CreateChildPermission(AppPermissions.Pages_Testers_Delete, L("DeleteTester"));

            //var hazardResponsibilities = pages.CreateChildPermission(AppPermissions.Pages_HazardResponsibilities, L("HazardResponsibilities"));
            //hazardResponsibilities.CreateChildPermission(AppPermissions.Pages_HazardResponsibilities_Create, L("CreateNewHazardResponsibility"));
            //hazardResponsibilities.CreateChildPermission(AppPermissions.Pages_HazardResponsibilities_Edit, L("EditHazardResponsibility"));
            //hazardResponsibilities.CreateChildPermission(AppPermissions.Pages_HazardResponsibilities_Delete, L("DeleteHazardResponsibility"));

            //var legendKeys = pages.CreateChildPermission(AppPermissions.Pages_LegendKeys, L("LegendKeys"));
            //legendKeys.CreateChildPermission(AppPermissions.Pages_LegendKeys_Create, L("CreateNewLegendKey"));
            //legendKeys.CreateChildPermission(AppPermissions.Pages_LegendKeys_Edit, L("EditLegendKey"));
            //legendKeys.CreateChildPermission(AppPermissions.Pages_LegendKeys_Delete, L("DeleteLegendKey"));

            //var consequences = pages.CreateChildPermission(AppPermissions.Pages_Consequences, L("Consequences"));
            //consequences.CreateChildPermission(AppPermissions.Pages_Consequences_Create, L("CreateNewConsequence"));
            //consequences.CreateChildPermission(AppPermissions.Pages_Consequences_Edit, L("EditConsequence"));
            //consequences.CreateChildPermission(AppPermissions.Pages_Consequences_Delete, L("DeleteConsequence"));

            //var likelihoods = pages.CreateChildPermission(AppPermissions.Pages_Likelihoods, L("Likelihoods"));
            //likelihoods.CreateChildPermission(AppPermissions.Pages_Likelihoods_Create, L("CreateNewLikelihood"));
            //likelihoods.CreateChildPermission(AppPermissions.Pages_Likelihoods_Edit, L("EditLikelihood"));
            //likelihoods.CreateChildPermission(AppPermissions.Pages_Likelihoods_Delete, L("DeleteLikelihood"));

            //var weekdays = pages.CreateChildPermission(AppPermissions.Pages_Weekdays, L("Weekdays"));
            //weekdays.CreateChildPermission(AppPermissions.Pages_Weekdays_Create, L("CreateNewWeekday"));
            //weekdays.CreateChildPermission(AppPermissions.Pages_Weekdays_Edit, L("EditWeekday"));
            //weekdays.CreateChildPermission(AppPermissions.Pages_Weekdays_Delete, L("DeleteWeekday"));

            //var projectBudgets = pages.CreateChildPermission(AppPermissions.Pages_ProjectBudgets, L("ProjectBudgets"));
            //projectBudgets.CreateChildPermission(AppPermissions.Pages_ProjectBudgets_Create, L("CreateNewProjectBudget"));
            //projectBudgets.CreateChildPermission(AppPermissions.Pages_ProjectBudgets_Edit, L("EditProjectBudget"));
            //projectBudgets.CreateChildPermission(AppPermissions.Pages_ProjectBudgets_Delete, L("DeleteProjectBudget"));

            //var requiredResouses = pages.CreateChildPermission(AppPermissions.Pages_RequiredResouses, L("RequiredResouses"));
            //requiredResouses.CreateChildPermission(AppPermissions.Pages_RequiredResouses_Create, L("CreateNewRequiredResouse"));
            //requiredResouses.CreateChildPermission(AppPermissions.Pages_RequiredResouses_Edit, L("EditRequiredResouse"));
            //requiredResouses.CreateChildPermission(AppPermissions.Pages_RequiredResouses_Delete, L("DeleteRequiredResouse"));

            //var goals = pages.CreateChildPermission(AppPermissions.Pages_Goals, L("Goals"));
            //goals.CreateChildPermission(AppPermissions.Pages_Goals_Create, L("CreateNewGoal"));
            //goals.CreateChildPermission(AppPermissions.Pages_Goals_Edit, L("EditGoal"));
            //goals.CreateChildPermission(AppPermissions.Pages_Goals_Delete, L("DeleteGoal"));

            //var projectResources = pages.CreateChildPermission(AppPermissions.Pages_ProjectResources, L("ProjectResources"));
            //projectResources.CreateChildPermission(AppPermissions.Pages_ProjectResources_Create, L("CreateNewProjectResource"));
            //projectResources.CreateChildPermission(AppPermissions.Pages_ProjectResources_Edit, L("EditProjectResource"));
            //projectResources.CreateChildPermission(AppPermissions.Pages_ProjectResources_Delete, L("DeleteProjectResource"));

            //var projectGoals = pages.CreateChildPermission(AppPermissions.Pages_ProjectGoals, L("ProjectGoals"));
            //projectGoals.CreateChildPermission(AppPermissions.Pages_ProjectGoals_Create, L("CreateNewProjectGoal"));
            //projectGoals.CreateChildPermission(AppPermissions.Pages_ProjectGoals_Edit, L("EditProjectGoal"));
            //projectGoals.CreateChildPermission(AppPermissions.Pages_ProjectGoals_Delete, L("DeleteProjectGoal"));

            //var projectSubTypes = pages.CreateChildPermission(AppPermissions.Pages_ProjectSubTypes, L("ProjectSubTypes"));
            //projectSubTypes.CreateChildPermission(AppPermissions.Pages_ProjectSubTypes_Create, L("CreateNewProjectSubType"));
            //projectSubTypes.CreateChildPermission(AppPermissions.Pages_ProjectSubTypes_Edit, L("EditProjectSubType"));
            //projectSubTypes.CreateChildPermission(AppPermissions.Pages_ProjectSubTypes_Delete, L("DeleteProjectSubType"));

            //var projectTypes = pages.CreateChildPermission(AppPermissions.Pages_ProjectTypes, L("ProjectTypes"));
            //projectTypes.CreateChildPermission(AppPermissions.Pages_ProjectTypes_Create, L("CreateNewProjectType"));
            //projectTypes.CreateChildPermission(AppPermissions.Pages_ProjectTypes_Edit, L("EditProjectType"));
            //projectTypes.CreateChildPermission(AppPermissions.Pages_ProjectTypes_Delete, L("DeleteProjectType"));

            //var improvementProjects = pages.CreateChildPermission(AppPermissions.Pages_ImprovementProjects, L("ImprovementProjects"));
            //improvementProjects.CreateChildPermission(AppPermissions.Pages_ImprovementProjects_Create, L("CreateNewImprovementProject"));
            //improvementProjects.CreateChildPermission(AppPermissions.Pages_ImprovementProjects_Edit, L("EditImprovementProject"));
            //improvementProjects.CreateChildPermission(AppPermissions.Pages_ImprovementProjects_Delete, L("DeleteImprovementProject"));

            //var applicationCommentses = pages.CreateChildPermission(AppPermissions.Pages_ApplicationCommentses, L("ApplicationCommentses"));
            //applicationCommentses.CreateChildPermission(AppPermissions.Pages_ApplicationCommentses_Create, L("CreateNewApplicationComments"));
            //applicationCommentses.CreateChildPermission(AppPermissions.Pages_ApplicationCommentses_Edit, L("EditApplicationComments"));
            //applicationCommentses.CreateChildPermission(AppPermissions.Pages_ApplicationCommentses_Delete, L("DeleteApplicationComments"));

            //var tblTeamMembers = pages.CreateChildPermission(AppPermissions.Pages_TblTeamMembers, L("TblTeamMembers"));
            //tblTeamMembers.CreateChildPermission(AppPermissions.Pages_TblTeamMembers_Create, L("CreateNewTblTeamMember"));
            //tblTeamMembers.CreateChildPermission(AppPermissions.Pages_TblTeamMembers_Edit, L("EditTblTeamMember"));
            //tblTeamMembers.CreateChildPermission(AppPermissions.Pages_TblTeamMembers_Delete, L("DeleteTblTeamMember"));

            //var quarters = pages.CreateChildPermission(AppPermissions.Pages_Quarters, L("Quarters"));
            //quarters.CreateChildPermission(AppPermissions.Pages_Quarters_Create, L("CreateNewQuarter"));
            //quarters.CreateChildPermission(AppPermissions.Pages_Quarters_Edit, L("EditQuarter"));
            //quarters.CreateChildPermission(AppPermissions.Pages_Quarters_Delete, L("DeleteQuarter"));

            //var taskAssignees = pages.CreateChildPermission(AppPermissions.Pages_TaskAssignees, L("TaskAssignees"));
            //taskAssignees.CreateChildPermission(AppPermissions.Pages_TaskAssignees_Create, L("CreateNewTaskAssignee"));
            //taskAssignees.CreateChildPermission(AppPermissions.Pages_TaskAssignees_Edit, L("EditTaskAssignee"));
            //taskAssignees.CreateChildPermission(AppPermissions.Pages_TaskAssignees_Delete, L("DeleteTaskAssignee"));

            var todolists = pages.CreateChildPermission(AppPermissions.Pages_Todolists, L("Todolists"), featureDependency: new SimpleFeatureDependency(AppFeatures.TaskManagement));
            todolists.CreateChildPermission(AppPermissions.Pages_Todolists_Create, L("CreateNewTodolist"));
            todolists.CreateChildPermission(AppPermissions.Pages_Todolists_Edit, L("EditTodolist"));
            todolists.CreateChildPermission(AppPermissions.Pages_Todolists_Delete, L("DeleteTodolist"));

            //var auditQuestions = pages.CreateChildPermission(AppPermissions.Pages_AuditQuestions, L("AuditQuestions"));
            //auditQuestions.CreateChildPermission(AppPermissions.Pages_AuditQuestions_Create, L("CreateNewAuditQuestion"));
            //auditQuestions.CreateChildPermission(AppPermissions.Pages_AuditQuestions_Edit, L("EditAuditQuestion"));
            //auditQuestions.CreateChildPermission(AppPermissions.Pages_AuditQuestions_Delete, L("DeleteAuditQuestion"));

            //var objectiveHints = pages.CreateChildPermission(AppPermissions.Pages_ObjectiveHints, L("ObjectiveHints"));
            //objectiveHints.CreateChildPermission(AppPermissions.Pages_ObjectiveHints_Create, L("CreateNewObjectiveHint"));
            //objectiveHints.CreateChildPermission(AppPermissions.Pages_ObjectiveHints_Edit, L("EditObjectiveHint"));
            //objectiveHints.CreateChildPermission(AppPermissions.Pages_ObjectiveHints_Delete, L("DeleteObjectiveHint"));

            //var incidentCollaborations = pages.CreateChildPermission(AppPermissions.Pages_IncidentCollaborations, L("IncidentCollaborations"));
            //incidentCollaborations.CreateChildPermission(AppPermissions.Pages_IncidentCollaborations_Create, L("CreateNewIncidentCollaboration"));
            //incidentCollaborations.CreateChildPermission(AppPermissions.Pages_IncidentCollaborations_Edit, L("EditIncidentCollaboration"));
            //incidentCollaborations.CreateChildPermission(AppPermissions.Pages_IncidentCollaborations_Delete, L("DeleteIncidentCollaboration"));

            //var incidentComments = pages.CreateChildPermission(AppPermissions.Pages_IncidentComments, L("IncidentComments"));
            //incidentComments.CreateChildPermission(AppPermissions.Pages_IncidentComments_Create, L("CreateNewIncidentComment"));
            //incidentComments.CreateChildPermission(AppPermissions.Pages_IncidentComments_Edit, L("EditIncidentComment"));
            //incidentComments.CreateChildPermission(AppPermissions.Pages_IncidentComments_Delete, L("DeleteIncidentComment"));

            var incidents = pages.CreateChildPermission(AppPermissions.Pages_Incidents, L("Incidents"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            incidents.CreateChildPermission(AppPermissions.Pages_Incidents_Create, L("CreateNewIncident"));
            incidents.CreateChildPermission(AppPermissions.Pages_Incidents_Edit, L("EditIncident"));
            incidents.CreateChildPermission(AppPermissions.Pages_Incidents_Delete, L("DeleteIncident"));

            var incidentPreventions = incidents.CreateChildPermission(AppPermissions.Pages_IncidentPreventions, L("IncidentPreventions"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            incidentPreventions.CreateChildPermission(AppPermissions.Pages_IncidentPreventions_Create, L("CreateNewIncidentPrevention"));
            incidentPreventions.CreateChildPermission(AppPermissions.Pages_IncidentPreventions_Edit, L("EditIncidentPrevention"));
            incidentPreventions.CreateChildPermission(AppPermissions.Pages_IncidentPreventions_Delete, L("DeleteIncidentPrevention"));

            var incidentUnsafePeoples = incidents.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePeoples, L("IncidentUnsafePeoples"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            incidentUnsafePeoples.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePeoples_Create, L("CreateNewIncidentUnsafePeople"));
            incidentUnsafePeoples.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePeoples_Edit, L("EditIncidentUnsafePeople"));
            incidentUnsafePeoples.CreateChildPermission(AppPermissions.Pages_IncidentUnsafePeoples_Delete, L("DeleteIncidentUnsafePeople"));

            var incidentUnsafeConditions = incidents.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeConditions, L("IncidentUnsafeConditions"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            incidentUnsafeConditions.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeConditions_Create, L("CreateNewIncidentUnsafeCondition"));
            incidentUnsafeConditions.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeConditions_Edit, L("EditIncidentUnsafeCondition"));
            incidentUnsafeConditions.CreateChildPermission(AppPermissions.Pages_IncidentUnsafeConditions_Delete, L("DeleteIncidentUnsafeCondition"));

            var possibleCauses = incidents.CreateChildPermission(AppPermissions.Pages_PossibleCauses, L("PossibleCauses"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            possibleCauses.CreateChildPermission(AppPermissions.Pages_PossibleCauses_Create, L("CreateNewPossibleCause"));
            possibleCauses.CreateChildPermission(AppPermissions.Pages_PossibleCauses_Edit, L("EditPossibleCause"));
            possibleCauses.CreateChildPermission(AppPermissions.Pages_PossibleCauses_Delete, L("DeletePossibleCause"));

            var environmentConditions = incidents.CreateChildPermission(AppPermissions.Pages_EnvironmentConditions, L("EnvironmentConditions"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            environmentConditions.CreateChildPermission(AppPermissions.Pages_EnvironmentConditions_Create, L("CreateNewEnvironmentCondition"));
            environmentConditions.CreateChildPermission(AppPermissions.Pages_EnvironmentConditions_Edit, L("EditEnvironmentCondition"));
            environmentConditions.CreateChildPermission(AppPermissions.Pages_EnvironmentConditions_Delete, L("DeleteEnvironmentCondition"));

            var incidentClassifications = incidents.CreateChildPermission(AppPermissions.Pages_IncidentClassifications, L("IncidentClassifications"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            incidentClassifications.CreateChildPermission(AppPermissions.Pages_IncidentClassifications_Create, L("CreateNewIncidentClassification"));
            incidentClassifications.CreateChildPermission(AppPermissions.Pages_IncidentClassifications_Edit, L("EditIncidentClassification"));
            incidentClassifications.CreateChildPermission(AppPermissions.Pages_IncidentClassifications_Delete, L("DeleteIncidentClassification"));

            var injuryClassifications = incidents.CreateChildPermission(AppPermissions.Pages_InjuryClassifications, L("InjuryClassifications"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            injuryClassifications.CreateChildPermission(AppPermissions.Pages_InjuryClassifications_Create, L("CreateNewInjuryClassification"));
            injuryClassifications.CreateChildPermission(AppPermissions.Pages_InjuryClassifications_Edit, L("EditInjuryClassification"));
            injuryClassifications.CreateChildPermission(AppPermissions.Pages_InjuryClassifications_Delete, L("DeleteInjuryClassification"));

            //var bodyParts = pages.CreateChildPermission(AppPermissions.Pages_BodyParts, L("BodyParts"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            //bodyParts.CreateChildPermission(AppPermissions.Pages_BodyParts_Create, L("CreateNewBodyPart"));
            //bodyParts.CreateChildPermission(AppPermissions.Pages_BodyParts_Edit, L("EditBodyPart"));
            //bodyParts.CreateChildPermission(AppPermissions.Pages_BodyParts_Delete, L("DeleteBodyPart"));

            var injuryNatures = incidents.CreateChildPermission(AppPermissions.Pages_InjuryNatures, L("InjuryNatures"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            injuryNatures.CreateChildPermission(AppPermissions.Pages_InjuryNatures_Create, L("CreateNewInjuryNature"));
            injuryNatures.CreateChildPermission(AppPermissions.Pages_InjuryNatures_Edit, L("EditInjuryNature"));
            injuryNatures.CreateChildPermission(AppPermissions.Pages_InjuryNatures_Delete, L("DeleteInjuryNature"));

            var eventSubCategories = incidents.CreateChildPermission(AppPermissions.Pages_EventSubCategories, L("EventSubCategories"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            eventSubCategories.CreateChildPermission(AppPermissions.Pages_EventSubCategories_Create, L("CreateNewEventSubCategory"));
            eventSubCategories.CreateChildPermission(AppPermissions.Pages_EventSubCategories_Edit, L("EditEventSubCategory"));
            eventSubCategories.CreateChildPermission(AppPermissions.Pages_EventSubCategories_Delete, L("DeleteEventSubCategory"));

            //var incidentCostHeads = pages.CreateChildPermission(AppPermissions.Pages_IncidentCostHeads, L("IncidentCostHeads"));
            //incidentCostHeads.CreateChildPermission(AppPermissions.Pages_IncidentCostHeads_Create, L("CreateNewIncidentCostHead"));
            //incidentCostHeads.CreateChildPermission(AppPermissions.Pages_IncidentCostHeads_Edit, L("EditIncidentCostHead"));
            //incidentCostHeads.CreateChildPermission(AppPermissions.Pages_IncidentCostHeads_Delete, L("DeleteIncidentCostHead"));

            var incidentTreatments = incidents.CreateChildPermission(AppPermissions.Pages_IncidentTreatments, L("IncidentTreatments"), featureDependency: new SimpleFeatureDependency(AppFeatures.IncidentsManagement));
            incidentTreatments.CreateChildPermission(AppPermissions.Pages_IncidentTreatments_Create, L("CreateNewIncidentTreatment"));
            incidentTreatments.CreateChildPermission(AppPermissions.Pages_IncidentTreatments_Edit, L("EditIncidentTreatment"));
            incidentTreatments.CreateChildPermission(AppPermissions.Pages_IncidentTreatments_Delete, L("DeleteIncidentTreatment"));

            //var incidentCategories = pages.CreateChildPermission(AppPermissions.Pages_IncidentCategories, L("IncidentCategories"));
            //incidentCategories.CreateChildPermission(AppPermissions.Pages_IncidentCategories_Create, L("CreateNewIncidentCategory"));
            //incidentCategories.CreateChildPermission(AppPermissions.Pages_IncidentCategories_Edit, L("EditIncidentCategory"));
            //incidentCategories.CreateChildPermission(AppPermissions.Pages_IncidentCategories_Delete, L("DeleteIncidentCategory"));

            //var interestedPartyIssues = pages.CreateChildPermission(AppPermissions.Pages_InterestedPartyIssues, L("InterestedPartyIssues"));
            //interestedPartyIssues.CreateChildPermission(AppPermissions.Pages_InterestedPartyIssues_Create, L("CreateNewInterestedPartyIssue"));
            //interestedPartyIssues.CreateChildPermission(AppPermissions.Pages_InterestedPartyIssues_Edit, L("EditInterestedPartyIssue"));
            //interestedPartyIssues.CreateChildPermission(AppPermissions.Pages_InterestedPartyIssues_Delete, L("DeleteInterestedPartyIssue"));

            //var interestedParties = pages.CreateChildPermission(AppPermissions.Pages_InterestedParties, L("InterestedParties"), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext));
            //interestedParties.CreateChildPermission(AppPermissions.Pages_InterestedParties_Create, L("CreateNewInterestedParty"));
            //interestedParties.CreateChildPermission(AppPermissions.Pages_InterestedParties_Edit, L("EditInterestedParty"));
            //interestedParties.CreateChildPermission(AppPermissions.Pages_InterestedParties_Delete, L("DeleteInterestedParty"));

            //var externalIssueNegativeImpacts = pages.CreateChildPermission(AppPermissions.Pages_ExternalIssueNegativeImpacts, L("ExternalIssueNegativeImpacts"));
            //externalIssueNegativeImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssueNegativeImpacts_Create, L("CreateNewExternalIssueNegativeImpact"));
            //externalIssueNegativeImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssueNegativeImpacts_Edit, L("EditExternalIssueNegativeImpact"));
            //externalIssueNegativeImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssueNegativeImpacts_Delete, L("DeleteExternalIssueNegativeImpact"));

            //var externalIssuePositiveImpacts = pages.CreateChildPermission(AppPermissions.Pages_ExternalIssuePositiveImpacts, L("ExternalIssuePositiveImpacts"));
            //externalIssuePositiveImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssuePositiveImpacts_Create, L("CreateNewExternalIssuePositiveImpact"));
            //externalIssuePositiveImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssuePositiveImpacts_Edit, L("EditExternalIssuePositiveImpact"));
            //externalIssuePositiveImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssuePositiveImpacts_Delete, L("DeleteExternalIssuePositiveImpact"));

            //var internalIssueNegativeImpacts = pages.CreateChildPermission(AppPermissions.Pages_InternalIssueNegativeImpacts, L("InternalIssueNegativeImpacts"));
            //internalIssueNegativeImpacts.CreateChildPermission(AppPermissions.Pages_InternalIssueNegativeImpacts_Create, L("CreateNewInternalIssueNegativeImpact"));
            //internalIssueNegativeImpacts.CreateChildPermission(AppPermissions.Pages_InternalIssueNegativeImpacts_Edit, L("EditInternalIssueNegativeImpact"));
            //internalIssueNegativeImpacts.CreateChildPermission(AppPermissions.Pages_InternalIssueNegativeImpacts_Delete, L("DeleteInternalIssueNegativeImpact"));

            //var internalIssuePositiveImpacts = pages.CreateChildPermission(AppPermissions.Pages_InternalIssuePositiveImpacts, L("InternalIssuePositiveImpacts"));
            //internalIssuePositiveImpacts.CreateChildPermission(AppPermissions.Pages_InternalIssuePositiveImpacts_Create, L("CreateNewInternalIssuePositiveImpact"));
            //internalIssuePositiveImpacts.CreateChildPermission(AppPermissions.Pages_InternalIssuePositiveImpacts_Edit, L("EditInternalIssuePositiveImpact"));
            //internalIssuePositiveImpacts.CreateChildPermission(AppPermissions.Pages_InternalIssuePositiveImpacts_Delete, L("DeleteInternalIssuePositiveImpact"));

            var contextOfOrganizations = pages.CreateChildPermission(AppPermissions.Pages_ContextOfOrganizations, L("ContextOfOrganizations"), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext));
            contextOfOrganizations.CreateChildPermission(AppPermissions.Pages_ContextOfOrganizations_Create, L("CreateNewContextOfOrganization"));
            contextOfOrganizations.CreateChildPermission(AppPermissions.Pages_ContextOfOrganizations_Edit, L("EditContextOfOrganization"));
            contextOfOrganizations.CreateChildPermission(AppPermissions.Pages_ContextOfOrganizations_Delete, L("DeleteContextOfOrganization"));

            //var objectiveResponsibilities = pages.CreateChildPermission(AppPermissions.Pages_ObjectiveResponsibilities, L("ObjectiveResponsibilities"));
            //objectiveResponsibilities.CreateChildPermission(AppPermissions.Pages_ObjectiveResponsibilities_Create, L("CreateNewObjectiveResponsibility"));
            //objectiveResponsibilities.CreateChildPermission(AppPermissions.Pages_ObjectiveResponsibilities_Edit, L("EditObjectiveResponsibility"));
            //objectiveResponsibilities.CreateChildPermission(AppPermissions.Pages_ObjectiveResponsibilities_Delete, L("DeleteObjectiveResponsibility"));

            //var internalAuditPlanChecklists = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanChecklists, L("InternalAuditPlanChecklists"));
            //internalAuditPlanChecklists.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanChecklists_Create, L("CreateNewInternalAuditPlanChecklist"));
            //internalAuditPlanChecklists.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanChecklists_Edit, L("EditInternalAuditPlanChecklist"));
            //internalAuditPlanChecklists.CreateChildPermission(AppPermissions.Pages_InternalAuditPlanChecklists_Delete, L("DeleteInternalAuditPlanChecklist"));

            //var tblITAssetRegisters = pages.CreateChildPermission(AppPermissions.Pages_TblITAssetRegisters, L("TblITAssetRegisters"));
            //tblITAssetRegisters.CreateChildPermission(AppPermissions.Pages_TblITAssetRegisters_Create, L("CreateNewTblITAssetRegister"));
            //tblITAssetRegisters.CreateChildPermission(AppPermissions.Pages_TblITAssetRegisters_Edit, L("EditTblITAssetRegister"));
            //tblITAssetRegisters.CreateChildPermission(AppPermissions.Pages_TblITAssetRegisters_Delete, L("DeleteTblITAssetRegister"));

            //var tblQMSBreakdownCategories = pages.CreateChildPermission(AppPermissions.Pages_TblQMSBreakdownCategories, L("TblQMSBreakdownCategories"));
            //tblQMSBreakdownCategories.CreateChildPermission(AppPermissions.Pages_TblQMSBreakdownCategories_Create, L("CreateNewTblQMSBreakdownCategory"));
            //tblQMSBreakdownCategories.CreateChildPermission(AppPermissions.Pages_TblQMSBreakdownCategories_Edit, L("EditTblQMSBreakdownCategory"));
            //tblQMSBreakdownCategories.CreateChildPermission(AppPermissions.Pages_TblQMSBreakdownCategories_Delete, L("DeleteTblQMSBreakdownCategory"));

            //var tblQMSIncomingMaterialCategories = pages.CreateChildPermission(AppPermissions.Pages_TblQMSIncomingMaterialCategories, L("TblQMSIncomingMaterialCategories"));
            //tblQMSIncomingMaterialCategories.CreateChildPermission(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Create, L("CreateNewTblQMSIncomingMaterialCategory"));
            //tblQMSIncomingMaterialCategories.CreateChildPermission(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Edit, L("EditTblQMSIncomingMaterialCategory"));
            //tblQMSIncomingMaterialCategories.CreateChildPermission(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Delete, L("DeleteTblQMSIncomingMaterialCategory"));

            //var tblQMSChangeTypes = pages.CreateChildPermission(AppPermissions.Pages_TblQMSChangeTypes, L("TblQMSChangeTypes"));
            //tblQMSChangeTypes.CreateChildPermission(AppPermissions.Pages_TblQMSChangeTypes_Create, L("CreateNewTblQMSChangeType"));
            //tblQMSChangeTypes.CreateChildPermission(AppPermissions.Pages_TblQMSChangeTypes_Edit, L("EditTblQMSChangeType"));
            //tblQMSChangeTypes.CreateChildPermission(AppPermissions.Pages_TblQMSChangeTypes_Delete, L("DeleteTblQMSChangeType"));

            //var tblQMSProductCategories = pages.CreateChildPermission(AppPermissions.Pages_TblQMSProductCategories, L("TblQMSProductCategories"));
            //tblQMSProductCategories.CreateChildPermission(AppPermissions.Pages_TblQMSProductCategories_Create, L("CreateNewTblQMSProductCategory"));
            //tblQMSProductCategories.CreateChildPermission(AppPermissions.Pages_TblQMSProductCategories_Edit, L("EditTblQMSProductCategory"));
            //tblQMSProductCategories.CreateChildPermission(AppPermissions.Pages_TblQMSProductCategories_Delete, L("DeleteTblQMSProductCategory"));

            //var tblQMSIssueTypes = pages.CreateChildPermission(AppPermissions.Pages_TblQMSIssueTypes, L("TblQMSIssueTypes"));
            //tblQMSIssueTypes.CreateChildPermission(AppPermissions.Pages_TblQMSIssueTypes_Create, L("CreateNewTblQMSIssueType"));
            //tblQMSIssueTypes.CreateChildPermission(AppPermissions.Pages_TblQMSIssueTypes_Edit, L("EditTblQMSIssueType"));
            //tblQMSIssueTypes.CreateChildPermission(AppPermissions.Pages_TblQMSIssueTypes_Delete, L("DeleteTblQMSIssueType"));

            //var tblQMSIssueCategories = pages.CreateChildPermission(AppPermissions.Pages_TblQMSIssueCategories, L("TblQMSIssueCategories"));
            //tblQMSIssueCategories.CreateChildPermission(AppPermissions.Pages_TblQMSIssueCategories_Create, L("CreateNewTblQMSIssueCategory"));
            //tblQMSIssueCategories.CreateChildPermission(AppPermissions.Pages_TblQMSIssueCategories_Edit, L("EditTblQMSIssueCategory"));
            //tblQMSIssueCategories.CreateChildPermission(AppPermissions.Pages_TblQMSIssueCategories_Delete, L("DeleteTblQMSIssueCategory"));

            //var tblQMSMediaTypes = pages.CreateChildPermission(AppPermissions.Pages_TblQMSMediaTypes, L("TblQMSMediaTypes"));
            //tblQMSMediaTypes.CreateChildPermission(AppPermissions.Pages_TblQMSMediaTypes_Create, L("CreateNewTblQMSMediaType"));
            //tblQMSMediaTypes.CreateChildPermission(AppPermissions.Pages_TblQMSMediaTypes_Edit, L("EditTblQMSMediaType"));
            //tblQMSMediaTypes.CreateChildPermission(AppPermissions.Pages_TblQMSMediaTypes_Delete, L("DeleteTblQMSMediaType"));

            //var tblQMSDocumentTypes = pages.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentTypes, L("TblQMSDocumentTypes"));
            //tblQMSDocumentTypes.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentTypes_Create, L("CreateNewTblQMSDocumentType"));
            //tblQMSDocumentTypes.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentTypes_Edit, L("EditTblQMSDocumentType"));
            //tblQMSDocumentTypes.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentTypes_Delete, L("DeleteTblQMSDocumentType"));

            //var tblQMSDocumentCategories = pages.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentCategories, L("TblQMSDocumentCategories"));
            //tblQMSDocumentCategories.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentCategories_Create, L("CreateNewTblQMSDocumentCategory"));
            //tblQMSDocumentCategories.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentCategories_Edit, L("EditTblQMSDocumentCategory"));
            //tblQMSDocumentCategories.CreateChildPermission(AppPermissions.Pages_TblQMSDocumentCategories_Delete, L("DeleteTblQMSDocumentCategory"));

            //var tblQMSDisposalMethods = pages.CreateChildPermission(AppPermissions.Pages_TblQMSDisposalMethods, L("TblQMSDisposalMethods"));
            //tblQMSDisposalMethods.CreateChildPermission(AppPermissions.Pages_TblQMSDisposalMethods_Create, L("CreateNewTblQMSDisposalMethod"));
            //tblQMSDisposalMethods.CreateChildPermission(AppPermissions.Pages_TblQMSDisposalMethods_Edit, L("EditTblQMSDisposalMethod"));
            //tblQMSDisposalMethods.CreateChildPermission(AppPermissions.Pages_TblQMSDisposalMethods_Delete, L("DeleteTblQMSDisposalMethod"));

            //var tblHSEHazardSituations = pages.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSituations, L("TblHSEHazardSituations"));
            //tblHSEHazardSituations.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSituations_Create, L("CreateNewTblHSEHazardSituation"));
            //tblHSEHazardSituations.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSituations_Edit, L("EditTblHSEHazardSituation"));
            //tblHSEHazardSituations.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSituations_Delete, L("DeleteTblHSEHazardSituation"));

            //var tblHSEHazardSources = pages.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSources, L("TblHSEHazardSources"));
            //tblHSEHazardSources.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSources_Create, L("CreateNewTblHSEHazardSource"));
            //tblHSEHazardSources.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSources_Edit, L("EditTblHSEHazardSource"));
            //tblHSEHazardSources.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSources_Delete, L("DeleteTblHSEHazardSource"));

            //var tblHSEHazardConditions = pages.CreateChildPermission(AppPermissions.Pages_TblHSEHazardConditions, L("TblHSEHazardConditions"));
            //tblHSEHazardConditions.CreateChildPermission(AppPermissions.Pages_TblHSEHazardConditions_Create, L("CreateNewTblHSEHazardCondition"));
            //tblHSEHazardConditions.CreateChildPermission(AppPermissions.Pages_TblHSEHazardConditions_Edit, L("EditTblHSEHazardCondition"));
            //tblHSEHazardConditions.CreateChildPermission(AppPermissions.Pages_TblHSEHazardConditions_Delete, L("DeleteTblHSEHazardCondition"));

            //var tblHSEOperationControlTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEOperationControlTypes, L("TblHSEOperationControlTypes"));
            //tblHSEOperationControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEOperationControlTypes_Create, L("CreateNewTblHSEOperationControlType"));
            //tblHSEOperationControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEOperationControlTypes_Edit, L("EditTblHSEOperationControlType"));
            //tblHSEOperationControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEOperationControlTypes_Delete, L("DeleteTblHSEOperationControlType"));

            //var tblHSEProposedControlTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEProposedControlTypes, L("TblHSEProposedControlTypes"));
            //tblHSEProposedControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEProposedControlTypes_Create, L("CreateNewTblHSEProposedControlType"));
            //tblHSEProposedControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEProposedControlTypes_Edit, L("EditTblHSEProposedControlType"));
            //tblHSEProposedControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEProposedControlTypes_Delete, L("DeleteTblHSEProposedControlType"));

            //var tblHSEHazardSubCategories = pages.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSubCategories, L("TblHSEHazardSubCategories"));
            //tblHSEHazardSubCategories.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSubCategories_Create, L("CreateNewTblHSEHazardSubCategory"));
            //tblHSEHazardSubCategories.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSubCategories_Edit, L("EditTblHSEHazardSubCategory"));
            //tblHSEHazardSubCategories.CreateChildPermission(AppPermissions.Pages_TblHSEHazardSubCategories_Delete, L("DeleteTblHSEHazardSubCategory"));

            //var tblHSEHazardCategories = pages.CreateChildPermission(AppPermissions.Pages_TblHSEHazardCategories, L("TblHSEHazardCategories"));
            //tblHSEHazardCategories.CreateChildPermission(AppPermissions.Pages_TblHSEHazardCategories_Create, L("CreateNewTblHSEHazardCategory"));
            //tblHSEHazardCategories.CreateChildPermission(AppPermissions.Pages_TblHSEHazardCategories_Edit, L("EditTblHSEHazardCategory"));
            //tblHSEHazardCategories.CreateChildPermission(AppPermissions.Pages_TblHSEHazardCategories_Delete, L("DeleteTblHSEHazardCategory"));

            //var tblHSEAspectSituations = pages.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSituations, L("TblHSEAspectSituations"));
            //tblHSEAspectSituations.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSituations_Create, L("CreateNewTblHSEAspectSituation"));
            //tblHSEAspectSituations.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSituations_Edit, L("EditTblHSEAspectSituation"));
            //tblHSEAspectSituations.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSituations_Delete, L("DeleteTblHSEAspectSituation"));

            //var tblHSEAspectSources = pages.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSources, L("TblHSEAspectSources"));
            //tblHSEAspectSources.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSources_Create, L("CreateNewTblHSEAspectSource"));
            //tblHSEAspectSources.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSources_Edit, L("EditTblHSEAspectSource"));
            //tblHSEAspectSources.CreateChildPermission(AppPermissions.Pages_TblHSEAspectSources_Delete, L("DeleteTblHSEAspectSource"));

            //var tblHSEAspectConditions = pages.CreateChildPermission(AppPermissions.Pages_TblHSEAspectConditions, L("TblHSEAspectConditions"));
            //tblHSEAspectConditions.CreateChildPermission(AppPermissions.Pages_TblHSEAspectConditions_Create, L("CreateNewTblHSEAspectCondition"));
            //tblHSEAspectConditions.CreateChildPermission(AppPermissions.Pages_TblHSEAspectConditions_Edit, L("EditTblHSEAspectCondition"));
            //tblHSEAspectConditions.CreateChildPermission(AppPermissions.Pages_TblHSEAspectConditions_Delete, L("DeleteTblHSEAspectCondition"));

            //var tblHSEEnvironmentalImpacts = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalImpacts, L("TblHSEEnvironmentalImpacts"));
            //tblHSEEnvironmentalImpacts.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Create, L("CreateNewTblHSEEnvironmentalImpact"));
            //tblHSEEnvironmentalImpacts.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Edit, L("EditTblHSEEnvironmentalImpact"));
            //tblHSEEnvironmentalImpacts.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Delete, L("DeleteTblHSEEnvironmentalImpact"));

            //var tblHSEEnvironmentalAspects = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalAspects, L("TblHSEEnvironmentalAspects"));
            //tblHSEEnvironmentalAspects.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalAspects_Create, L("CreateNewTblHSEEnvironmentalAspect"));
            //tblHSEEnvironmentalAspects.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalAspects_Edit, L("EditTblHSEEnvironmentalAspect"));
            //tblHSEEnvironmentalAspects.CreateChildPermission(AppPermissions.Pages_TblHSEEnvironmentalAspects_Delete, L("DeleteTblHSEEnvironmentalAspect"));

            //var tblHSEHealthRisks = pages.CreateChildPermission(AppPermissions.Pages_TblHSEHealthRisks, L("TblHSEHealthRisks"));
            //tblHSEHealthRisks.CreateChildPermission(AppPermissions.Pages_TblHSEHealthRisks_Create, L("CreateNewTblHSEHealthRisk"));
            //tblHSEHealthRisks.CreateChildPermission(AppPermissions.Pages_TblHSEHealthRisks_Edit, L("EditTblHSEHealthRisk"));
            //tblHSEHealthRisks.CreateChildPermission(AppPermissions.Pages_TblHSEHealthRisks_Delete, L("DeleteTblHSEHealthRisk"));

            //var tblHSESolidWasteTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteTypes, L("TblHSESolidWasteTypes"));
            //tblHSESolidWasteTypes.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteTypes_Create, L("CreateNewTblHSESolidWasteType"));
            //tblHSESolidWasteTypes.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteTypes_Edit, L("EditTblHSESolidWasteType"));
            //tblHSESolidWasteTypes.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteTypes_Delete, L("DeleteTblHSESolidWasteType"));

            //var tblHSESolidWasteUnits = pages.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteUnits, L("TblHSESolidWasteUnits"));
            //tblHSESolidWasteUnits.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteUnits_Create, L("CreateNewTblHSESolidWasteUnit"));
            //tblHSESolidWasteUnits.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteUnits_Edit, L("EditTblHSESolidWasteUnit"));
            //tblHSESolidWasteUnits.CreateChildPermission(AppPermissions.Pages_TblHSESolidWasteUnits_Delete, L("DeleteTblHSESolidWasteUnit"));

            //var tblHSEWaterWasteUnits = pages.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteUnits, L("TblHSEWaterWasteUnits"));
            //tblHSEWaterWasteUnits.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteUnits_Create, L("CreateNewTblHSEWaterWasteUnit"));
            //tblHSEWaterWasteUnits.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteUnits_Edit, L("EditTblHSEWaterWasteUnit"));
            //tblHSEWaterWasteUnits.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteUnits_Delete, L("DeleteTblHSEWaterWasteUnit"));

            //var tblHSEWaterWasteAdditionalControls = pages.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls, L("TblHSEWaterWasteAdditionalControls"));
            //tblHSEWaterWasteAdditionalControls.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Create, L("CreateNewTblHSEWaterWasteAdditionalControl"));
            //tblHSEWaterWasteAdditionalControls.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Edit, L("EditTblHSEWaterWasteAdditionalControl"));
            //tblHSEWaterWasteAdditionalControls.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Delete, L("DeleteTblHSEWaterWasteAdditionalControl"));

            //var tblHSEWaterWasteCompositions = pages.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteCompositions, L("TblHSEWaterWasteCompositions"));
            //tblHSEWaterWasteCompositions.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteCompositions_Create, L("CreateNewTblHSEWaterWasteComposition"));
            //tblHSEWaterWasteCompositions.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteCompositions_Edit, L("EditTblHSEWaterWasteComposition"));
            //tblHSEWaterWasteCompositions.CreateChildPermission(AppPermissions.Pages_TblHSEWaterWasteCompositions_Delete, L("DeleteTblHSEWaterWasteComposition"));

            //var tblHSEAirEmissionUnits = pages.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionUnits, L("TblHSEAirEmissionUnits"));
            //tblHSEAirEmissionUnits.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionUnits_Create, L("CreateNewTblHSEAirEmissionUnit"));
            //tblHSEAirEmissionUnits.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionUnits_Edit, L("EditTblHSEAirEmissionUnit"));
            //tblHSEAirEmissionUnits.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionUnits_Delete, L("DeleteTblHSEAirEmissionUnit"));

            //var tblHSEAirEmissionAdditionalControls = pages.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls, L("TblHSEAirEmissionAdditionalControls"));
            //tblHSEAirEmissionAdditionalControls.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Create, L("CreateNewTblHSEAirEmissionAdditionalControl"));
            //tblHSEAirEmissionAdditionalControls.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Edit, L("EditTblHSEAirEmissionAdditionalControl"));
            //tblHSEAirEmissionAdditionalControls.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Delete, L("DeleteTblHSEAirEmissionAdditionalControl"));

            //var tblHSEAirEmissionCompositions = pages.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionCompositions, L("TblHSEAirEmissionCompositions"));
            //tblHSEAirEmissionCompositions.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionCompositions_Create, L("CreateNewTblHSEAirEmissionComposition"));
            //tblHSEAirEmissionCompositions.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionCompositions_Edit, L("EditTblHSEAirEmissionComposition"));
            //tblHSEAirEmissionCompositions.CreateChildPermission(AppPermissions.Pages_TblHSEAirEmissionCompositions_Delete, L("DeleteTblHSEAirEmissionComposition"));

            //var tblHSEWorkPermitStatuses = pages.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitStatuses, L("TblHSEWorkPermitStatuses"));
            //tblHSEWorkPermitStatuses.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitStatuses_Create, L("CreateNewTblHSEWorkPermitStatus"));
            //tblHSEWorkPermitStatuses.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitStatuses_Edit, L("EditTblHSEWorkPermitStatus"));
            //tblHSEWorkPermitStatuses.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitStatuses_Delete, L("DeleteTblHSEWorkPermitStatus"));

            //var tblHSEEmergencyResponseTeams = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyResponseTeams, L("TblHSEEmergencyResponseTeams"));
            //tblHSEEmergencyResponseTeams.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Create, L("CreateNewTblHSEEmergencyResponseTeam"));
            //tblHSEEmergencyResponseTeams.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Edit, L("EditTblHSEEmergencyResponseTeam"));
            //tblHSEEmergencyResponseTeams.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyResponseTeams_Delete, L("DeleteTblHSEEmergencyResponseTeam"));

            //var tblHSEEmergencyContactLists = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactLists, L("TblHSEEmergencyContactLists"));
            //tblHSEEmergencyContactLists.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactLists_Create, L("CreateNewTblHSEEmergencyContactList"));
            //tblHSEEmergencyContactLists.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactLists_Edit, L("EditTblHSEEmergencyContactList"));
            //tblHSEEmergencyContactLists.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactLists_Delete, L("DeleteTblHSEEmergencyContactList"));

            //var tblHSEIncidentCategories = pages.CreateChildPermission(AppPermissions.Pages_TblHSEIncidentCategories, L("TblHSEIncidentCategories"));
            //tblHSEIncidentCategories.CreateChildPermission(AppPermissions.Pages_TblHSEIncidentCategories_Create, L("CreateNewTblHSEIncidentCategory"));
            //tblHSEIncidentCategories.CreateChildPermission(AppPermissions.Pages_TblHSEIncidentCategories_Edit, L("EditTblHSEIncidentCategory"));
            //tblHSEIncidentCategories.CreateChildPermission(AppPermissions.Pages_TblHSEIncidentCategories_Delete, L("DeleteTblHSEIncidentCategory"));

            //var tblHSEMSDSTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEMSDSTypes, L("TblHSEMSDSTypes"));
            //tblHSEMSDSTypes.CreateChildPermission(AppPermissions.Pages_TblHSEMSDSTypes_Create, L("CreateNewTblHSEMSDSType"));
            //tblHSEMSDSTypes.CreateChildPermission(AppPermissions.Pages_TblHSEMSDSTypes_Edit, L("EditTblHSEMSDSType"));
            //tblHSEMSDSTypes.CreateChildPermission(AppPermissions.Pages_TblHSEMSDSTypes_Delete, L("DeleteTblHSEMSDSType"));

            //var tblHSESpecialInstructions = pages.CreateChildPermission(AppPermissions.Pages_TblHSESpecialInstructions, L("TblHSESpecialInstructions"));
            //tblHSESpecialInstructions.CreateChildPermission(AppPermissions.Pages_TblHSESpecialInstructions_Create, L("CreateNewTblHSESpecialInstruction"));
            //tblHSESpecialInstructions.CreateChildPermission(AppPermissions.Pages_TblHSESpecialInstructions_Edit, L("EditTblHSESpecialInstruction"));
            //tblHSESpecialInstructions.CreateChildPermission(AppPermissions.Pages_TblHSESpecialInstructions_Delete, L("DeleteTblHSESpecialInstruction"));

            //var tblHSEWorkPermitTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitTypes, L("TblHSEWorkPermitTypes"));
            //tblHSEWorkPermitTypes.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitTypes_Create, L("CreateNewTblHSEWorkPermitType"));
            //tblHSEWorkPermitTypes.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitTypes_Edit, L("EditTblHSEWorkPermitType"));
            //tblHSEWorkPermitTypes.CreateChildPermission(AppPermissions.Pages_TblHSEWorkPermitTypes_Delete, L("DeleteTblHSEWorkPermitType"));

            //var tblHSEEmployeeCategories = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmployeeCategories, L("TblHSEEmployeeCategories"));
            //tblHSEEmployeeCategories.CreateChildPermission(AppPermissions.Pages_TblHSEEmployeeCategories_Create, L("CreateNewTblHSEEmployeeCategory"));
            //tblHSEEmployeeCategories.CreateChildPermission(AppPermissions.Pages_TblHSEEmployeeCategories_Edit, L("EditTblHSEEmployeeCategory"));
            //tblHSEEmployeeCategories.CreateChildPermission(AppPermissions.Pages_TblHSEEmployeeCategories_Delete, L("DeleteTblHSEEmployeeCategory"));

            //var tblHSEEmergencyControlTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyControlTypes, L("TblHSEEmergencyControlTypes"));
            //tblHSEEmergencyControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyControlTypes_Create, L("CreateNewTblHSEEmergencyControlType"));
            //tblHSEEmergencyControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyControlTypes_Edit, L("EditTblHSEEmergencyControlType"));
            //tblHSEEmergencyControlTypes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyControlTypes_Delete, L("DeleteTblHSEEmergencyControlType"));

            //var tblHSEEmergencyTypes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyTypes, L("TblHSEEmergencyTypes"));
            //tblHSEEmergencyTypes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyTypes_Create, L("CreateNewTblHSEEmergencyType"));
            //tblHSEEmergencyTypes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyTypes_Edit, L("EditTblHSEEmergencyType"));
            //tblHSEEmergencyTypes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyTypes_Delete, L("DeleteTblHSEEmergencyType"));

            //var tblHSEEmergencyImpactMagnitudes = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes, L("TblHSEEmergencyImpactMagnitudes"));
            //tblHSEEmergencyImpactMagnitudes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Create, L("CreateNewTblHSEEmergencyImpactMagnitude"));
            //tblHSEEmergencyImpactMagnitudes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Edit, L("EditTblHSEEmergencyImpactMagnitude"));
            //tblHSEEmergencyImpactMagnitudes.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Delete, L("DeleteTblHSEEmergencyImpactMagnitude"));

            //var tblHSEEmergencyProbableOccurrences = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences, L("TblHSEEmergencyProbableOccurrences"));
            //tblHSEEmergencyProbableOccurrences.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Create, L("CreateNewTblHSEEmergencyProbableOccurrence"));
            //tblHSEEmergencyProbableOccurrences.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Edit, L("EditTblHSEEmergencyProbableOccurrence"));
            //tblHSEEmergencyProbableOccurrences.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableOccurrences_Delete, L("DeleteTblHSEEmergencyProbableOccurrence"));

            //var tblHSEEmergencyProbableConsequences = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableConsequences, L("TblHSEEmergencyProbableConsequences"));
            //tblHSEEmergencyProbableConsequences.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Create, L("CreateNewTblHSEEmergencyProbableConsequence"));
            //tblHSEEmergencyProbableConsequences.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Edit, L("EditTblHSEEmergencyProbableConsequence"));
            //tblHSEEmergencyProbableConsequences.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyProbableConsequences_Delete, L("DeleteTblHSEEmergencyProbableConsequence"));

            //var tblHSEEmergencyContactCategories = pages.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactCategories, L("TblHSEEmergencyContactCategories"));
            //tblHSEEmergencyContactCategories.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactCategories_Create, L("CreateNewTblHSEEmergencyContactCategory"));
            //tblHSEEmergencyContactCategories.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactCategories_Edit, L("EditTblHSEEmergencyContactCategory"));
            //tblHSEEmergencyContactCategories.CreateChildPermission(AppPermissions.Pages_TblHSEEmergencyContactCategories_Delete, L("DeleteTblHSEEmergencyContactCategory"));

            //var tblFSCompositionUnits = pages.CreateChildPermission(AppPermissions.Pages_TblFSCompositionUnits, L("TblFSCompositionUnits"));
            //tblFSCompositionUnits.CreateChildPermission(AppPermissions.Pages_TblFSCompositionUnits_Create, L("CreateNewTblFSCompositionUnit"));
            //tblFSCompositionUnits.CreateChildPermission(AppPermissions.Pages_TblFSCompositionUnits_Edit, L("EditTblFSCompositionUnit"));
            //tblFSCompositionUnits.CreateChildPermission(AppPermissions.Pages_TblFSCompositionUnits_Delete, L("DeleteTblFSCompositionUnit"));

            //var tblFSConditions = pages.CreateChildPermission(AppPermissions.Pages_TblFSConditions, L("TblFSConditions"));
            //tblFSConditions.CreateChildPermission(AppPermissions.Pages_TblFSConditions_Create, L("CreateNewTblFSCondition"));
            //tblFSConditions.CreateChildPermission(AppPermissions.Pages_TblFSConditions_Edit, L("EditTblFSCondition"));
            //tblFSConditions.CreateChildPermission(AppPermissions.Pages_TblFSConditions_Delete, L("DeleteTblFSCondition"));

            //var tblFSItems = pages.CreateChildPermission(AppPermissions.Pages_TblFSItems, L("TblFSItems"));
            //tblFSItems.CreateChildPermission(AppPermissions.Pages_TblFSItems_Create, L("CreateNewTblFSItem"));
            //tblFSItems.CreateChildPermission(AppPermissions.Pages_TblFSItems_Edit, L("EditTblFSItem"));
            //tblFSItems.CreateChildPermission(AppPermissions.Pages_TblFSItems_Delete, L("DeleteTblFSItem"));

            //var tblPreRequisitePrograms = pages.CreateChildPermission(AppPermissions.Pages_TblPreRequisitePrograms, L("TblPreRequisitePrograms"));
            //tblPreRequisitePrograms.CreateChildPermission(AppPermissions.Pages_TblPreRequisitePrograms_Create, L("CreateNewTblPreRequisiteProgram"));
            //tblPreRequisitePrograms.CreateChildPermission(AppPermissions.Pages_TblPreRequisitePrograms_Edit, L("EditTblPreRequisiteProgram"));
            //tblPreRequisitePrograms.CreateChildPermission(AppPermissions.Pages_TblPreRequisitePrograms_Delete, L("DeleteTblPreRequisiteProgram"));

            //var tblPostOperationalChecks = pages.CreateChildPermission(AppPermissions.Pages_TblPostOperationalChecks, L("TblPostOperationalChecks"));
            //tblPostOperationalChecks.CreateChildPermission(AppPermissions.Pages_TblPostOperationalChecks_Create, L("CreateNewTblPostOperationalCheck"));
            //tblPostOperationalChecks.CreateChildPermission(AppPermissions.Pages_TblPostOperationalChecks_Edit, L("EditTblPostOperationalCheck"));
            //tblPostOperationalChecks.CreateChildPermission(AppPermissions.Pages_TblPostOperationalChecks_Delete, L("DeleteTblPostOperationalCheck"));

            //var tblPreOperationalChecks = pages.CreateChildPermission(AppPermissions.Pages_TblPreOperationalChecks, L("TblPreOperationalChecks"));
            //tblPreOperationalChecks.CreateChildPermission(AppPermissions.Pages_TblPreOperationalChecks_Create, L("CreateNewTblPreOperationalCheck"));
            //tblPreOperationalChecks.CreateChildPermission(AppPermissions.Pages_TblPreOperationalChecks_Edit, L("EditTblPreOperationalCheck"));
            //tblPreOperationalChecks.CreateChildPermission(AppPermissions.Pages_TblPreOperationalChecks_Delete, L("DeleteTblPreOperationalCheck"));

            //var tblFSPRPCategories = pages.CreateChildPermission(AppPermissions.Pages_TblFSPRPCategories, L("TblFSPRPCategories"));
            //tblFSPRPCategories.CreateChildPermission(AppPermissions.Pages_TblFSPRPCategories_Create, L("CreateNewTblFSPRPCategory"));
            //tblFSPRPCategories.CreateChildPermission(AppPermissions.Pages_TblFSPRPCategories_Edit, L("EditTblFSPRPCategory"));
            //tblFSPRPCategories.CreateChildPermission(AppPermissions.Pages_TblFSPRPCategories_Delete, L("DeleteTblFSPRPCategory"));

            //var tblFSUnits = pages.CreateChildPermission(AppPermissions.Pages_TblFSUnits, L("TblFSUnits"));
            //tblFSUnits.CreateChildPermission(AppPermissions.Pages_TblFSUnits_Create, L("CreateNewTblFSUnit"));
            //tblFSUnits.CreateChildPermission(AppPermissions.Pages_TblFSUnits_Edit, L("EditTblFSUnit"));
            //tblFSUnits.CreateChildPermission(AppPermissions.Pages_TblFSUnits_Delete, L("DeleteTblFSUnit"));

            //var tblITIncidentSubCategories = pages.CreateChildPermission(AppPermissions.Pages_TblITIncidentSubCategories, L("TblITIncidentSubCategories"));
            //tblITIncidentSubCategories.CreateChildPermission(AppPermissions.Pages_TblITIncidentSubCategories_Create, L("CreateNewTblITIncidentSubCategory"));
            //tblITIncidentSubCategories.CreateChildPermission(AppPermissions.Pages_TblITIncidentSubCategories_Edit, L("EditTblITIncidentSubCategory"));
            //tblITIncidentSubCategories.CreateChildPermission(AppPermissions.Pages_TblITIncidentSubCategories_Delete, L("DeleteTblITIncidentSubCategory"));

            //var tblITAssetSubCategories = pages.CreateChildPermission(AppPermissions.Pages_TblITAssetSubCategories, L("TblITAssetSubCategories"));
            //tblITAssetSubCategories.CreateChildPermission(AppPermissions.Pages_TblITAssetSubCategories_Create, L("CreateNewTblITAssetSubCategory"));
            //tblITAssetSubCategories.CreateChildPermission(AppPermissions.Pages_TblITAssetSubCategories_Edit, L("EditTblITAssetSubCategory"));
            //tblITAssetSubCategories.CreateChildPermission(AppPermissions.Pages_TblITAssetSubCategories_Delete, L("DeleteTblITAssetSubCategory"));

            //var tblITAssetCategories = pages.CreateChildPermission(AppPermissions.Pages_TblITAssetCategories, L("TblITAssetCategories"));
            //tblITAssetCategories.CreateChildPermission(AppPermissions.Pages_TblITAssetCategories_Create, L("CreateNewTblITAssetCategory"));
            //tblITAssetCategories.CreateChildPermission(AppPermissions.Pages_TblITAssetCategories_Edit, L("EditTblITAssetCategory"));
            //tblITAssetCategories.CreateChildPermission(AppPermissions.Pages_TblITAssetCategories_Delete, L("DeleteTblITAssetCategory"));

            //var tblITIncidentCategories = pages.CreateChildPermission(AppPermissions.Pages_TblITIncidentCategories, L("TblITIncidentCategories"));
            //tblITIncidentCategories.CreateChildPermission(AppPermissions.Pages_TblITIncidentCategories_Create, L("CreateNewTblITIncidentCategory"));
            //tblITIncidentCategories.CreateChildPermission(AppPermissions.Pages_TblITIncidentCategories_Edit, L("EditTblITIncidentCategory"));
            //tblITIncidentCategories.CreateChildPermission(AppPermissions.Pages_TblITIncidentCategories_Delete, L("DeleteTblITIncidentCategory"));

            //var tblAssetSubCategories = pages.CreateChildPermission(AppPermissions.Pages_TblAssetSubCategories, L("TblAssetSubCategories"));
            //tblAssetSubCategories.CreateChildPermission(AppPermissions.Pages_TblAssetSubCategories_Create, L("CreateNewTblAssetSubCategory"));
            //tblAssetSubCategories.CreateChildPermission(AppPermissions.Pages_TblAssetSubCategories_Edit, L("EditTblAssetSubCategory"));
            //tblAssetSubCategories.CreateChildPermission(AppPermissions.Pages_TblAssetSubCategories_Delete, L("DeleteTblAssetSubCategory"));

            //var tblAssetCategories = pages.CreateChildPermission(AppPermissions.Pages_TblAssetCategories, L("TblAssetCategories"));
            //tblAssetCategories.CreateChildPermission(AppPermissions.Pages_TblAssetCategories_Create, L("CreateNewTblAssetCategory"));
            //tblAssetCategories.CreateChildPermission(AppPermissions.Pages_TblAssetCategories_Edit, L("EditTblAssetCategory"));
            //tblAssetCategories.CreateChildPermission(AppPermissions.Pages_TblAssetCategories_Delete, L("DeleteTblAssetCategory"));

            //var userDesignations = pages.CreateChildPermission(AppPermissions.Pages_UserDesignations, L("UserDesignations"));
            //userDesignations.CreateChildPermission(AppPermissions.Pages_UserDesignations_Create, L("CreateNewUserDesignation"));
            //userDesignations.CreateChildPermission(AppPermissions.Pages_UserDesignations_Edit, L("EditUserDesignation"));
            //userDesignations.CreateChildPermission(AppPermissions.Pages_UserDesignations_Delete, L("DeleteUserDesignation"));

            //var externalIssueImpacts = pages.CreateChildPermission(AppPermissions.Pages_ExternalIssueImpacts, L("ExternalIssueImpacts"));
            //externalIssueImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssueImpacts_Create, L("CreateNewExternalIssueImpact"));
            //externalIssueImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssueImpacts_Edit, L("EditExternalIssueImpact"));
            //externalIssueImpacts.CreateChildPermission(AppPermissions.Pages_ExternalIssueImpacts_Delete, L("DeleteExternalIssueImpact"));

            //var externalIssues = pages.CreateChildPermission(AppPermissions.Pages_ExternalIssues, L("ExternalIssues"));
            //externalIssues.CreateChildPermission(AppPermissions.Pages_ExternalIssues_Create, L("CreateNewExternalIssue"));
            //externalIssues.CreateChildPermission(AppPermissions.Pages_ExternalIssues_Edit, L("EditExternalIssue"));
            //externalIssues.CreateChildPermission(AppPermissions.Pages_ExternalIssues_Delete, L("DeleteExternalIssue"));

            //var contextImpacts = pages.CreateChildPermission(AppPermissions.Pages_ContextImpacts, L("ContextImpacts"));
            //contextImpacts.CreateChildPermission(AppPermissions.Pages_ContextImpacts_Create, L("CreateNewContextImpact"));
            //contextImpacts.CreateChildPermission(AppPermissions.Pages_ContextImpacts_Edit, L("EditContextImpact"));
            //contextImpacts.CreateChildPermission(AppPermissions.Pages_ContextImpacts_Delete, L("DeleteContextImpact"));

            //var contextIssues = pages.CreateChildPermission(AppPermissions.Pages_ContextIssues, L("ContextIssues"), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext));
            //contextIssues.CreateChildPermission(AppPermissions.Pages_ContextIssues_Create, L("CreateNewContextIssue"));
            //contextIssues.CreateChildPermission(AppPermissions.Pages_ContextIssues_Edit, L("EditContextIssue"));
            //contextIssues.CreateChildPermission(AppPermissions.Pages_ContextIssues_Delete, L("DeleteContextIssue"));

            //var issueCategories = pages.CreateChildPermission(AppPermissions.Pages_IssueCategories, L("IssueCategories"), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext));
            //issueCategories.CreateChildPermission(AppPermissions.Pages_IssueCategories_Create, L("CreateNewIssueCategory"));
            //issueCategories.CreateChildPermission(AppPermissions.Pages_IssueCategories_Edit, L("EditIssueCategory"));
            //issueCategories.CreateChildPermission(AppPermissions.Pages_IssueCategories_Delete, L("DeleteIssueCategory"));

            //var issueTypes = pages.CreateChildPermission(AppPermissions.Pages_IssueTypes, L("IssueTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.OrganizationalContext));
            //issueTypes.CreateChildPermission(AppPermissions.Pages_IssueTypes_Create, L("CreateNewIssueType"));
            //issueTypes.CreateChildPermission(AppPermissions.Pages_IssueTypes_Edit, L("EditIssueType"));
            //issueTypes.CreateChildPermission(AppPermissions.Pages_IssueTypes_Delete, L("DeleteIssueType"));

            //var equipments = pages.CreateChildPermission(AppPermissions.Pages_Equipments, L("Equipments"));
            //equipments.CreateChildPermission(AppPermissions.Pages_Equipments_Create, L("CreateNewEquipment"));
            //equipments.CreateChildPermission(AppPermissions.Pages_Equipments_Edit, L("EditEquipment"));
            //equipments.CreateChildPermission(AppPermissions.Pages_Equipments_Delete, L("DeleteEquipment"));

            //var assetTypes = pages.CreateChildPermission(AppPermissions.Pages_AssetTypes, L("AssetTypes"));
            //assetTypes.CreateChildPermission(AppPermissions.Pages_AssetTypes_Create, L("CreateNewAssetType"));
            //assetTypes.CreateChildPermission(AppPermissions.Pages_AssetTypes_Edit, L("EditAssetType"));
            //assetTypes.CreateChildPermission(AppPermissions.Pages_AssetTypes_Delete, L("DeleteAssetType"));

            //var calibrations = pages.CreateChildPermission(AppPermissions.Pages_Calibrations, L("Calibrations"));
            //calibrations.CreateChildPermission(AppPermissions.Pages_Calibrations_Create, L("CreateNewCalibration"));
            //calibrations.CreateChildPermission(AppPermissions.Pages_Calibrations_Edit, L("EditCalibration"));
            //calibrations.CreateChildPermission(AppPermissions.Pages_Calibrations_Delete, L("DeleteCalibration"));

            //var followUps = pages.CreateChildPermission(AppPermissions.Pages_FollowUps, L("FollowUps"));
            //followUps.CreateChildPermission(AppPermissions.Pages_FollowUps_Create, L("CreateNewFollowUp"));
            //followUps.CreateChildPermission(AppPermissions.Pages_FollowUps_Edit, L("EditFollowUp"));
            //followUps.CreateChildPermission(AppPermissions.Pages_FollowUps_Delete, L("DeleteFollowUp"));

            //var actionPlanResposibilities = pages.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities, L("ActionPlanResposibilities"));
            //actionPlanResposibilities.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities_Create, L("CreateNewActionPlanResposibility"));
            //actionPlanResposibilities.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities_Edit, L("EditActionPlanResposibility"));
            //actionPlanResposibilities.CreateChildPermission(AppPermissions.Pages_ActionPlanResposibilities_Delete, L("DeleteActionPlanResposibility"));

            //var actionPlans = pages.CreateChildPermission(AppPermissions.Pages_ActionPlans, L("ActionPlans"));
            //actionPlans.CreateChildPermission(AppPermissions.Pages_ActionPlans_Create, L("CreateNewActionPlan"));
            //actionPlans.CreateChildPermission(AppPermissions.Pages_ActionPlans_Edit, L("EditActionPlan"));
            //actionPlans.CreateChildPermission(AppPermissions.Pages_ActionPlans_Delete, L("DeleteActionPlan"));

            var objectives = pages.CreateChildPermission(AppPermissions.Pages_Objectives, L("Objectives"), featureDependency: new SimpleFeatureDependency(AppFeatures.OKR));
            objectives.CreateChildPermission(AppPermissions.Pages_Objectives_Create, L("CreateNewObjective"));
            objectives.CreateChildPermission(AppPermissions.Pages_Objectives_Edit, L("EditObjective"));
            objectives.CreateChildPermission(AppPermissions.Pages_Objectives_Delete, L("DeleteObjective"));

            var objectiveLevels = objectives.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels, L("ObjectiveLevels"), featureDependency: new SimpleFeatureDependency(AppFeatures.OKR));
            objectiveLevels.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels_Create, L("CreateNewObjectiveLevel"));
            objectiveLevels.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels_Edit, L("EditObjectiveLevel"));
            objectiveLevels.CreateChildPermission(AppPermissions.Pages_ObjectiveLevels_Delete, L("DeleteObjectiveLevel"));
            //var ltMonitoringFrequencies = pages.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies, L("LTMonitoringFrequencies"));
            //ltMonitoringFrequencies.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies_Create, L("CreateNewLTMonitoringFrequency"));
            //ltMonitoringFrequencies.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies_Edit, L("EditLTMonitoringFrequency"));
            //ltMonitoringFrequencies.CreateChildPermission(AppPermissions.Pages_LTMonitoringFrequencies_Delete, L("DeleteLTMonitoringFrequency"));

            //var ltProcesses = pages.CreateChildPermission(AppPermissions.Pages_LTProcesses, L("LTProcesses"));
            //ltProcesses.CreateChildPermission(AppPermissions.Pages_LTProcesses_Create, L("CreateNewLTProcess"));
            //ltProcesses.CreateChildPermission(AppPermissions.Pages_LTProcesses_Edit, L("EditLTProcess"));
            //ltProcesses.CreateChildPermission(AppPermissions.Pages_LTProcesses_Delete, L("DeleteLTProcess"));

            //var documentChangeRights = pages.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights, L("DocumentChangeRights"));
            //documentChangeRights.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights_Create, L("CreateNewDocumentChangeRight"));
            //documentChangeRights.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights_Edit, L("EditDocumentChangeRight"));
            //documentChangeRights.CreateChildPermission(AppPermissions.Pages_DocumentChangeRights_Delete, L("DeleteDocumentChangeRight"));

            //var documentViewRights = pages.CreateChildPermission(AppPermissions.Pages_DocumentViewRights, L("DocumentViewRights"));
            //documentViewRights.CreateChildPermission(AppPermissions.Pages_DocumentViewRights_Create, L("CreateNewDocumentViewRight"));
            //documentViewRights.CreateChildPermission(AppPermissions.Pages_DocumentViewRights_Edit, L("EditDocumentViewRight"));
            //documentViewRights.CreateChildPermission(AppPermissions.Pages_DocumentViewRights_Delete, L("DeleteDocumentViewRight"));

            //var documentFlowLines = pages.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines, L("DocumentFlowLines"));
            //documentFlowLines.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines_Create, L("CreateNewDocumentFlowLine"));
            //documentFlowLines.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines_Edit, L("EditDocumentFlowLine"));
            //documentFlowLines.CreateChildPermission(AppPermissions.Pages_DocumentFlowLines_Delete, L("DeleteDocumentFlowLine"));

            //var documentManagementReviewers = pages.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers, L("DocumentManagementReviewers"));
            //documentManagementReviewers.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers_Create, L("CreateNewDocumentManagementReviewer"));
            //documentManagementReviewers.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers_Edit, L("EditDocumentManagementReviewer"));
            //documentManagementReviewers.CreateChildPermission(AppPermissions.Pages_DocumentManagementReviewers_Delete, L("DeleteDocumentManagementReviewer"));

            //var agendaTasks = pages.CreateChildPermission(AppPermissions.Pages_AgendaTasks, L("AgendaTasks"));
            //agendaTasks.CreateChildPermission(AppPermissions.Pages_AgendaTasks_Create, L("CreateNewAgendaTask"));
            //agendaTasks.CreateChildPermission(AppPermissions.Pages_AgendaTasks_Edit, L("EditAgendaTask"));
            //agendaTasks.CreateChildPermission(AppPermissions.Pages_AgendaTasks_Delete, L("DeleteAgendaTask"));

            //var agendaMinutes = pages.CreateChildPermission(AppPermissions.Pages_AgendaMinutes, L("AgendaMinutes"));
            //agendaMinutes.CreateChildPermission(AppPermissions.Pages_AgendaMinutes_Create, L("CreateNewAgendaMinute"));
            //agendaMinutes.CreateChildPermission(AppPermissions.Pages_AgendaMinutes_Edit, L("EditAgendaMinute"));
            //agendaMinutes.CreateChildPermission(AppPermissions.Pages_AgendaMinutes_Delete, L("DeleteAgendaMinute"));

            //var managementReviewParticipants = pages.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants, L("ManagementReviewParticipants"));
            //managementReviewParticipants.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants_Create, L("CreateNewManagementReviewParticipant"));
            //managementReviewParticipants.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants_Edit, L("EditManagementReviewParticipant"));
            //managementReviewParticipants.CreateChildPermission(AppPermissions.Pages_ManagementReviewParticipants_Delete, L("DeleteManagementReviewParticipant"));

            //var managementReviewAgendas = pages.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas, L("ManagementReviewAgendas"));
            //managementReviewAgendas.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas_Create, L("CreateNewManagementReviewAgenda"));
            //managementReviewAgendas.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas_Edit, L("EditManagementReviewAgenda"));
            //managementReviewAgendas.CreateChildPermission(AppPermissions.Pages_ManagementReviewAgendas_Delete, L("DeleteManagementReviewAgenda"));

            var managementReviews = pages.CreateChildPermission(AppPermissions.Pages_ManagementReviews, L("ManagementReviews"), featureDependency: new SimpleFeatureDependency(AppFeatures.MeetingManagement));
            managementReviews.CreateChildPermission(AppPermissions.Pages_ManagementReviews_Create, L("CreateNewManagementReview"));
            managementReviews.CreateChildPermission(AppPermissions.Pages_ManagementReviews_Edit, L("EditManagementReview"));
            managementReviews.CreateChildPermission(AppPermissions.Pages_ManagementReviews_Delete, L("DeleteManagementReview"));

            var ltMeetingTypes = managementReviews.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes, L("LTMeetingTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.MeetingManagement));
            ltMeetingTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes_Create, L("CreateNewLTMeetingType"));
            ltMeetingTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes_Edit, L("EditLTMeetingType"));
            ltMeetingTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTMeetingTypes_Delete, L("DeleteLTMeetingType"));

            var meetingAgendas = managementReviews.CreateChildPermission(AppPermissions.Pages_MeetingAgendas, L("MeetingAgendas"), featureDependency: new SimpleFeatureDependency(AppFeatures.MeetingManagement));
            meetingAgendas.CreateChildPermission(AppPermissions.Pages_MeetingAgendas_Create, L("CreateNewMeetingAgenda"));
            meetingAgendas.CreateChildPermission(AppPermissions.Pages_MeetingAgendas_Edit, L("EditMeetingAgenda"));
            meetingAgendas.CreateChildPermission(AppPermissions.Pages_MeetingAgendas_Delete, L("DeleteMeetingAgenda"));

            var documentManagements = pages.CreateChildPermission(AppPermissions.Pages_DocumentManagements, L("DocumentManagements"), featureDependency: new SimpleFeatureDependency(AppFeatures.DocumentsManagement));
            documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentManagements_Create, L("CreateNewDocumentManagement"));
            documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentManagements_Edit, L("EditDocumentManagement"));
            documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentManagements_Delete, L("DeleteDocumentManagement"));

            var documentCategories = documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentCategories, L("DocumentCategories"), featureDependency: new SimpleFeatureDependency(AppFeatures.DocumentsManagement));
            documentCategories.CreateChildPermission(AppPermissions.Pages_DocumentCategories_Create, L("CreateNewDocumentCategory"));
            documentCategories.CreateChildPermission(AppPermissions.Pages_DocumentCategories_Edit, L("EditDocumentCategory"));
            documentCategories.CreateChildPermission(AppPermissions.Pages_DocumentCategories_Delete, L("DeleteDocumentCategory"));

            var documentTypes = documentManagements.CreateChildPermission(AppPermissions.Pages_DocumentTypes, L("DocumentTypes"), featureDependency: new SimpleFeatureDependency(AppFeatures.DocumentsManagement));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Create, L("CreateNewDocumentType"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Edit, L("EditDocumentType"));
            documentTypes.CreateChildPermission(AppPermissions.Pages_DocumentTypes_Delete, L("DeleteDocumentType"));

            var internalAuditSchedules = pages.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules, L("InternalAuditSchedules"), featureDependency: new SimpleFeatureDependency(AppFeatures.AuditManagement));
            internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules_Create, L("CreateNewInternalAuditSchedule"));
            internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules_Edit, L("EditInternalAuditSchedule"));
            internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_InternalAuditSchedules_Delete, L("DeleteInternalAuditSchedule"));

            var checklistDetails = internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_ChecklistDetails, L("ChecklistDetails"), featureDependency: new SimpleFeatureDependency(AppFeatures.AuditManagement));
            checklistDetails.CreateChildPermission(AppPermissions.Pages_ChecklistDetails_Create, L("CreateNewChecklistDetail"));
            checklistDetails.CreateChildPermission(AppPermissions.Pages_ChecklistDetails_Edit, L("EditChecklistDetail"));
            checklistDetails.CreateChildPermission(AppPermissions.Pages_ChecklistDetails_Delete, L("DeleteChecklistDetail"));

            //var appmasterresourcetype = pages.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype, L("Appmasterresourcetype"));
            //appmasterresourcetype.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype_Create, L("CreateNewAppmasterresourcetype"));
            //appmasterresourcetype.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype_Edit, L("EditAppmasterresourcetype"));
            //appmasterresourcetype.CreateChildPermission(AppPermissions.Pages_Appmasterresourcetype_Delete, L("DeleteAppmasterresourcetype"));

            // pages.CreateChildPermission(AppPermissions.Pages_DemoUiComponents, L("DemoUiComponents"));

            var administration = pages.CreateChildPermission(AppPermissions.Pages_Administration, L("Administration"));

            //var autidTypeTranslates = administration.CreateChildPermission(AppPermissions.Pages_Administration_AutidTypeTranslates, L("AutidTypeTranslates"), multiTenancySides: MultiTenancySides.Host);
            //autidTypeTranslates.CreateChildPermission(AppPermissions.Pages_Administration_AutidTypeTranslates_Create, L("CreateNewAutidTypeTranslate"), multiTenancySides: MultiTenancySides.Host);
            //autidTypeTranslates.CreateChildPermission(AppPermissions.Pages_Administration_AutidTypeTranslates_Edit, L("EditAutidTypeTranslate"), multiTenancySides: MultiTenancySides.Host);
            //autidTypeTranslates.CreateChildPermission(AppPermissions.Pages_Administration_AutidTypeTranslates_Delete, L("DeleteAutidTypeTranslate"), multiTenancySides: MultiTenancySides.Host);

            //var reports = administration.CreateChildPermission(AppPermissions.Pages_Administration_Reports, L("Reports"));
            //reports.CreateChildPermission(AppPermissions.Pages_Administration_Reports_Create, L("CreateNewReport"));
            //reports.CreateChildPermission(AppPermissions.Pages_Administration_Reports_Edit, L("EditReport"));
            //reports.CreateChildPermission(AppPermissions.Pages_Administration_Reports_Delete, L("DeleteReport"));

            var sectors = administration.CreateChildPermission(AppPermissions.Pages_Administration_Sectors, L("Sectors"), multiTenancySides: MultiTenancySides.Host);
            sectors.CreateChildPermission(AppPermissions.Pages_Administration_Sectors_Create, L("CreateNewSector"));
            sectors.CreateChildPermission(AppPermissions.Pages_Administration_Sectors_Edit, L("EditSector"));
            sectors.CreateChildPermission(AppPermissions.Pages_Administration_Sectors_Delete, L("DeleteSector"));

            //var recordPermissions = administration.CreateChildPermission(AppPermissions.Pages_Administration_RecordPermissions, L("RecordPermissions"));
            //recordPermissions.CreateChildPermission(AppPermissions.Pages_Administration_RecordPermissions_Create, L("CreateNewRecordPermission"));
            //recordPermissions.CreateChildPermission(AppPermissions.Pages_Administration_RecordPermissions_Edit, L("EditRecordPermission"));
            //recordPermissions.CreateChildPermission(AppPermissions.Pages_Administration_RecordPermissions_Delete, L("DeleteRecordPermission"));

            //var riskTypeExamples = administration.CreateChildPermission(AppPermissions.Pages_Administration_RiskTypeExamples, L("RiskTypeExamples"));
            //riskTypeExamples.CreateChildPermission(AppPermissions.Pages_Administration_RiskTypeExamples_Create, L("CreateNewRiskTypeExample"));
            //riskTypeExamples.CreateChildPermission(AppPermissions.Pages_Administration_RiskTypeExamples_Edit, L("EditRiskTypeExample"));
            //riskTypeExamples.CreateChildPermission(AppPermissions.Pages_Administration_RiskTypeExamples_Delete, L("DeleteRiskTypeExample"));

            //var kpiEntries = administration.CreateChildPermission(AppPermissions.Pages_Administration_KPIEntries, L("KPIEntries"));
            //kpiEntries.CreateChildPermission(AppPermissions.Pages_Administration_KPIEntries_Create, L("CreateNewKPIEntry"));
            //kpiEntries.CreateChildPermission(AppPermissions.Pages_Administration_KPIEntries_Edit, L("EditKPIEntry"));
            //kpiEntries.CreateChildPermission(AppPermissions.Pages_Administration_KPIEntries_Delete, L("DeleteKPIEntry"));

            //var todoPriorities = administration.CreateChildPermission(AppPermissions.Pages_Administration_TodoPriorities, L("TodoPriorities"));
            //todoPriorities.CreateChildPermission(AppPermissions.Pages_Administration_TodoPriorities_Create, L("CreateNewTodoPriority"));
            //todoPriorities.CreateChildPermission(AppPermissions.Pages_Administration_TodoPriorities_Edit, L("EditTodoPriority"));
            //todoPriorities.CreateChildPermission(AppPermissions.Pages_Administration_TodoPriorities_Delete, L("DeleteTodoPriority"));

            //var todoStatuses = administration.CreateChildPermission(AppPermissions.Pages_Administration_TodoStatuses, L("TodoStatuses"));
            //todoStatuses.CreateChildPermission(AppPermissions.Pages_Administration_TodoStatuses_Create, L("CreateNewTodoStatus"));
            //todoStatuses.CreateChildPermission(AppPermissions.Pages_Administration_TodoStatuses_Edit, L("EditTodoStatus"));
            //todoStatuses.CreateChildPermission(AppPermissions.Pages_Administration_TodoStatuses_Delete, L("DeleteTodoStatus"));

            //var tblQMSAuditTypes = administration.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditTypes, L("TblQMSAuditTypes"));
            //tblQMSAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditTypes_Create, L("CreateNewTblQMSAuditType"));
            //tblQMSAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditTypes_Edit, L("EditTblQMSAuditType"));
            //tblQMSAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditTypes_Delete, L("DeleteTblQMSAuditType"));

            //var tblQMSAuditCriterias = administration.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditCriterias, L("TblQMSAuditCriterias"));
            //tblQMSAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Create, L("CreateNewTblQMSAuditCriteria"));
            //tblQMSAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Edit, L("EditTblQMSAuditCriteria"));
            //tblQMSAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Delete, L("DeleteTblQMSAuditCriteria"));

            var ltAuditCriterias = internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias, L("LTAuditCriterias"), featureDependency: new SimpleFeatureDependency(AppFeatures.AuditManagement));
            ltAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias_Create, L("CreateNewLTAuditCriteria"));
            ltAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias_Edit, L("EditLTAuditCriteria"));
            ltAuditCriterias.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditCriterias_Delete, L("DeleteLTAuditCriteria"));

            var ltAuditTypes = internalAuditSchedules.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes, L("LTAuditTypes"));
            ltAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes_Create, L("CreateNewLTAuditType"));
            ltAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes_Edit, L("EditLTAuditType"));
            ltAuditTypes.CreateChildPermission(AppPermissions.Pages_Administration_LTAuditTypes_Delete, L("DeleteLTAuditType"));

            var ltDesignations = administration.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations, L("LTDesignations"));
            ltDesignations.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations_Create, L("CreateNewLTDesignation"));
            ltDesignations.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations_Edit, L("EditLTDesignation"));
            ltDesignations.CreateChildPermission(AppPermissions.Pages_Administration_LTDesignations_Delete, L("DeleteLTDesignation"));

            var tblTeams = administration.CreateChildPermission(AppPermissions.Pages_TblTeams, L("TblTeams"));
            tblTeams.CreateChildPermission(AppPermissions.Pages_TblTeams_Create, L("CreateNewTblTeam"));
            tblTeams.CreateChildPermission(AppPermissions.Pages_TblTeams_Edit, L("EditTblTeam"));
            tblTeams.CreateChildPermission(AppPermissions.Pages_TblTeams_Delete, L("DeleteTblTeam"));
            //var tbltests = administration.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests, L("Tbltests"));
            //tbltests.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests_Create, L("CreateNewTbltest"));
            //tbltests.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests_Edit, L("EditTbltest"));
            //tbltests.CreateChildPermission(AppPermissions.Pages_Administration_Tbltests_Delete, L("DeleteTbltest"));

            var roles = administration.CreateChildPermission(AppPermissions.Pages_Administration_Roles, L("Roles"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Create, L("CreatingNewRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Edit, L("EditingRole"));
            roles.CreateChildPermission(AppPermissions.Pages_Administration_Roles_Delete, L("DeletingRole"));

            var users = administration.CreateChildPermission(AppPermissions.Pages_Administration_Users, L("Users"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Create, L("CreatingNewUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Edit, L("EditingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Delete, L("DeletingUser"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_ChangePermissions, L("ChangingPermissions"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Impersonation, L("LoginForUsers"));
            users.CreateChildPermission(AppPermissions.Pages_Administration_Users_Unlock, L("Unlock"));

            var languages = administration.CreateChildPermission(AppPermissions.Pages_Administration_Languages, L("Languages"));
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Create, L("CreatingNewLanguage"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Edit, L("EditingLanguage"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_Delete, L("DeletingLanguages"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            languages.CreateChildPermission(AppPermissions.Pages_Administration_Languages_ChangeTexts, L("ChangingTexts"));

            administration.CreateChildPermission(AppPermissions.Pages_Administration_AuditLogs, L("AuditLogs"));

            var organizationUnits = administration.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits, L("OrganizationUnits"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageOrganizationTree, L("ManagingOrganizationTree"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageMembers, L("ManagingMembers"));
            organizationUnits.CreateChildPermission(AppPermissions.Pages_Administration_OrganizationUnits_ManageRoles, L("ManagingRoles"));

            //administration.CreateChildPermission(AppPermissions.Pages_Administration_UiCustomization, L("VisualSettings"));

            //var webhooks = administration.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription, L("Webhooks"));
            //webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Create, L("CreatingWebhooks"));
            //webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Edit, L("EditingWebhooks"));
            //webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_ChangeActivity, L("ChangingWebhookActivity"));
            //webhooks.CreateChildPermission(AppPermissions.Pages_Administration_WebhookSubscription_Detail, L("DetailingSubscription"));
            //webhooks.CreateChildPermission(AppPermissions.Pages_Administration_Webhook_ListSendAttempts, L("ListingSendAttempts"));
            //webhooks.CreateChildPermission(AppPermissions.Pages_Administration_Webhook_ResendWebhook, L("ResendingWebhook"));

            //var dynamicParameters = administration.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters, L("DynamicParameters"));
            //dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters_Create, L("CreatingDynamicParameters"));
            //dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters_Edit, L("EditingDynamicParameters"));
            //dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameters_Delete, L("DeletingDynamicParameters"));

            //var dynamicParameterValues = dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue, L("DynamicParameterValue"));
            //dynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue_Create, L("CreatingDynamicParameterValue"));
            //dynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue_Edit, L("EditingDynamicParameterValue"));
            //dynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_DynamicParameterValue_Delete, L("DeletingDynamicParameterValue"));

            //var entityDynamicParameters = dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters, L("EntityDynamicParameters"));
            //entityDynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters_Create, L("CreatingEntityDynamicParameters"));
            //entityDynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters_Edit, L("EditingEntityDynamicParameters"));
            //entityDynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameters_Delete, L("DeletingEntityDynamicParameters"));

            //var entityDynamicParameterValues = dynamicParameters.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue, L("EntityDynamicParameterValue"));
            //entityDynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue_Create, L("CreatingEntityDynamicParameterValue"));
            //entityDynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue_Edit, L("EditingEntityDynamicParameterValue"));
            //entityDynamicParameterValues.CreateChildPermission(AppPermissions.Pages_Administration_EntityDynamicParameterValue_Delete, L("DeletingEntityDynamicParameterValue"));

            //TENANT-SPECIFIC PERMISSIONS

            pages.CreateChildPermission(AppPermissions.Pages_Tenant_Dashboard, L("Dashboard"), multiTenancySides: MultiTenancySides.Tenant);
            //pages.CreateChildPermission(AppPermissions.HelloWorldPermission, L("Dashboard"), multiTenancySides: MultiTenancySides.Tenant);

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Tenant_SubscriptionManagement, L("Subscription"), multiTenancySides: MultiTenancySides.Tenant);

            //HOST-SPECIFIC PERMISSIONS

            var editions = pages.CreateChildPermission(AppPermissions.Pages_Editions, L("Editions"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Create, L("CreatingNewEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Edit, L("EditingEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_Delete, L("DeletingEdition"), multiTenancySides: MultiTenancySides.Host);
            editions.CreateChildPermission(AppPermissions.Pages_Editions_MoveTenantsToAnotherEdition, L("MoveTenantsToAnotherEdition"), multiTenancySides: MultiTenancySides.Host);

            var tenants = pages.CreateChildPermission(AppPermissions.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Create, L("CreatingNewTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Edit, L("EditingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_ChangeFeatures, L("ChangingFeatures"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Delete, L("DeletingTenant"), multiTenancySides: MultiTenancySides.Host);
            tenants.CreateChildPermission(AppPermissions.Pages_Tenants_Impersonation, L("LoginForTenants"), multiTenancySides: MultiTenancySides.Host);

            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Settings, L("Settings"), multiTenancySides: MultiTenancySides.Host);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Maintenance, L("Maintenance"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_HangfireDashboard, L("HangfireDashboard"), multiTenancySides: _isMultiTenancyEnabled ? MultiTenancySides.Host : MultiTenancySides.Tenant);
            administration.CreateChildPermission(AppPermissions.Pages_Administration_Host_Dashboard, L("Dashboard"), multiTenancySides: MultiTenancySides.Host);
        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, GRCConsts.LocalizationSourceName);
        }
    }
}