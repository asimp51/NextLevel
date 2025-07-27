using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.MOC
{
    public interface IMOCSubCategoriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetMOCSubCategoryForViewDto>> GetAll(GetAllMOCSubCategoriesInput input);

        Task<GetMOCSubCategoryForEditOutput> GetMOCSubCategoryForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditMOCSubCategoryDto input);

        Task Delete(EntityDto input);

        Task<List<MOCSubCategoryMOCCategoryLookupTableDto>> GetAllMOCCategoryForTableDropdown();

    }
}