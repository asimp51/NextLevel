using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.PRP.Monitoring
{
    public interface ITblPreRequisiteProgramsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblPreRequisiteProgramForViewDto>> GetAll(GetAllTblPreRequisiteProgramsInput input);

        Task<GetTblPreRequisiteProgramForViewDto> GetTblPreRequisiteProgramForView(int id);

		Task<GetTblPreRequisiteProgramForEditOutput> GetTblPreRequisiteProgramForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblPreRequisiteProgramDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblPreRequisiteProgramsToExcel(GetAllTblPreRequisiteProgramsForExcelInput input);

		
    }
}