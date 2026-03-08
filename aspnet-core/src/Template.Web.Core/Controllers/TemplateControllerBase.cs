using App.AspNetCore.Mvc.Controllers;
using App.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace Template.Controllers
{
    public abstract class TemplateControllerBase: AppController
    {
        protected TemplateControllerBase()
        {
            LocalizationSourceName = TemplateConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
