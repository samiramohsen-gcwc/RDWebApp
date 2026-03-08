using System.Threading.Tasks;
using Template.Sessions.Dto;

namespace Template.Web.Session
{
    public interface IPerRequestSessionCache
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformationsAsync();
    }
}
