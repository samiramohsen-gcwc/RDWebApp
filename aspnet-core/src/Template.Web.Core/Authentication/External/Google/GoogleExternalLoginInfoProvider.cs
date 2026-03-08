using Template.Authentication.External;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.Web.Authentication.External.Google
{
	public class GoogleExternalLoginInfoProvider : IExternalLoginInfoProvider
	{
		public string Name { get; } = "Google";

		protected string ClientId { get; set; }

		protected string ClientSecret { get; set; }

		protected string UserInfoEndpoint { get; set; }

		protected ExternalLoginProviderInfo ExternalLoginProviderInfo { get; set; }
		public GoogleExternalLoginInfoProvider(string clientId, string clientSecret, string userInfoEndpoint)
		{
			this.ClientId = clientId;
			this.ClientSecret = clientSecret;
			this.UserInfoEndpoint = userInfoEndpoint;
			this.CreateExternalLoginInfo();
		}
		private void CreateExternalLoginInfo()
		{
			this.ExternalLoginProviderInfo = new ExternalLoginProviderInfo("Google", this.ClientId, this.ClientSecret, typeof(GoogleAuthProviderApi), new Dictionary<string, string>
			{
				{
					"UserInfoEndpoint",
					this.UserInfoEndpoint
				}
			}, null);
		}

		public virtual ExternalLoginProviderInfo GetExternalLoginInfo()
		{
			return this.ExternalLoginProviderInfo;
		}
	}
}
