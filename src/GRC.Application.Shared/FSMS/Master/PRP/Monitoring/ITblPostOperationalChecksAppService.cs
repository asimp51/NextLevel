using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.PRP.Monitoring
{
    public interface ITblPostOperationalChecksAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblPostOperationalCheckForViewDto>> GetAll(GetAllTblPostOperationalChecksInput input);

        Task<GetTblPostOperationalCheckForViewDto> GetTblPostOperationalCheckForView(int id);

		Task<GetTblPostOperationalCheckForEditOutput> GetTblPostOperationalCheckForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblPostOperationalCheckDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblPostOperationalChecksToExcel(GetAllTblPostOperationalChecksForExcelInput input);

		
    }
}