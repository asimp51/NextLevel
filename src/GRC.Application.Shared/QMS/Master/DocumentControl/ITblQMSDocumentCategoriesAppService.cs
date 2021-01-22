using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.DocumentControl
{
    public interface ITblQMSDocumentCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSDocumentCategoryForViewDto>> GetAll(GetAllTblQMSDocumentCategoriesInput input);

        Task<GetTblQMSDocumentCategoryForViewDto> GetTblQMSDocumentCategoryForView(int id);

		Task<GetTblQMSDocumentCategoryForEditOutput> GetTblQMSDocumentCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSDocumentCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSDocumentCategoriesToExcel(GetAllTblQMSDocumentCategoriesForExcelInput input);

		
    }
}