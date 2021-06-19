using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.LookUps.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.LookUps
{
    public interface IRequiredResousesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRequiredResouseForViewDto>> GetAll(GetAllRequiredResousesInput input);

        Task<GetRequiredResouseForViewDto> GetRequiredResouseForView(int id);



        Task<GetRequiredResouseForEditOutput> GetRequiredResouseForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRequiredResouseDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRequiredResousesToExcel(GetAllRequiredResousesForExcelInput input);

		
    }
}