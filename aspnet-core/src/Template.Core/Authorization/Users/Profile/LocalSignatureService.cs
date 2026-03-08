using System;
using System.Threading.Tasks;
using App;
using App.Dependency;
using Template.Storage;

namespace Template.Authorization.Users.Profile
{
    public class LocalSignatureService : ISignatureService, ITransientDependency
    {
        private readonly IBinaryObjectManager _binaryObjectManager;
        private readonly UserManager _userManager;

        public LocalSignatureService(
            IBinaryObjectManager binaryObjectManager,
            UserManager userManager)
        {
            _binaryObjectManager = binaryObjectManager;
            _userManager = userManager;
        }

        public async Task<string> GetSignatureContentForUser(UserIdentifier userIdentifier)
        {
            var user = await _userManager.GetUserOrNullAsync(userIdentifier);
            if (user?.SignatureId == null)
            {
                return "";
            }

            var file = await _binaryObjectManager.GetOrNullAsync(user.SignatureId.Value);
            return file == null ? "" : Convert.ToBase64String(file.Bytes);
        }
    }
}