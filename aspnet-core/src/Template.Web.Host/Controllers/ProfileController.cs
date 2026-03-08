using App.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Authorization;
using Template.Authorization.Users.Profile;
using Template.Storage;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Template.Graphics;

namespace Template.Controllers
{
    [AppMvcAuthorize]
    public class ProfileController : ProfileControllerBase
    {
        public ProfileController(
            ITempFileCacheManager tempFileCacheManager,
            IProfileAppService profileAppService,
            IImageValidator imageValidator) :
            base(tempFileCacheManager, profileAppService, imageValidator)
        {
        }

        public async Task<ActionResult> TestNotification(string message = "")
        {
            return Content("Sent Current User Name: " + HttpContext.User.Identity.Name);
        }
    }
}