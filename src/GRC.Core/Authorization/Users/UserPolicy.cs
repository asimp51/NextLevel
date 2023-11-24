using System.Threading.Tasks;
using Abp.Application.Features;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.UI;
using GRC.Features;

namespace GRC.Authorization.Users
{
    public class UserPolicy : GRCServiceBase, IUserPolicy
    {
        private readonly IFeatureChecker _featureChecker;
        private readonly IRepository<User, long> _userRepository;

        public UserPolicy(IFeatureChecker featureChecker,IRepository<User, long> userRepository)
        {
            _featureChecker = featureChecker;
            _userRepository = userRepository;
        }

        public async Task CheckMaxUserCountAsync(int tenantId)
        {
            var maxUserCount = (await _featureChecker.GetValueAsync(tenantId, AppFeatures.MaxUserCount)).To<int>();
            if (maxUserCount <= 0)
            {
                return;
            }

            var currentUserCount = await _userRepository.CountAsync();
            if (currentUserCount >= maxUserCount)
            {
                throw new UserFriendlyException(L("MaximumUserCount_Error_Message"), L("MaximumUserCount_Error_Detail", maxUserCount));
            }
        }

        public async Task CheckMaxNonUserCountAsync(int tenantId)
        {
            var maxNonUserCount = (await _featureChecker.GetValueAsync(tenantId, AppFeatures.MaxNonUserCount)).To<int>();
            if (maxNonUserCount <= 0)
            {
                return;
            }

            var currentUserCount = await _userRepository.CountAsync(c=>c.ActivateLogin==false);
            if (currentUserCount >= maxNonUserCount)
            {
                throw new UserFriendlyException(L("MaximumNonUserCount_Error_Message"), L("MaximumNonUserCount_Error_Detail", maxNonUserCount));
            }
        }

    }
}