using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.Operations
{
    public interface ITblQMSBreakdownCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSBreakdownCategoryForViewDto>> GetAll(GetAllTblQMSBreakdownCategoriesInput input);

        Task<GetTblQMSBreakdownCategoryForViewDto> GetTblQMSBreakdownCategoryForView(int id);

		Task<GetTblQMSBreakdownCategoryForEditOutput> GetTblQMSBreakdownCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSBreakdownCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSBreakdownCategoriesToExcel(GetAllTblQMSBreakdownCategoriesForExcelInput input);

		
    }
}