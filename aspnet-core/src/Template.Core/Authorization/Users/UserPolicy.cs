using System.Threading.Tasks;
using App.Application.Features;
using App.Domain.Repositories;
using App.Extensions;
using App.UI;
using Template.Features;

namespace Template.Authorization.Users
{
    public class UserPolicy : TemplateServiceBase, IUserPolicy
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
            //var maxUserCount = (await _featureChecker.GetValueAsync(tenantId, AppFeatures.MaxUserCount)).To<int>();
            var maxUserCount = 0;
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
    }
}