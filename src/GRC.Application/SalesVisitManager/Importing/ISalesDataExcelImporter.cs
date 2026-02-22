using System.Collections.Generic;
using Abp.Dependency;
using GRC.SalesVisitManager.Dtos;

namespace GRC.SalesVisitManager.Importing
{
    public interface ISalesDataExcelImporter : ITransientDependency
    {
        List<ImportSalesCompanyDto> GetCompaniesFromExcel(byte[] fileBytes);
    }
}
