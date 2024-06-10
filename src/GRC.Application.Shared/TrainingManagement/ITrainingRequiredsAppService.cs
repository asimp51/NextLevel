using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace GRC.TrainingManagement
{
    public interface ITrainingRequiredsAppService : IApplicationService
    {
        Task<PagedResultDto<GetTrainingRequiredForViewDto>> GetAll(GetAllTrainingRequiredsInput input);

        Task<GetTrainingRequiredForViewDto> GetTrainingRequiredForView(int id);
        Task<GetTrainingRequiredForViewDto> GetTrainingRequired(int? id);


		Task<GetTrainingRequiredForEditOutput> GetTrainingRequiredForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditTrainingRequiredDto input);

        Task Delete(EntityDto input);

        Task<FileDto> GetTrainingRequiredsToExcel(GetAllTrainingRequiredsForExcelInput input);

        Task<List<TrainingRequiredUserLookupTableDto>> GetAllUserForTableDropdown();

    }
}