using DevExpress.DataAccess.Web;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.DataSources;
using GRC.Web.Areas.App.Models.Risks;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace GRC.Web.Areas.App.Services
{
    [IgnoreAntiforgeryToken]
    public class ObjectDataSourceWizardTypeProvider : IObjectDataSourceWizardTypeProvider
    {
        public IEnumerable<Type> GetAvailableTypes(string context)
        {
            return new[] {
                typeof(EmployeeList),
                typeof(RiskDataSource),
                typeof(MeetingDataSource),
                typeof(StrategyDataSource),
                typeof(AuditDataSource),
                typeof(TodoDataSource),
                typeof(KPIDataSource)
            };
        }
    }

    public class ObjectDataSourceConstructorFilterService : IObjectDataSourceConstructorFilterService
    {
        readonly IObjectDataSourceWizardTypeProvider wizardTypeProvider;

        public ObjectDataSourceConstructorFilterService(IObjectDataSourceWizardTypeProvider wizardTypeProvider)
        {
            this.wizardTypeProvider = wizardTypeProvider ?? throw new ArgumentNullException(nameof(wizardTypeProvider));
        }

        public IEnumerable<ConstructorInfo> Filter(Type dataSourceType, IEnumerable<ConstructorInfo> constructors)
        {
            if (wizardTypeProvider.GetAvailableTypes(null).Contains(dataSourceType))
            {
                return constructors.Where(x => !x.GetParameters().Any());
            }

            return constructors;
        }
    }

    //[IgnoreAntiforgeryToken]
    //public class ObjectDataSourceWizardCustomTypeProvider : IObjectDataSourceWizardTypeProvider
    //{
    //    public IEnumerable<Type> GetAvailableTypes(string context)
    //    {
    //        return new[] { typeof(EmployeeList) };
    //    }
    //}
}
