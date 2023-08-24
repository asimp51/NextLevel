using System.Threading.Tasks;
using Abp.Domain.Policies;

namespace GRC.Authorization.Users
{
    public interface IUserPolicy : IPolicy
    {
        Task CheckMaxUserCountAsync(int tenantId);
        Task CheckMaxNonUserCountAsync(int tenantId);

    }
}
