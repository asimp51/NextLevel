using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning
{
    public interface ITblFSItemsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblFSItemForViewDto>> GetAll(GetAllTblFSItemsInput input);

        Task<GetTblFSItemForViewDto> GetTblFSItemForView(int id);

		Task<GetTblFSItemForEditOutput> GetTblFSItemForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblFSItemDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblFSItemsToExcel(GetAllTblFSItemsForExcelInput input);

		
    }
}