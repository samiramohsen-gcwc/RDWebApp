using System.Threading.Tasks;
using App.Web.Security.AntiForgery;
using Microsoft.AspNetCore.Antiforgery;
using Template.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Template.Web.Host.Controllers
{
    public class AntiForgeryController : TemplateControllerBase
    {
        private readonly IAntiforgery _antiforgery;

        public AntiForgeryController(IAntiforgery antiforgery)
        {
            _antiforgery = antiforgery;
        }

        public void GetToken()
        {
            _antiforgery.SetCookieTokenAndHeader(HttpContext);
        }
    }
}
