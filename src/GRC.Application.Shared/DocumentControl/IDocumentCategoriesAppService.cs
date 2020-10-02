using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IDocumentCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetDocumentCategoryForViewDto>> GetAll(GetAllDocumentCategoriesInput input);

        Task<GetDocumentCategoryForViewDto> GetDocumentCategoryForView(int id);

		Task<GetDocumentCategoryForEditOutput> GetDocumentCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditDocumentCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetDocumentCategoriesToExcel(GetAllDocumentCategoriesForExcelInput input);

		
    }
}