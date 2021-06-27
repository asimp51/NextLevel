using GRC.DocumentControl;
using GRC.Improvement;
using GRC.Common;
using GRC.ObjectiveManagement;
using GRC.MRM;
using System;
using System.Linq;
using Abp.Organizations;
using GRC.Authorization.Roles;
using GRC.MultiTenancy;

namespace GRC.EntityHistory
{
    public static class EntityHistoryHelper
    {
        public const string EntityHistoryConfigurationName = "EntityHistory";

        public static readonly Type[] HostSideTrackedTypes =
        {
            typeof(DocumentManagement),
            typeof(ImprovementProject),
            typeof(ApplicationComments),
            typeof(KeyResult),
            typeof(Todolist),
            typeof(AgendaTask),
            typeof(OrganizationUnit), typeof(Role), typeof(Tenant)
        };

        public static readonly Type[] TenantSideTrackedTypes =
        {
            typeof(DocumentManagement),
            typeof(ImprovementProject),
            typeof(ApplicationComments),
            typeof(KeyResult),
            typeof(Todolist),
            typeof(AgendaTask),
            typeof(OrganizationUnit), typeof(Role)
        };

        public static readonly Type[] TrackedTypes =
            HostSideTrackedTypes
                .Concat(TenantSideTrackedTypes)
                .GroupBy(type => type.FullName)
                .Select(types => types.First())
                .ToArray();
    }
}
