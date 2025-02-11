using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface IManagementReviewParticipantsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetManagementReviewParticipantForViewDto>> GetAll(GetAllManagementReviewParticipantsInput input);

        Task<GetManagementReviewParticipantForViewDto> GetManagementReviewParticipantForView(int id);

		Task<GetManagementReviewParticipantForEditOutput> GetManagementReviewParticipantForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditManagementReviewParticipantDto input);

		Task Delete(ManagementReviewParticipantDto input);

		Task<FileDto> GetManagementReviewParticipantsToExcel(GetAllManagementReviewParticipantsForExcelInput input);

		
    }
}