using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.DocumentControl
{
    public interface IMediaTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetMediaTypeForViewDto>> GetAll(GetAllMediaTypesInput input);

        Task<GetMediaTypeForViewDto> GetMediaTypeForView(int id);

		Task<GetMediaTypeForEditOutput> GetMediaTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditMediaTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetMediaTypesToExcel(GetAllMediaTypesForExcelInput input);

		
    }
}