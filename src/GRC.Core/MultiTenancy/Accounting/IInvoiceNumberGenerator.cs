using System.Threading.Tasks;
using Abp.Dependency;

namespace GRC.MultiTenancy.Accounting
{
    public interface IInvoiceNumberGenerator : ITransientDependency
    {
        Task<string> GetNewInvoiceNumber();
    }
}