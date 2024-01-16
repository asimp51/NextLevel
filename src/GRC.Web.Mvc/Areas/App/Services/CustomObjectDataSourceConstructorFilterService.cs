using DevExpress.DataAccess.Web;
using GRC.Web.Areas.App.DataSources;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace GRC.Web.Areas.App.Services
{
    [IgnoreAntiforgeryToken]
    public class CustomObjectDataSourceConstructorFilterService : IObjectDataSourceConstructorFilterService
    {
        readonly IObjectDataSourceWizardTypeProvider wizardTypeProvider;

        public CustomObjectDataSourceConstructorFilterService(IObjectDataSourceWizardTypeProvider wizardTypeProvider)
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
        //public IEnumerable<ConstructorInfo> Filter(Type dataSourceType, IEnumerable<ConstructorInfo> constructors)
        //{
        //    if (dataSourceType == typeof(EmployeeList))
        //        return constructors;
        //    else
        //        return constructors.Where(x => x.GetParameters().Length > 0);
        //}
    }

}
