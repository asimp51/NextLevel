using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditActivitiesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditActivityForViewDto>> GetAll(GetAllInternalAuditActivitiesInput input);

        Task<GetInternalAuditActivityForViewDto> GetInternalAuditActivityForView(int id);

		Task<GetInternalAuditActivityForEditOutput> GetInternalAuditActivityForEdit(EntityDto input);

		Task<object> CreateOrEdit(CreateOrEditInternalAuditActivityDto input);

		Task Delete(EntityDto input);
        Task DeleteActivities(EntityDto input);


    }
}