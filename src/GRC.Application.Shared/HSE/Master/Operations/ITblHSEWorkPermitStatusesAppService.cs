using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEWorkPermitStatusesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEWorkPermitStatusForViewDto>> GetAll(GetAllTblHSEWorkPermitStatusesInput input);

        Task<GetTblHSEWorkPermitStatusForViewDto> GetTblHSEWorkPermitStatusForView(int id);

		Task<GetTblHSEWorkPermitStatusForEditOutput> GetTblHSEWorkPermitStatusForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEWorkPermitStatusDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEWorkPermitStatusesToExcel(GetAllTblHSEWorkPermitStatusesForExcelInput input);

		
    }
}