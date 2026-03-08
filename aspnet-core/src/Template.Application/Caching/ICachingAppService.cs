using System.Threading.Tasks;
using App.Application.Services;
using App.Application.Services.Dto;
using Template.Caching.Dto;

namespace Template.Caching
{
    public interface ICachingAppService : IApplicationService
    {
        ListResultDto<CacheDto> GetAllCaches();

        Task ClearCache(EntityDto<string> input);

        Task ClearAllCaches();
    }
}
