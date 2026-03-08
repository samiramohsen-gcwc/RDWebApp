using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using App.Configuration;
using App.Extensions;
using App.Localization;
using App.Runtime.Session;
using Castle.Core.Logging;
using JetBrains.Annotations;
using App.AspNetCore.Localization;
using Microsoft.Extensions.Primitives;

namespace Template.Web.Host
{
	public class CustomRequestCultureProvider : RequestCultureProvider
	{
		public CookieRequestCultureProvider CookieProvider { get; set; }
		public AppLocalizationHeaderRequestCultureProvider HeaderProvider { get; set; }
		public ILogger Logger { get; set; }

		public CustomRequestCultureProvider()
		{
			Logger = NullLogger.Instance;
		}
		public override async Task<ProviderCultureResult> DetermineProviderCultureResult(HttpContext httpContext)
		{
			var appSession = httpContext.RequestServices.GetRequiredService<IAppSession>();
			if (appSession.UserId == null)
			{
				return null;
			}
			var settingManager = httpContext.RequestServices.GetRequiredService<ISettingManager>();

			var userCulture = await settingManager.GetSettingValueForUserAsync(
				LocalizationSettingNames.DefaultLanguage,
				appSession.TenantId,
				appSession.UserId.Value,
				fallbackToDefault: false
			);

			if (!userCulture.IsNullOrEmpty())
			{
				Logger.DebugFormat("{0} - Read from user settings", nameof(CustomRequestCultureProvider));
				Logger.DebugFormat("Using Culture:{0} , UICulture:{1}", userCulture, userCulture);
				if (userCulture == "ar")
					return new ProviderCultureResult(culture: (StringSegment)"en-US", uiCulture: (StringSegment)"ar");

				return new ProviderCultureResult(userCulture, userCulture);
			}

			ProviderCultureResult result = null;
			string cultureName = null;
			var cookieResult = await GetResultOrNull(httpContext, CookieProvider);
			if (cookieResult != null && cookieResult.Cultures.Any())
			{
				var cookieCulture = cookieResult.Cultures.First().Value;
				var cookieUICulture = cookieResult.UICultures.First().Value;

				Logger.DebugFormat("{0} - Read from cookie", nameof(CustomRequestCultureProvider));
				Logger.DebugFormat("Using Culture:{0} , UICulture:{1}", cookieCulture, cookieUICulture);

				result = cookieResult;
				cultureName = cookieCulture ?? cookieUICulture;
			}

			if (result == null || !result.Cultures.Any())
			{
				var headerResult = await GetResultOrNull(httpContext, HeaderProvider);
				if (headerResult != null && headerResult.Cultures.Any())
				{
					var headerCulture = headerResult.Cultures.First().Value;
					var headerUICulture = headerResult.UICultures.First().Value;

					Logger.DebugFormat("{0} - Read from header", nameof(CustomRequestCultureProvider));
					Logger.DebugFormat("Using Culture:{0} , UICulture:{1}", headerCulture, headerUICulture);

					result = headerResult;
					cultureName = headerCulture ?? headerUICulture;
				}
			}

			if (!cultureName.IsNullOrEmpty() && cultureName != await GetDefaultCulture(appSession, settingManager))
			{
				// Try to set user's language setting from cookie/header if available and not default.
				await settingManager.ChangeSettingForUserAsync(
					appSession.ToUserIdentifier(),
					LocalizationSettingNames.DefaultLanguage,
					cultureName
				);
			}

			return result;
		}
		protected virtual async Task<ProviderCultureResult> GetResultOrNull([NotNull] HttpContext httpContext, [CanBeNull] IRequestCultureProvider provider)
		{
			if (provider == null)
			{
				return null;
			}

			return await provider.DetermineProviderCultureResult(httpContext);
		}

		private Task<string> GetDefaultCulture(IAppSession abpSession, ISettingManager settingManager)
		{
			return abpSession.TenantId.HasValue
				? settingManager.GetSettingValueForTenantAsync(LocalizationSettingNames.DefaultLanguage, abpSession.TenantId.Value)
				: settingManager.GetSettingValueForApplicationAsync(LocalizationSettingNames.DefaultLanguage);
		}
	}
}
