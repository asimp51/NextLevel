using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.Planning.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.Planning
{
    public interface ITblFSCompositionUnitsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblFSCompositionUnitForViewDto>> GetAll(GetAllTblFSCompositionUnitsInput input);

        Task<GetTblFSCompositionUnitForViewDto> GetTblFSCompositionUnitForView(int id);

		Task<GetTblFSCompositionUnitForEditOutput> GetTblFSCompositionUnitForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblFSCompositionUnitDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblFSCompositionUnitsToExcel(GetAllTblFSCompositionUnitsForExcelInput input);

		
    }
}