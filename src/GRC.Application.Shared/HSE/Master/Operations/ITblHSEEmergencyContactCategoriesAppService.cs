using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.HSE.Master.Operations
{
    public interface ITblHSEEmergencyContactCategoriesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblHSEEmergencyContactCategoryForViewDto>> GetAll(GetAllTblHSEEmergencyContactCategoriesInput input);

        Task<GetTblHSEEmergencyContactCategoryForViewDto> GetTblHSEEmergencyContactCategoryForView(int id);

		Task<GetTblHSEEmergencyContactCategoryForEditOutput> GetTblHSEEmergencyContactCategoryForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblHSEEmergencyContactCategoryDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblHSEEmergencyContactCategoriesToExcel(GetAllTblHSEEmergencyContactCategoriesForExcelInput input);

		
    }
}