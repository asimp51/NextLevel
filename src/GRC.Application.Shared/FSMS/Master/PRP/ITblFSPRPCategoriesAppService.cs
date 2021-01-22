using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.FSMS.Master.PRP.Dtos;
using GRC.Dto;


namespace GRC.FSMS.Master.PRP
{
    public interface ITblFSPRPCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblFSPRPCategoryForViewDto>> GetAll(GetAllTblFSPRPCategoriesInput input);

        Task<GetTblFSPRPCategoryForViewDto> GetTblFSPRPCategoryForView(int id);

		Task<GetTblFSPRPCategoryForEditOutput> GetTblFSPRPCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblFSPRPCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblFSPRPCategoriesToExcel(GetAllTblFSPRPCategoriesForExcelInput input);

		
    }
}