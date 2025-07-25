using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IERMAssessmentsAppService : IApplicationService
    {
        Task<PagedResultDto<GetERMAssessmentForViewDto>> GetAll(GetAllERMAssessmentsInput input);

        Task<GetERMAssessmentForEditOutput> GetERMAssessmentForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditERMAssessmentDto input);

        Task Delete(EntityDto input);

        Task<List<ERMAssessmentOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

    }
}