using App;
using App.Domain.Services;
using System.Threading.Tasks;

namespace Template.Authorization.Users.Profile
{
    public interface ISignatureService : IDomainService
    {
        Task<string> GetSignatureContentForUser(UserIdentifier userIdentifier);
    }
}