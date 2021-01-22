using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.PRP.Monitoring
{
    public interface ITblPreOperationalChecksAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblPreOperationalCheckForViewDto>> GetAll(GetAllTblPreOperationalChecksInput input);

        Task<GetTblPreOperationalCheckForViewDto> GetTblPreOperationalCheckForView(int id);

		Task<GetTblPreOperationalCheckForEditOutput> GetTblPreOperationalCheckForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblPreOperationalCheckDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblPreOperationalChecksToExcel(GetAllTblPreOperationalChecksForExcelInput input);

		
    }
}