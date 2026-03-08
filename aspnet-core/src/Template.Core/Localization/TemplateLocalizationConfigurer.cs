using App.Configuration.Startup;
using App.Localization.Dictionaries;
using App.Localization.Dictionaries.Xml;
using App.Reflection.Extensions;

namespace Template.Localization
{
    public static class TemplateLocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(TemplateConsts.LocalizationSourceName,
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(TemplateLocalizationConfigurer).GetAssembly(),
                        "Template.Localization.SourceFiles"
                    )
                )
            );
        }
    }
}
