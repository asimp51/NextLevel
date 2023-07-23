using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.KPIManagement.Dtos;
using GRC.Dto;

namespace GRC.KPIManagement
{
    public interface IKPICategoriesAppService : IApplicationService
    {
        Task<PagedResultDto<GetKPICategoryForViewDto>> GetAll(GetAllKPICategoriesInput input);

        Task<GetKPICategoryForViewDto> GetKPICategoryForView(int id);

        Task<GetKPICategoryForEditOutput> GetKPICategoryForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditKPICategoryDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetKPICategoriesToExcel(GetAllKPICategoriesForExcelInput input);

    }
}