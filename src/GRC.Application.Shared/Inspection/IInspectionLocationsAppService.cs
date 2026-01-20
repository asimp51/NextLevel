using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection
{
    public interface IInspectionLocationsAppService : IApplicationService
    {
        Task<PagedResultDto<GetInspectionLocationForViewDto>> GetAll(GetAllInspectionLocationsInput input);

        Task<GetInspectionLocationForEditOutput> GetInspectionLocationForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditInspectionLocationDto input);

        Task Delete(EntityDto input);

    }
}