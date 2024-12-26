using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCMatrixesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCMatrixForViewDto>> GetAll(GetAllBCMatrixesInput input);

        Task<GetBCMatrixForEditOutput> GetBCMatrixForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditBCMatrixDto input);

        Task Delete(EntityDto input);

    }
}