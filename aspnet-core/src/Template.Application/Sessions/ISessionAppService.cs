using System.Threading.Tasks;
using App.Application.Services;
using Template.Sessions.Dto;

namespace Template.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
        Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken();
    }
}
