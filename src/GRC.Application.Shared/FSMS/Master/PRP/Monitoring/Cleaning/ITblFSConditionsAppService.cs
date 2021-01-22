using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning
{
    public interface ITblFSConditionsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblFSConditionForViewDto>> GetAll(GetAllTblFSConditionsInput input);

        Task<GetTblFSConditionForViewDto> GetTblFSConditionForView(int id);

		Task<GetTblFSConditionForEditOutput> GetTblFSConditionForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblFSConditionDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblFSConditionsToExcel(GetAllTblFSConditionsForExcelInput input);

		
    }
}