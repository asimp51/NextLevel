using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inpection.Dtos;
using GRC.Inspection.Dtos;
using GRC.MRM.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.Inpection
{
    public interface IInspectionsAppService : IApplicationService
    {
        Task<PagedResultDto<GetInspectionForViewDto>> GetAll(GetAllInspectionsInput input);

        Task<GetInspectionForEditOutput> GetInspectionForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditInspectionDto input);

        Task Delete(EntityDto input);

        Task<List<InspectionOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

        Task<List<InspectionTypeLookupTableDto>> GetAllInspectionTypeForTableDropdown();

        Task<List<InspectionLocationLookupTableDto>> GetAllInspectionLocationForTableDropdown();

        Task<IEnumerable<Employee>> UserListWithDepartment();

        Task<List<IncidentUserLookupTableDto1>> GetAllUserForTableDropdown();

    }
}