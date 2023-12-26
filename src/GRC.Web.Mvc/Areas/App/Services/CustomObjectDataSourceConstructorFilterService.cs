using DevExpress.DataAccess.Web;
using GRC.Web.Areas.App.DataSources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace GRC.Web.Areas.App.Services
{
    public class CustomObjectDataSourceConstructorFilterService : IObjectDataSourceConstructorFilterService
    {
        public IEnumerable<ConstructorInfo> Filter(Type dataSourceType, IEnumerable<ConstructorInfo> constructors)
        {
            if (dataSourceType == typeof(EmployeeList))
                return constructors;
            else
                return constructors.Where(x => x.GetParameters().Length > 0);
        }
    }

}
