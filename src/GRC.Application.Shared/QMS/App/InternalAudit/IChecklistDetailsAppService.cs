using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.QMS.App.InternalAudit
{
    public interface IChecklistDetailsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAll(GetAllChecklistDetailsInput input);

        Task<GetChecklistDetailForViewDto> GetChecklistDetailForView(int id);

		Task<GetChecklistDetailForEditOutput> GetChecklistDetailForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditChecklistDetailDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetChecklistDetailsToExcel(GetAllChecklistDetailsForExcelInput input);

		
    }
}