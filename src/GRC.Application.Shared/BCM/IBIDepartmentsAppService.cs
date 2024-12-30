using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.BCM.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using GRC.RiskManagement.Dtos;

namespace GRC.BCM
{
    public interface IBIDepartmentsAppService : IApplicationService
    {
        Task<PagedResultDto<GetBIDepartmentForViewDto>> GetAll(GetAllBIDepartmentsInput input);

        Task<GetBIDepartmentForEditOutput> GetBIDepartmentForEdit(int? Id);

        Task<GetBIDepartmentForEditOutput> GetAllBIDepartment(EntityDto input);

        Task CreateOrEdit(CreateOrEditBIDepartmentDto input);

        Task Delete(EntityDto input);

        Task<List<BIDepartmentBusinessImpactLookupTableDto>> GetAllBusinessImpactForTableDropdown();

    }
}