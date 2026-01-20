using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inspection.Dtos;
using GRC.Dto;

namespace GRC.Inspection
{
    public interface IInpectionTypesAppService : IApplicationService
    {
        Task<PagedResultDto<GetInpectionTypeForViewDto>> GetAll(GetAllInpectionTypesInput input);

        Task<GetInpectionTypeForEditOutput> GetInpectionTypeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditInpectionTypeDto input);

        Task Delete(EntityDto input);

    }
}