using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;


namespace GRC.LookUps
{
    public interface ILTDesignationsAppService : IApplicationService 
    {
        Task<PagedResultDto<GetLTDesignationForViewDto>> GetAll(GetAllLTDesignationsInput input);

        Task<GetLTDesignationForViewDto> GetLTDesignationForView(int id);

		Task<GetLTDesignationForEditOutput> GetLTDesignationForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditLTDesignationDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetLTDesignationsToExcel(GetAllLTDesignationsForExcelInput input);

		
    }
}