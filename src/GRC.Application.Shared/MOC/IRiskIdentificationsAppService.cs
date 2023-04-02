using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.MOC.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.MOC
{
    public interface IRiskIdentificationsAppService : IApplicationService
    {
        Task<PagedResultDto<GetRiskIdentificationForViewDto>> GetAll(GetAllRiskIdentificationsInput input);

        Task<GetRiskIdentificationForViewDto> GetRiskIdentificationForView(int id);

        Task<GetRiskIdentificationForEditOutput> GetRiskIdentificationForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRiskIdentificationDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRiskIdentificationsToExcel(GetAllRiskIdentificationsForExcelInput input);

        Task<List<RiskIdentificationRiskCategoryLookupTableDto>> GetAllRiskCategoryForTableDropdown();

        Task<List<RiskIdentificationManagementOfChangeLookupTableDto>> GetAllManagementOfChangeForTableDropdown();

    }
}