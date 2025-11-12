using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.LookUps
{
    public interface IAutidTypeTranslatesAppService : IApplicationService
    {
        Task<PagedResultDto<GetAutidTypeTranslateForViewDto>> GetAll(GetAllAutidTypeTranslatesInput input);

        Task<GetAutidTypeTranslateForViewDto> GetAutidTypeTranslateForView(int id);

        Task<GetAutidTypeTranslateForEditOutput> GetAutidTypeTranslateForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditAutidTypeTranslateDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetAutidTypeTranslatesToExcel(GetAllAutidTypeTranslatesForExcelInput input);

        Task<List<AutidTypeTranslateLTAuditTypeLookupTableDto>> GetAllLTAuditTypeForTableDropdown();

    }
}