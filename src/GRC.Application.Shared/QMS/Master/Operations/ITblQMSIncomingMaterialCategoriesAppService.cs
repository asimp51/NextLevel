using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.Operations
{
    public interface ITblQMSIncomingMaterialCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSIncomingMaterialCategoryForViewDto>> GetAll(GetAllTblQMSIncomingMaterialCategoriesInput input);

        Task<GetTblQMSIncomingMaterialCategoryForViewDto> GetTblQMSIncomingMaterialCategoryForView(int id);

		Task<GetTblQMSIncomingMaterialCategoryForEditOutput> GetTblQMSIncomingMaterialCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSIncomingMaterialCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSIncomingMaterialCategoriesToExcel(GetAllTblQMSIncomingMaterialCategoriesForExcelInput input);

		
    }
}