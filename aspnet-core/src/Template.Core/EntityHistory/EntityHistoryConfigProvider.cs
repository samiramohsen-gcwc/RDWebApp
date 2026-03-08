using System.Collections.Generic;
using System.Linq;
using App.Configuration;
using App.Configuration.Startup;

namespace Template.EntityHistory
{
    public class EntityHistoryConfigProvider : ICustomConfigProvider
    {
        private readonly IAppStartupConfiguration _appStartupConfiguration;

        public EntityHistoryConfigProvider(IAppStartupConfiguration appStartupConfiguration)
        {
            _appStartupConfiguration = appStartupConfiguration;
        }

        public Dictionary<string, object> GetConfig(CustomConfigProviderContext customConfigProviderContext)
        {
            if (!_appStartupConfiguration.EntityHistory.IsEnabled)
            {
                return new Dictionary<string, object>
                {
                    {
                        EntityHistoryHelper.EntityHistoryConfigurationName,
                        new EntityHistoryUiSetting{
                            IsEnabled = false
                        }
                    }
                };
            }

            var entityHistoryEnabledEntities = new List<string>();

            foreach (var type in EntityHistoryHelper.TrackedTypes)
            {
                if (_appStartupConfiguration.EntityHistory.Selectors.Any(s => s.Predicate(type)))
                {
                    entityHistoryEnabledEntities.Add(type.FullName);
                }
            }

            return new Dictionary<string, object>
            {
                {
                    EntityHistoryHelper.EntityHistoryConfigurationName,
                    new EntityHistoryUiSetting {
                        IsEnabled = true,
                        EnabledEntities = entityHistoryEnabledEntities
                    }
                }
            };
        }
    }
}
