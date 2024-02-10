using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.TrainingManagement
{
    public interface ITrainingRegistersAppService : IApplicationService
    {
        Task<PagedResultDto<GetTrainingRegisterForViewDto>> GetAll(GetAllTrainingRegistersInput input);
		Task<IEnumerable<SelectListItem>> UserListWithDepartment();

		Task<GetTrainingRegisterForViewDto> GetTrainingRegisterForView(int id);

        Task<GetTrainingRegisterForEditOutput> GetTrainingRegisterForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditTrainingRegisterDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetTrainingRegistersToExcel(GetAllTrainingRegistersForExcelInput input);

        Task<List<TrainingRegisterTrainingLookupTableDto>> GetAllTrainingForTableDropdown();

    }
}