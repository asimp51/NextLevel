using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.MOC
{
    public interface IManagementOfChangesAppService : IApplicationService
    {
        Task<PagedResultDto<GetManagementOfChangeForViewDto>> GetAll(GetAllManagementOfChangesInput input);

        Task<GetManagementOfChangeForViewDto> GetManagementOfChangeForView(int id);

        Task<GetManagementOfChangeForEditOutput> GetManagementOfChangeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditManagementOfChangeDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetManagementOfChangesToExcel(GetAllManagementOfChangesForExcelInput input);

        Task<List<ManagementOfChangeUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<ManagementOfChangeTypeOfChangeLookupTableDto>> GetAllTypeOfChangeForTableDropdown();

        Task<List<ManagementOfChangeOrganizationUnitLookupTableDto>> GetAllOrganizationUnitForTableDropdown();

    }
}