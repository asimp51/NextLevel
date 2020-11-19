namespace GRC.Web.Areas.App.Startup
{
    public class AppPageNames
    {
        public static class Common
        {
            public const string Calibrations = "CalibrationManagement.Calibrations";
            public const string FollowUps = "ObjectiveManagement.FollowUps";
            public const string ActionPlanResposibilities = "ObjectiveManagement.ActionPlanResposibilities";
            public const string ActionPlans = "ObjectiveManagement.ActionPlans";
            public const string Objectives = "ObjectiveManagement.Objectives";
            public const string LTMonitoringFrequencies = "LookUps.LTMonitoringFrequencies";
            public const string LTProcesses = "LookUps.LTProcesses";
            public const string ObjectiveLevels = "LookUps.ObjectiveLevels";
            public const string DocumentChangeRights = "DocumentControl.DocumentChangeRights";
            public const string DocumentViewRights = "DocumentControl.DocumentViewRights";
            public const string DocumentFlowLines = "DocumentControl.DocumentFlowLines";
            public const string DocumentManagementReviewers = "DocumentControl.DocumentManagementReviewers";
            public const string AgendaTasks = "MRM.AgendaTasks";
            public const string AgendaMinutes = "MRM.AgendaMinutes";
            public const string ManagementReviewParticipants = "MRM.ManagementReviewParticipants";
            public const string ManagementReviewAgendas = "MRM.ManagementReviewAgendas";
            public const string ManagementReviews = "MRM.ManagementReviews";
            public const string ChecklistSubClauses = "InternalAudit.ChecklistSubClauses";
            public const string ManagementSystemTypes = "LookUps.ManagementSystemTypes";
            public const string OrganizationProcesses = "InternalAudit.OrganizationProcesses";
            public const string ChecklistQuestionOrganizationProcesses = "InternalAudit.ChecklistQuestionOrganizationProcesses";
            public const string ChecklistQuestions = "InternalAudit.ChecklistQuestions";
            public const string ChecklistMasters = "InternalAudit.ChecklistMasters";
            public const string DocumentManagements = "DocumentControl.DocumentManagements";
            public const string DisposalMethods = "DocumentControl.DisposalMethods";
            public const string MediaTypes = "DocumentControl.MediaTypes";
            public const string DocumentCategories = "DocumentControl.DocumentCategories";
            public const string DocumentTypes = "DocumentControl.DocumentTypes";
            public const string InternalAuditActivityAuditTeams = "InternalAudit.InternalAuditActivityAuditTeams";
            public const string InternalAuditActivityAuditors = "InternalAudit.InternalAuditActivityAuditors";
            public const string InternalAuditActivities = "InternalAudit.InternalAuditActivities";
            public const string InternalAuditPlanAuditTeams = "InternalAudit.InternalAuditPlanAuditTeams";
            public const string InternalAuditPlanAuditors = "InternalAudit.InternalAuditPlanAuditors";
            public const string InternalAuditPlans = "InternalAudit.InternalAuditPlans";
            public const string InternalAuditScheduleAuditCriteriases = "InternalAudit.InternalAuditScheduleAuditCriteriases";
            public const string InternalAuditScheduleDepartmentses = "InterAudit.InternalAuditScheduleDepartmentses";
            public const string MeetingAgendas = "MRM.MeetingAgendas";
            public const string InternalAuditSchedules = "InterAudit.InternalAuditSchedules";
            public const string LTMeetingTypes = "Administration.LookUps.LTMeetingTypes";
            public const string LTAuditCriterias = "Administration.LookUps.LTAuditCriterias";
            public const string LTAuditTypes = "Administration.LookUps.LTAuditTypes";
            public const string LTDesignations = "Administration.LookUps.LTDesignations";
            public const string Appmasterresourcetype = "LookUps.Appmasterresourcetype";
         
            public const string Administration = "Administration";
            public const string Roles = "Administration.Roles";
            public const string Users = "Administration.Users";
            public const string AuditLogs = "Administration.AuditLogs";
            public const string OrganizationUnits = "Administration.OrganizationUnits";
            public const string Languages = "Administration.Languages";
            public const string DemoUiComponents = "Administration.DemoUiComponents";
            public const string UiCustomization = "Administration.UiCustomization";
            public const string WebhookSubscriptions = "Administration.WebhookSubscriptions";
            public const string DynamicEntityParameters = "Administration.DynamicEntityParameters";
            public const string DynamicParameters = "Administration.DynamicParameters";
            public const string EntityDynamicParameters = "Administration.EntityDynamicParameters";
        }

        public static class Application
        {
            public const string QMSMaster = "QMSMaster";
            public const string AuditType = "QMSMaster.AuditType";
            public const string Users = "QMSMaster.AuditCriteria";
            public const string AuditLogs = "QMSMaster.AuditFinding";
            public const string OrganizationUnits = "QMSMaster.OrganizationUnits";
            public const string Languages = "QMSMaster.Languages";
            public const string DemoUiComponents = "QMSMaster.DemoUiComponents";
            public const string UiCustomization = "QMSMaster.UiCustomization";
            public const string WebhookSubscriptions = "QMSMaster.WebhookSubscriptions";
            public const string DynamicEntityParameters = "QMSMaster.DynamicEntityParameters";
            public const string DynamicParameters = "QMSMaster.DynamicParameters";
            public const string EntityDynamicParameters = "QMSMaster.EntityDynamicParameters";

            public const string AuditManagement = "Audit Management";
            public const string CAPAManagement = "CAPA Management";


            public const string Scope = "ContextOfOrganization.Scope";
            public const string ContextOfOrganization = "ContextOfOrganization";
            public const string InternalIssues = "ContextOfOrganization.InternalIssues";
            public const string ExternalIssues = "ContextOfOrganization.ExternalIssues";
            public const string LifeCycleManagement = "ContextOfOrganization.LifeCycleManagement";
            public const string InterestedParty = "ContextOfOrganization.InterestedParty";

            public const string HR = "HR";
            public const string Department = "HR.Department";
            public const string Designation = "HR.Designation";
            public const string Employee = "HR.Employee";
            public const string IdealCompetence = "HR.IdealCompetence";
            public const string CompetenceEvaluation = "HR.CompetenceEvaluation";
            public const string Training = "HR.Training";

            public const string Marketing = "Marketing";
            public const string Enquiry = "Marketing.Enquiry";
            public const string EnquiryFollowup = "Marketing.EnquiryFollowup";
            public const string EnquiryInternalPurposal = "Marketing.EnquiryInternalPurposal";
            public const string CustomerFeedback = "Marketing.CustomerFeedback";


            public const string DesignAndDevelopment = "DesignAndDevelopment";
            public const string DesignAndDevelopmentChanges = "DesignAndDevelopment.DesignAndDevelopmentChanges";

            public const string Purchase = "Purchase";
            public const string SupplierRegistration = "Purchase.SupplierRegistration";
            public const string PurchaseOrder = "Purchase.PurchaseOrder";
            public const string SupplierReevaluation = "Purchase.SupplierReevaluation";

            public const string Operations = "Operations";
            public const string RawMaterial = "Operations.RawMaterial";
            public const string ProductServiceProject = "Operations.ProductServiceProject";
            public const string WorkOrder = "Operations.WorkOrder";
            public const string ProcessIdentification = "Operations.ProcessIdentification";
            public const string OperationPlanning = "Operations.OperationPlanning";
            public const string ProcessValidation = "Operations.ProcessValidation";
            public const string ExecutionPlan = "Operations.ExecutionPlan";
            public const string Equipment = "Operations.Equipment";
            public const string CalibrationSchedule = "Operations.CalibrationSchedule";
            public const string CalibrationLog = "Operations.CalibrationLog";
            public const string PreventiveMaintenanceSchedule = "Operations.PreventiveMaintenanceSchedule";
            public const string PreventiveMaintenanceLog = "Operations.PreventiveMaintenanceLog";
            public const string BreakdownRecord = "Operations.BreakdownRecord";
            public const string ExternalProperty = "Operations.ExternalProperty";
            public const string KPI = "Operations.KPI";
            public const string ChangeManagement = "Operations.ChangeManagement";

            public const string PolicyAndObjective = "PolicyAndObjective";
            public const string Policy = "PolicyAndObjective.Policy";
            public const string Objective = "PolicyAndObjective.Objective";


            public const string Quality = "Quality";
            public const string IncomingInpectionQualityPlan = "Quality.IncomingInpectionQualityPlan";
            public const string InProcessQualityPlan = "Quality.InProcessQualityPlan";
            public const string FinalInpectionQualityPlan = "Quality.FinalInpectionQualityPlan";
            public const string IncomingInpectionQualityRecord = "Quality.IncomingInpectionQualityRecord";
            public const string InProcessQualityRecord = "Quality.InProcessQualityRecord";
            public const string FinalInpectionQualityRecord = "Quality.FinalInpectionQualityRecord";
            public const string Improvement = "Quality.Improvement";

            public const string DocumentedInformation = "DocumentedInformation";
            public const string Manuals = "DocumentedInformation.Manuals";
            public const string Documents = "DocumentedInformation.Documents";
            public const string ExternalDocuments = "DocumentedInformation.ExternalDocuments";

            public const string NonConformance = "NonConformance";

            public const string InternalAudit = "InternalAudit";
            public const string InternalAuditPlan = "InternalAudit.InternalAuditPlan";
            public const string InternalAuditSchedule = "InternalAudit.InternalAuditSchedule";
            public const string InternalAuditReport = "InternalAudit.InternalAuditReport";
            public const string InternalAuditChecklistMaster = "InternalAudit.InternalAuditChecklistMaster";

            public const string MRM = "MRM";
            public const string MRMAgendas = "MRM.MRMAgendas";

            public const string HSEPlanning = "HSEPlanning";
            public const string AspectImpactAssessment = "HSEPlanning.AspectImpactAssessment";
            public const string HazardandRiskAssessment = "HSEPlanning.HazardandRiskAssessment";
            public const string AspectReassessment = "HSEPlanning.AspectReassessment";
            public const string HazardReassessment = "HSEPlanning.HazardReassessment";

            public const string ComplianceObligation = "ComplianceObligation";

            public const string WasteManagement = "WasteManagement";
            public const string AirEmissionProfile = "WasteManagement.AirEmissionProfile";
            public const string WaterWasteProfile = "WasteManagement.WaterWasteProfile";
            public const string SolidWasteProfile = "WasteManagement.SolidWasteProfile";
            public const string AirEmissionMonitoring = "WasteManagement.AirEmissionMonitoring";
            public const string WaterWasteMonitoring = "WasteManagement.WaterWasteMonitoring";
            public const string SolidWasteMonitoring = "WasteManagement.SolidWasteMonitoring";

            public const string HSEOperations = "HSEOperations";
            public const string PlanningEmergency = "HSEOperations.PlanningEmergency";
            public const string TestingEmergency = "HSEOperations.TestingEmergency";
            public const string ActualEmergency = "HSEOperations.ActualEmergency";
            public const string WorkPermit = "HSEOperations.WorkPermit";
            public const string HazardousMaterial = "HSEOperations.HazardousMaterial";
            public const string MaterialSafetyDataSheet = "HSEOperations.MaterialSafetyDataSheet";
            public const string PPEMaster = "HSEOperations.PPEMaster";
            public const string PPEInspection = "HSEOperations.PPEInspection";
            public const string PPEProcess = "HSEOperations.PPEProcess";
            public const string AccidentIncident = "HSEOperations.AccidentIncident";
            public const string CalculateLTRTARASR = "HSEOperations.CalculateLTR/TAR/ASR";

            public const string PerformanceEvaluation = "PerformanceEvaluation";
            public const string HSEChecklist = "PerformanceEvaluation.HSEChecklist";
            public const string HSEInspection = "PerformanceEvaluation.HSEInspection";



            public const string RiskManagement = "Risk Management";
            public const string RiskAndOpportunity = "Risk and Opportunity";
            public const string OpportunityManagement = "Opportunity Management";
            public const string ProcedureManagement = "Procedure Management";
            public const string DocumentManagement = "Document Management";
            public const string RecordManagement = "Record Management";
            public const string ObjectiveManagement = "Objective Management";
            public const string ManagementReview = "Management Review";
            public const string CalibrationManagement = "Calibration Management";
           // public const string AuditManagement = "Audit Management";
           // public const string AuditManagement = "Audit Management";


        }

        public static class Host
        {
            public const string Tenants = "Tenants";
            public const string Editions = "Editions";
            public const string Maintenance = "Administration.Maintenance";
            public const string Settings = "Administration.Settings.Host";
            public const string Dashboard = "Dashboard";
        }

        public static class Tenant
        {
            public const string Dashboard = "Dashboard.Tenant";
            public const string Settings = "Administration.Settings.Tenant";
            public const string SubscriptionManagement = "Administration.SubscriptionManagement.Tenant";
        }
    }
}
