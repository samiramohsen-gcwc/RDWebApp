using System;
using App.AutoMapper;
using App.Dependency;
using App.Modules;
using App.Net.Mail;
using App.Reflection.Extensions;
using App.Timing;
using App.Configuration.Startup;
using App.MailKit;
using App.Net.Mail.Smtp;
using App.Zero;
using App.Zero.Configuration;
using App.Zero.Ldap;
using App.Zero.Ldap.Configuration;
using Castle.MicroKernel.Registration;
using MailKit.Security;
using Template.Authorization.Roles;
using Template.Authorization.Users;
using Template.Configuration;
using Template.Debugging;
using Template.Localization;
using Template.MultiTenancy;
using Template.Net.Emailing;
using Template.Authorization.Ldap;
using Template.Reporting;
using Template.Notifications;
using Template.Timing;
using Telerik.Reporting.Services;
using Template.ExternalServices.HRServices;
using Castle.Windsor.MsDependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Text;
using System.Net.Http;
using Template.ExternalServices.TaskServices;
using Template.ExternalServices.TaskServices.Handlers;

namespace Template
{
    [DependsOn(
        typeof(AppZeroCoreModule),
        typeof(AppZeroLdapModule),
        typeof(AppAutoMapperModule),
        typeof(AppMailKitModule))]
    public class TemplateCoreModule : AppModule
    {
        public override void PreInitialize()
        {
            //workaround for issue: https://github.com/aspnet/EntityFrameworkCore/issues/9825
            //related github issue: https://github.com/aspnet/EntityFrameworkCore/issues/10407
            AppContext.SetSwitch("Microsoft.EntityFrameworkCore.Issue9825", true);

            Configuration.Auditing.IsEnabledForAnonymousUsers = true;

            //Declare entity types
            Configuration.Modules.Zero().EntityTypes.Tenant = typeof(Tenant);
            Configuration.Modules.Zero().EntityTypes.Role = typeof(Role);
            Configuration.Modules.Zero().EntityTypes.User = typeof(User);

            TemplateLocalizationConfigurer.Configure(Configuration.Localization);

            //Adding feature providers
            //Configuration.Features.Providers.Add<AppFeatureProvider>();

            //Adding setting providers
            Configuration.Settings.Providers.Add<AppSettingProvider>();

            //Adding notification providers
            Configuration.Notifications.Providers.Add<AppNotificationProvider>();
            Configuration.Notifications.Notifiers.Add<EmailRealTimeNotifier>();

            //Adding webhook definition providers
            //Configuration.Webhooks.Providers.Add<AppWebhookDefinitionProvider>();
            Configuration.Webhooks.TimeoutDuration = TimeSpan.FromMinutes(1);
            Configuration.Webhooks.IsAutomaticSubscriptionDeactivationEnabled = false;

            //Enable this line to create a multi-tenant application.
            Configuration.MultiTenancy.IsEnabled = TemplateConsts.MultiTenancyEnabled;

            //Enable LDAP authentication 
            Configuration.Modules.ZeroLdap().Enable(typeof(AppLdapAuthenticationSource));

            //Twilio - Enable this line to activate Twilio SMS integration
            //Configuration.ReplaceService<ISmsSender,TwilioSmsSender>();

            //Adding DynamicEntityParameters definition providers
            //Configuration.DynamicEntityProperties.Providers.Add<AppDynamicEntityPropertyDefinitionProvider>();

            // MailKit configuration
            Configuration.Modules.AppMailKit().SecureSocketOption = SecureSocketOptions.Auto;
            Configuration.ReplaceService<IMailKitSmtpBuilder, TemplateMailKitSmtpBuilder>(DependencyLifeStyle.Transient);

            //Configure roles
            AppRoleConfig.Configure(Configuration.Modules.Zero().RoleManagement);

            if (DebugHelper.IsDebug)
            {
                //Disabling email sending in debug mode
                //Configuration.ReplaceService<IEmailSender, NullEmailSender>(DependencyLifeStyle.Transient);
            }

            Configuration.ReplaceService(typeof(IEmailSenderConfiguration), () =>
            {
                Configuration.IocManager.IocContainer.Register(
                    Component.For<IEmailSenderConfiguration, ISmtpEmailSenderConfiguration>()
                             .ImplementedBy<TemplateSmtpEmailSenderConfiguration>()
                             .LifestyleTransient()
                );
            });

            IocManager.IocContainer.Register(
                Component.For<IReportServiceConfiguration>()
                .ImplementedBy<AppReportServiceConfiguration>()
                .LifestyleTransient());
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TemplateCoreModule).GetAssembly());
        }

        public override void PostInitialize()
        {
            ConfigurExternalServices();
            IocManager.Resolve<AppTimes>().StartupTime = Clock.Now;
        }

        private void ConfigurExternalServices()
        {
            var services = new ServiceCollection();
            var _hrServicesConfiguration = IocManager.Resolve<IHRServicesConfiguration>();
            var _taskServicesConfiguration = IocManager.Resolve<ITaskServicesConfiguration>();

            services.AddHttpClient<IHRServicesClient, HRServicesClient>(c =>
            {
                c.BaseAddress = new Uri(_hrServicesConfiguration.BaseUrl);
                c.DefaultRequestHeaders.Add("Accept", "application/json");
                c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
                 Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_hrServicesConfiguration.UserName}:{_hrServicesConfiguration.Password}")));
            }).ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler();
            });

            services.AddScoped<AuthTaskDelegatingHandler>();
            services.AddHttpClient<ITaskServicesClient, TaskServicesClient>(c =>
            {
                c.BaseAddress = new Uri(_taskServicesConfiguration.ServerRootAddress);
                c.DefaultRequestHeaders.Add("Accept", "application/json");
            }).AddHttpMessageHandler<AuthTaskDelegatingHandler>()
            .ConfigurePrimaryHttpMessageHandler(() =>
            {
                return new HttpClientHandler();
            });

            IocManager.IocContainer.AddServices(services);
        }
    }
}
