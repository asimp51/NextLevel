using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;

namespace GRC.MOC
{
    public interface ITypeOfChangesAppService : IApplicationService
    {
        Task<PagedResultDto<GetTypeOfChangeForViewDto>> GetAll(GetAllTypeOfChangesInput input);

        Task<GetTypeOfChangeForViewDto> GetTypeOfChangeForView(int id);

        Task<GetTypeOfChangeForEditOutput> GetTypeOfChangeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditTypeOfChangeDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetTypeOfChangesToExcel(GetAllTypeOfChangesForExcelInput input);

    }
}