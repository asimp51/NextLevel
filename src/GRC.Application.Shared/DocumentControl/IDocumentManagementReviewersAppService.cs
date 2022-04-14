using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentManagementReviewersAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentManagementReviewerForViewDto>> GetAll(GetAllDocumentManagementReviewersInput input);

        Task<GetDocumentManagementReviewerForViewDto> GetDocumentManagementReviewerForView(int id);

		Task<GetDocumentManagementReviewerForEditOutput> GetDocumentManagementReviewerForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentManagementReviewerDto input);
        Task UpdateReviewer(CreateOrEditDocumentManagementReviewerDto input);


        Task Delete(EntityDto input);

		Task<FileDto> GetDocumentManagementReviewersToExcel(GetAllDocumentManagementReviewersForExcelInput input);

		
    }
}