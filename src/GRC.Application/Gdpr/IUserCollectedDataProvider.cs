using System.Collections.Generic;
using System.Threading.Tasks;
using Abp;
using GRC.Dto;

namespace GRC.Gdpr
{
    public interface IUserCollectedDataProvider
    {
        Task<List<FileDto>> GetFiles(UserIdentifier user);
    }
}
