using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface IManagementReviewAgendasAppService : IApplicationService 
    {
        Task<PagedResultDto<GetManagementReviewAgendaForViewDto>> GetAll(GetAllManagementReviewAgendasInput input);

        Task<GetManagementReviewAgendaForViewDto> GetManagementReviewAgendaForView(int id);

		Task<GetManagementReviewAgendaForEditOutput> GetManagementReviewAgendaForEdit(EntityDto input);
        Task<object> UpdateTask(CreateOrEditManagementReviewAgendaDto input);
        Task<object> UpdateNotes(UpdateManagementReviewAgendaDto input);
        Task<object> CreateOrEdit(CreateOrEditManagementReviewAgendaDto input);
        Task<object> Update(EntityDto input);

        Task Delete(EntityDto input);

		Task<FileDto> GetManagementReviewAgendasToExcel(GetAllManagementReviewAgendasForExcelInput input);

		
    }
}