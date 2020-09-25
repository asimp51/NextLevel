using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using GRC.MultiTenancy.Accounting.Dto;

namespace GRC.MultiTenancy.Accounting
{
    public interface IInvoiceAppService
    {
        Task<InvoiceDto> GetInvoiceInfo(EntityDto<long> input);

        Task CreateInvoice(CreateInvoiceDto input);
    }
}
