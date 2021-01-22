using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.Recal.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.Recal
{
    public interface ITblFSUnitsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblFSUnitForViewDto>> GetAll(GetAllTblFSUnitsInput input);

        Task<GetTblFSUnitForViewDto> GetTblFSUnitForView(int id);

		Task<GetTblFSUnitForEditOutput> GetTblFSUnitForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblFSUnitDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblFSUnitsToExcel(GetAllTblFSUnitsForExcelInput input);

		
    }
}