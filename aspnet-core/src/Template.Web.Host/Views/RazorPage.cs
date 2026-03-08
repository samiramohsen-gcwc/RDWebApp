using App.AspNetCore.Mvc.Views;

namespace Template.Web.Views
{
    public abstract class RazorPage<TModel> : AppRazorPage<TModel>
    {
        protected RazorPage()
        {
            LocalizationSourceName = TemplateConsts.LocalizationSourceName;
        }
    }
}
