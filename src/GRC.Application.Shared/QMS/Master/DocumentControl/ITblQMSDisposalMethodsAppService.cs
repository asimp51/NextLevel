using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.DocumentControl
{
    public interface ITblQMSDisposalMethodsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSDisposalMethodForViewDto>> GetAll(GetAllTblQMSDisposalMethodsInput input);

        Task<GetTblQMSDisposalMethodForViewDto> GetTblQMSDisposalMethodForView(int id);

		Task<GetTblQMSDisposalMethodForEditOutput> GetTblQMSDisposalMethodForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSDisposalMethodDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSDisposalMethodsToExcel(GetAllTblQMSDisposalMethodsForExcelInput input);

		
    }
}