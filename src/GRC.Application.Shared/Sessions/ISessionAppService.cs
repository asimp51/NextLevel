using System.Threading.Tasks;
using Abp.Application.Services;
using GRC.Sessions.Dto;

namespace GRC.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();

        Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken();
    }
}
