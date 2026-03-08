using System;
using System.Linq;
using System.Threading.Tasks;
using App.Dependency;

namespace Template.Authentication.External
{
	public class ExternalAuthManager : IExternalAuthManager, ITransientDependency
	{
		private readonly IIocResolver _iocResolver;
		private readonly IExternalAuthConfiguration _externalAuthConfiguration;
		public ExternalAuthManager(IIocResolver iocResolver, IExternalAuthConfiguration externalAuthConfiguration)
		{
			_iocResolver = iocResolver;
			_externalAuthConfiguration = externalAuthConfiguration;
		}

		public Task<bool> IsValidUser(string provider, string providerKey, string providerAccessCode)
		{
			Task<bool> result;
			using (IDisposableDependencyObjectWrapper<IExternalAuthProviderApi> disposableDependencyObjectWrapper = CreateProviderApi(provider))
			{
				result = disposableDependencyObjectWrapper.Object.IsValidUser(providerKey, providerAccessCode);
			}
			return result;
		}

		public Task<ExternalAuthUserInfo> GetUserInfo(string provider, string accessCode)
		{
			Task<ExternalAuthUserInfo> userInfo;
			using (IDisposableDependencyObjectWrapper<IExternalAuthProviderApi> disposableDependencyObjectWrapper = CreateProviderApi(provider))
			{
				userInfo = disposableDependencyObjectWrapper.Object.GetUserInfo(accessCode);
			}
			return userInfo;
		}

		public IDisposableDependencyObjectWrapper<IExternalAuthProviderApi> CreateProviderApi(string provider)
		{
			ExternalLoginProviderInfo externalLoginProviderInfo;
			if (_externalAuthConfiguration.ExternalLoginInfoProviders.Any((IExternalLoginInfoProvider infoProvider) => infoProvider.Name == provider))
			{
				externalLoginProviderInfo = _externalAuthConfiguration.ExternalLoginInfoProviders.Single((IExternalLoginInfoProvider infoProvider) => infoProvider.Name == provider).GetExternalLoginInfo();
			}
			else
			{
				externalLoginProviderInfo = _externalAuthConfiguration.Providers.FirstOrDefault((ExternalLoginProviderInfo p) => p.Name == provider);
			}
			if (externalLoginProviderInfo == null)
			{
				throw new Exception("Unknown external auth provider: " + provider);
			}
			IDisposableDependencyObjectWrapper<IExternalAuthProviderApi> disposableDependencyObjectWrapper = IocResolverExtensions.ResolveAsDisposable<IExternalAuthProviderApi>(_iocResolver, externalLoginProviderInfo.ProviderApiType);
			disposableDependencyObjectWrapper.Object.Initialize(externalLoginProviderInfo);
			return disposableDependencyObjectWrapper;
		}
	}
}
