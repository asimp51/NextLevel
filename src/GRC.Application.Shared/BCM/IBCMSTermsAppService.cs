using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCMSTermsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCMSTermForViewDto>> GetAll(GetAllBCMSTermsInput input);

        Task<GetBCMSTermForEditOutput> GetBCMSTermForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCMSTermDto input);

        Task Delete(EntityDto input);

    }
}