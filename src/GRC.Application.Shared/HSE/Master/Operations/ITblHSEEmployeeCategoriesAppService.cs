using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmployeeCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmployeeCategoryForViewDto>> GetAll(GetAllTblHSEEmployeeCategoriesInput input);

        Task<GetTblHSEEmployeeCategoryForViewDto> GetTblHSEEmployeeCategoryForView(int id);

		Task<GetTblHSEEmployeeCategoryForEditOutput> GetTblHSEEmployeeCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmployeeCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmployeeCategoriesToExcel(GetAllTblHSEEmployeeCategoriesForExcelInput input);

		
    }
}