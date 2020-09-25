using System.Threading.Tasks;
using GRC.Sessions.Dto;

namespace GRC.Web.Session
{
    public interface IPerRequestSessionCache
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformationsAsync();
    }
}
