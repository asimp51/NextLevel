using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.Operations
{
    public interface ITblQMSProductCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSProductCategoryForViewDto>> GetAll(GetAllTblQMSProductCategoriesInput input);

        Task<GetTblQMSProductCategoryForViewDto> GetTblQMSProductCategoryForView(int id);

		Task<GetTblQMSProductCategoryForEditOutput> GetTblQMSProductCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSProductCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSProductCategoriesToExcel(GetAllTblQMSProductCategoriesForExcelInput input);

		
    }
}