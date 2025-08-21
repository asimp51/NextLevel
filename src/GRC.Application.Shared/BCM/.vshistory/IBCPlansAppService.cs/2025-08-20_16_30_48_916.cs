using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GRC.BCM
{
    public interface IBCPlansAppService : IApplicationService
    {
        Task<PagedResultDto<GetBCPlanForViewDto>> GetAll(GetAllBCPlansInput input);
        Task<string> UploadDocument(IFormFile file, string path);
        Task<GetBCPlanForEditOutput> GetBCPlanForEdit(EntityDto input);

        Task<object> CreateOrEdit(CreateOrEditBCPlanDto input);

        Task Delete(EntityDto input);

        Task<List<BCPlanTblTeamLookupTableDto>> GetAllTblTeamForTableDropdown();

        Task<List<BCPlanBCRevoveryStrategyLookupTableDto>> GetAllBCRevoveryStrategyForTableDropdown();

        Task<List<BCPlanBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown();

    }
}