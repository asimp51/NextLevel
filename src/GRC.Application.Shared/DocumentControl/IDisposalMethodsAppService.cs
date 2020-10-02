using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDisposalMethodsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDisposalMethodForViewDto>> GetAll(GetAllDisposalMethodsInput input);

        Task<GetDisposalMethodForViewDto> GetDisposalMethodForView(int id);

		Task<GetDisposalMethodForEditOutput> GetDisposalMethodForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDisposalMethodDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDisposalMethodsToExcel(GetAllDisposalMethodsForExcelInput input);

		
    }
}