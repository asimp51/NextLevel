using Abp.Application.Features;
using Abp.Localization;
using Abp.Runtime.Validation;
using Abp.UI.Inputs;

namespace GRC.Features
{
    public class AppFeatureProvider : FeatureProvider
    {
        public override void SetFeatures(IFeatureDefinitionContext context)
        {
            context.Create(
                AppFeatures.MaxUserCount,
                defaultValue: "0", //0 = unlimited
                displayName: L("MaximumUserCount"),
                description: L("MaximumUserCount_Description"),
                inputType: new SingleLineStringInputType(new NumericValueValidator(0, int.MaxValue))
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                ValueTextNormalizer = value => value == "0" ? L("Unlimited") : new FixedLocalizableString(value),
                IsVisibleOnPricingTable = true
            };

            context.Create(
                AppFeatures.MaxNonUserCount,
                defaultValue: "0", //0 = unlimited
                displayName: L("MaximumNonUserCount"),
                description: L("MaximumNonUserCount_Description"),
                inputType: new SingleLineStringInputType(new NumericValueValidator(0, int.MaxValue))
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                ValueTextNormalizer = value => value == "0" ? L("Unlimited") : new FixedLocalizableString(value),
                IsVisibleOnPricingTable = true
            };

            //#region ######## Example Features - You can delete them #########

            //context.Create("TestTenantScopeFeature", "false", L("TestTenantScopeFeature"), scope: FeatureScopes.Tenant);
            //context.Create("TestEditionScopeFeature", "false", L("TestEditionScopeFeature"), scope: FeatureScopes.Edition);

            //context.Create(
            //    AppFeatures.TestCheckFeature,
            //    defaultValue: "false",
            //    displayName: L("TestCheckFeature"),
            //    inputType: new CheckboxInputType()
            //)[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            //{
            //    IsVisibleOnPricingTable = true,
            //    TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            //};

            //context.Create(
            //    AppFeatures.TestCheckFeature2,
            //    defaultValue: "true",
            //    displayName: L("TestCheckFeature2"),
            //    inputType: new CheckboxInputType()
            //)[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            //{
            //    IsVisibleOnPricingTable = true,
            //    TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            //};

            //#endregion

            var chatFeature = context.Create(
                AppFeatures.ChatFeature,
                defaultValue: "false",
                displayName: L("ChatFeature"),
                inputType: new CheckboxInputType()
            );

            chatFeature.CreateChildFeature(
                AppFeatures.TenantToTenantChatFeature,
                defaultValue: "false",
                displayName: L("TenantToTenantChatFeature"),
                inputType: new CheckboxInputType()
            );

            chatFeature.CreateChildFeature(
                AppFeatures.TenantToHostChatFeature,
                defaultValue: "false",
                displayName: L("TenantToHostChatFeature"),
                inputType: new CheckboxInputType()
            );


            // AI

            var aIeature = context.Create(
                AppFeatures.AIFeature,
                defaultValue: "false",
                displayName: L("AIFeature"),
                inputType: new CheckboxInputType()
            );
            ///  Module


            var moduleFeature = context.Create(
               AppFeatures.ModuleFeature,
               defaultValue: "false",
               displayName: L("Modules"),
               inputType: new CheckboxInputType()
           );

            moduleFeature.CreateChildFeature(
                AppFeatures.AuditManagement,
                defaultValue: "false",
                displayName: L("AuditManagement"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.CorrectiveActions,
                defaultValue: "false",
                displayName: L("CorrectiveActionsManagement"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.MOC,
                defaultValue: "false",
                displayName: L("ManagementOfChanges"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.KPIs,
                defaultValue: "false",
                displayName: L("KPIManagement"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.MeetingManagement,
                defaultValue: "false",
                displayName: L("Meetings"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.OrganizationalContext,
                defaultValue: "false",
                displayName: L("ContextOfOrganization"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.FormBuilder,
                defaultValue: "false",
                displayName: L("FormBuilder"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.WorkManagement,
                defaultValue: "false",
                displayName: L("Projects"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.DocumentsManagement,
                defaultValue: "false",
                displayName: L("DocumentedInformation"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.DataVisualization,
                defaultValue: "false",
                displayName: L("AnalyticsTwelves"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.OrganizationChart,
                defaultValue: "false",
                displayName: L("OrganizationalCharts"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.TaskManagement,
                defaultValue: "false",
                displayName: L("TaskManagement"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };
            moduleFeature.CreateChildFeature(
              AppFeatures.InspectionsManagement,
              defaultValue: "false",
              displayName: L("InspectionManagement"),
              inputType: new CheckboxInputType()
          )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
          {
              IsVisibleOnPricingTable = true,
              TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
          };


            moduleFeature.CreateChildFeature(
                AppFeatures.IncidentsManagement,
                defaultValue: "false",
                displayName: L("IncidentManagement"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };

            moduleFeature.CreateChildFeature(
                AppFeatures.OKR,
                defaultValue: "false",
                displayName: L("ObjectiveAndKeyResults"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };
            moduleFeature.CreateChildFeature(
               AppFeatures.SalesVisitManager,
               defaultValue: "false",
               displayName: L("SalesVisitManager"),
               inputType: new CheckboxInputType()
           )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
           {
               IsVisibleOnPricingTable = true,
               TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
           };

            moduleFeature.CreateChildFeature(
                AppFeatures.Risk,
                defaultValue: "false",
                displayName: L("RiskManagement"),
                inputType: new CheckboxInputType()
            )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
            {
                IsVisibleOnPricingTable = true,
                TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
            };
            moduleFeature.CreateChildFeature(
               AppFeatures.Training,
               defaultValue: "false",
               displayName: L("Training"),
               inputType: new CheckboxInputType()
           )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
           {
               IsVisibleOnPricingTable = true,
               TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
           };

            moduleFeature.CreateChildFeature(
               AppFeatures.BCM,
               defaultValue: "false",
               displayName: L("BusinessImpacts"),
               inputType: new CheckboxInputType()
           )[FeatureMetadata.CustomFeatureKey] = new FeatureMetadata
           {
               IsVisibleOnPricingTable = true,
               TextHtmlColor = value => value == "true" ? "#5cb85c" : "#d9534f"
           };
        }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, GRCConsts.LocalizationSourceName);
        }
    }
}
