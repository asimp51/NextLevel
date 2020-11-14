using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.ObjectiveManagement.Dtos;
using GRC.Dto;


namespace GRC.ObjectiveManagement
{
    public interface IFollowUpsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetFollowUpForViewDto>> GetAll(GetAllFollowUpsInput input);

        Task<GetFollowUpForViewDto> GetFollowUpForView(int id);

		Task<GetFollowUpForEditOutput> GetFollowUpForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditFollowUpDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetFollowUpsToExcel(GetAllFollowUpsForExcelInput input);

		
    }
}