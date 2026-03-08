using System;
using System.Linq;
using System.Threading.Tasks;
using App;
using App.Authorization.Users;
using App.Events.Bus;
using App.Events.Bus.Entities;
using App.MultiTenancy;
using App.Runtime.Session;
using App.TestBase;
using Microsoft.EntityFrameworkCore;
using Template.Authorization.Users;
using Template.EntityFrameworkCore;
using Template.EntityFrameworkCore.Seed.Host;
using Template.EntityFrameworkCore.Seed.Tenants;
using Template.MultiTenancy;

namespace Template.Tests
{
    public abstract class TemplateTestBase : AppIntegratedTestBase<TemplateTestModule>
    {
        protected TemplateTestBase()
        {
            void NormalizeDbContext(TemplateDbContext context)
            {
                context.EntityChangeEventHelper = NullEntityChangeEventHelper.Instance;
                context.EventBus = NullEventBus.Instance;
                context.SuppressAutoSetTenantId = true;
            }

            // Seed initial data for host
            AppSession.TenantId = null;
            UsingDbContext(context =>
            {
                NormalizeDbContext(context);
                new InitialHostDbBuilder(context).Create();
                new DefaultTenantBuilder(context).Create();
            });

            // Seed initial data for default tenant
            AppSession.TenantId = 1;
            UsingDbContext(context =>
            {
                NormalizeDbContext(context);
                new TenantRoleAndUserBuilder(context, 1).Create();
            });

            LoginAsDefaultTenantAdmin();
        }

        #region UsingDbContext

        protected IDisposable UsingTenantId(int? tenantId)
        {
            var previousTenantId = AppSession.TenantId;
            AppSession.TenantId = tenantId;
            return new DisposeAction(() => AppSession.TenantId = previousTenantId);
        }

        protected void UsingDbContext(Action<TemplateDbContext> action)
        {
            UsingDbContext(AppSession.TenantId, action);
        }

        protected Task UsingDbContextAsync(Func<TemplateDbContext, Task> action)
        {
            return UsingDbContextAsync(AppSession.TenantId, action);
        }

        protected T UsingDbContext<T>(Func<TemplateDbContext, T> func)
        {
            return UsingDbContext(AppSession.TenantId, func);
        }

        protected Task<T> UsingDbContextAsync<T>(Func<TemplateDbContext, Task<T>> func)
        {
            return UsingDbContextAsync(AppSession.TenantId, func);
        }

        protected void UsingDbContext(int? tenantId, Action<TemplateDbContext> action)
        {
            using (UsingTenantId(tenantId))
            {
                using (var context = LocalIocManager.Resolve<TemplateDbContext>())
                {
                    action(context);
                    context.SaveChanges();
                }
            }
        }

        protected async Task UsingDbContextAsync(int? tenantId, Func<TemplateDbContext, Task> action)
        {
            using (UsingTenantId(tenantId))
            {
                using (var context = LocalIocManager.Resolve<TemplateDbContext>())
                {
                    await action(context);
                    await context.SaveChangesAsync();
                }
            }
        }

        protected T UsingDbContext<T>(int? tenantId, Func<TemplateDbContext, T> func)
        {
            T result;

            using (UsingTenantId(tenantId))
            {
                using (var context = LocalIocManager.Resolve<TemplateDbContext>())
                {
                    result = func(context);
                    context.SaveChanges();
                }
            }

            return result;
        }

        protected async Task<T> UsingDbContextAsync<T>(int? tenantId, Func<TemplateDbContext, Task<T>> func)
        {
            T result;

            using (UsingTenantId(tenantId))
            {
                using (var context = LocalIocManager.Resolve<TemplateDbContext>())
                {
                    result = await func(context);
                    await context.SaveChangesAsync();
                }
            }

            return result;
        }

        #endregion

        #region Login

        protected void LoginAsHostAdmin()
        {
            LoginAsHost(AppUserBase.AdminUserName);
        }

        protected void LoginAsDefaultTenantAdmin()
        {
            LoginAsTenant(AppTenantBase.DefaultTenantName, AppUserBase.AdminUserName);
        }

        protected void LoginAsHost(string userName)
        {
            AppSession.TenantId = null;

            var user =
                UsingDbContext(
                    context =>
                        context.Users.FirstOrDefault(u => u.TenantId == AppSession.TenantId && u.UserName == userName));
            if (user == null)
            {
                throw new Exception("There is no user: " + userName + " for host.");
            }

            AppSession.UserId = user.Id;
        }

        protected void LoginAsTenant(string tenancyName, string userName)
        {
            var tenant = UsingDbContext(context => context.Tenants.FirstOrDefault(t => t.TenancyName == tenancyName));
            if (tenant == null)
            {
                throw new Exception("There is no tenant: " + tenancyName);
            }

            AppSession.TenantId = tenant.Id;

            var user =
                UsingDbContext(
                    context =>
                        context.Users.FirstOrDefault(u => u.TenantId == AppSession.TenantId && u.UserName == userName));
            if (user == null)
            {
                throw new Exception("There is no user: " + userName + " for tenant: " + tenancyName);
            }

            AppSession.UserId = user.Id;
        }

        #endregion

        /// <summary>
        /// Gets current user if <see cref="IAppSession.UserId"/> is not null.
        /// Throws exception if it's null.
        /// </summary>
        protected async Task<User> GetCurrentUserAsync()
        {
            var userId = AppSession.GetUserId();
            return await UsingDbContext(context => context.Users.SingleAsync(u => u.Id == userId));
        }

        /// <summary>
        /// Gets current tenant if <see cref="IAppSession.TenantId"/> is not null.
        /// Throws exception if there is no current tenant.
        /// </summary>
        protected async Task<Tenant> GetCurrentTenantAsync()
        {
            var tenantId = AppSession.GetTenantId();
            return await UsingDbContext(context => context.Tenants.SingleAsync(t => t.Id == tenantId));
        }
    }
}
