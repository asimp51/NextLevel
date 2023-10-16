using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IRiskTypeExamplesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskTypeExampleForViewDto>> GetAll(GetAllRiskTypeExamplesInput input);

        Task<GetRiskHazardForEditOutput> GetRiskTypeExampleForView(string Activityname);

        Task<GetRiskTypeExampleForEditOutput> GetRiskTypeExampleForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskTypeExampleDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskTypeExamplesToExcel(GetAllRiskTypeExamplesForExcelInput input);

        Task<List<RiskTypeExampleRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown();

    }
}