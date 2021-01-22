using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.DocumentControl.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.DocumentControl
{
    public interface ITblQMSMediaTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSMediaTypeForViewDto>> GetAll(GetAllTblQMSMediaTypesInput input);

        Task<GetTblQMSMediaTypeForViewDto> GetTblQMSMediaTypeForView(int id);

		Task<GetTblQMSMediaTypeForEditOutput> GetTblQMSMediaTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSMediaTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSMediaTypesToExcel(GetAllTblQMSMediaTypesForExcelInput input);

		
    }
}