using App.AspNetCore.Mvc.Authorization;
using App.BackgroundJobs;
using Template.Authorization;
using Template.Controllers;
using Template.Storage;

namespace Template.Web.Host.Controllers
{
    [AppMvcAuthorize(AppPermissions.Pages_Administration_Users)]
    public class UsersController : UsersControllerBase
    {
        public UsersController(IBinaryObjectManager binaryObjectManager, IBackgroundJobManager backgroundJobManager)
            : base(binaryObjectManager, backgroundJobManager)
        {
        }
    }
}
