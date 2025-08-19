using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;

namespace GRC.BCM
{
    public interface IBCResourcesAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCResourceForViewDto>> GetAll(GetAllBCResourcesInput input);

        Task<GetBCResourceForEditOutput> GetBCResourceForEdit(EntityDto input);
        Task<GetBCResourceForEditOutput> GetBCAllResource();

        Task CreateOrEdit(CreateOrEditBCResourceDto input);

        Task Delete(EntityDto input);

        Task<List<string>> GetSubcategoriesByResourceCategory(string resourceCategory);

    }
}