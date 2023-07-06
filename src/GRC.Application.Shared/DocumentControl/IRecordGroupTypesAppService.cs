using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;

namespace GRC.DocumentControl
{
    public interface IRecordGroupTypesAppService : IApplicationService
    {
        Task<PagedResultDto<GetRecordGroupTypeForViewDto>> GetAll(GetAllRecordGroupTypesInput input);

        Task<GetRecordGroupTypeForViewDto> GetRecordGroupTypeForView(int id);

        Task<GetRecordGroupTypeForEditOutput> GetRecordGroupTypeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditRecordGroupTypeDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetRecordGroupTypesToExcel(GetAllRecordGroupTypesForExcelInput input);

    }
}