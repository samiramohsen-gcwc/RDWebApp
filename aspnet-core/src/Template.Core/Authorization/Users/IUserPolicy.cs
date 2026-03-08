using System.Threading.Tasks;
using App.Domain.Policies;

namespace Template.Authorization.Users
{
    public interface IUserPolicy : IPolicy
    {
        Task CheckMaxUserCountAsync(int tenantId);
    }
}
