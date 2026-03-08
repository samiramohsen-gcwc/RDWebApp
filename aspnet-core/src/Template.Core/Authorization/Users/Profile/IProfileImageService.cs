using App;
using App.Domain.Services;
using System.Threading.Tasks;

namespace Template.Authorization.Users.Profile
{
    public interface IProfileImageService : IDomainService
    {
        Task<string> GetProfilePictureContentForUser(UserIdentifier userIdentifier);
    }
}