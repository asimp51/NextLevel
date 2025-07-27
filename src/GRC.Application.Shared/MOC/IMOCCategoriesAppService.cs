using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;

namespace GRC.MOC
{
    public interface IMOCCategoriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetMOCCategoryForViewDto>> GetAll(GetAllMOCCategoriesInput input);

        Task<GetMOCCategoryForEditOutput> GetMOCCategoryForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditMOCCategoryDto input);

        Task Delete(EntityDto input);

    }
}