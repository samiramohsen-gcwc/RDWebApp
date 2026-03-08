using App.Domain.Services;

namespace Template
{
    public abstract class TemplateDomainServiceBase : DomainService
    {
        /* Add your common members for all your domain services. */

        protected TemplateDomainServiceBase()
        {
            LocalizationSourceName = TemplateConsts.LocalizationSourceName;
        }
    }
}
