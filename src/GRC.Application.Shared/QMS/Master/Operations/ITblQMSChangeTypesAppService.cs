using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;


namespace GRC.QMS.Master.Operations
{
    public interface ITblQMSChangeTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetTblQMSChangeTypeForViewDto>> GetAll(GetAllTblQMSChangeTypesInput input);

        Task<GetTblQMSChangeTypeForViewDto> GetTblQMSChangeTypeForView(int id);

		Task<GetTblQMSChangeTypeForEditOutput> GetTblQMSChangeTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTblQMSChangeTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetTblQMSChangeTypesToExcel(GetAllTblQMSChangeTypesForExcelInput input);

		
    }
}