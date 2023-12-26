using DevExpress.DataAccess.Web;
using GRC.Web.Areas.App.DataSources;
using System;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Services
{
    public class ObjectDataSourceWizardCustomTypeProvider : IObjectDataSourceWizardTypeProvider
    {
        public IEnumerable<Type> GetAvailableTypes(string context)
        {
            return new[] { typeof(EmployeeList) };
        }
    }

}
