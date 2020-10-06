using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IChecklistMastersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetChecklistMasterForViewDto>> GetAll(GetAllChecklistMastersInput input);

        Task<GetChecklistMasterForViewDto> GetChecklistMasterForView(int id);

		Task<GetChecklistMasterForEditOutput> GetChecklistMasterForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditChecklistMasterDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetChecklistMastersToExcel(GetAllChecklistMastersForExcelInput input);

		
    }
}