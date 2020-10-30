using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MRM.Dtos;
using GRC.Dto;


namespace GRC.MRM
{
    public interface IManagementReviewsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetManagementReviewForViewDto>> GetAll(GetAllManagementReviewsInput input);

        Task<GetManagementReviewForViewDto> GetManagementReviewForView(int id);

		Task<GetManagementReviewForEditOutput> GetManagementReviewForEdit(EntityDto input);

        Task<object> CreateOrEdit(CreateOrEditManagementReviewDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetManagementReviewsToExcel(GetAllManagementReviewsForExcelInput input);

		
    }
}