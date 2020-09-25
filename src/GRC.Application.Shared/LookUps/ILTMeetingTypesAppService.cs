using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface ILTMeetingTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLTMeetingTypeForViewDto>> GetAll(GetAllLTMeetingTypesInput input);

        Task<GetLTMeetingTypeForViewDto> GetLTMeetingTypeForView(int id);

		Task<GetLTMeetingTypeForEditOutput> GetLTMeetingTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLTMeetingTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLTMeetingTypesToExcel(GetAllLTMeetingTypesForExcelInput input);

		
    }
}