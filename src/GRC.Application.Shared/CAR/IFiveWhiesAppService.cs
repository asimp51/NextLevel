using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.CAR.Dtos;
using GRC.Dto;


namespace GRC.CAR
{
    public interface IFiveWhiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetFiveWhyForViewDto>> GetAll(GetAllFiveWhiesInput input);

        Task<GetFiveWhyForViewDto> GetFiveWhyForView(int id);

		Task<GetFiveWhyForEditOutput> GetFiveWhyForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditFiveWhyDto input);
        Task UpdateData(CreateOrEditFiveWhyDto input);

        Task Delete(EntityDto input);

		Task<FileDto> GetFiveWhiesToExcel(GetAllFiveWhiesForExcelInput input);

		
    }
}