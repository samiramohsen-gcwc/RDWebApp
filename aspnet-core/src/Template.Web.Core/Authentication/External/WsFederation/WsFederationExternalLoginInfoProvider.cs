using Template.Authentication.External;
using System;
using System.Collections.Generic;
using System.Text;

namespace Template.Web.Authentication.External.WsFederation
{
	public class WsFederationExternalLoginInfoProvider : IExternalLoginInfoProvider
	{

		public string Name { get; } = "WsFederation";

		protected string ClientId { get; set; }

		protected string Tenant { get; set; }

		protected string MetaDataAddress { get; set; }

		protected string Authority { get; set; }

		protected List<JsonClaimMap> JsonClaimMaps { get; set; }

		protected ExternalLoginProviderInfo ExternalLoginProviderInfo { get; set; }

		public WsFederationExternalLoginInfoProvider(string clientId, string tenant, string metaDataAddress, string authority, List<JsonClaimMap> jsonClaimMaps = null)
		{
			this.ClientId = clientId;
			this.Tenant = tenant;
			this.MetaDataAddress = metaDataAddress;
			this.Authority = authority;
			this.JsonClaimMaps = jsonClaimMaps;
			this.CreateExternalLoginProviderInfo();
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002CA0 File Offset: 0x00000EA0
		private void CreateExternalLoginProviderInfo()
		{
			this.ExternalLoginProviderInfo = new ExternalLoginProviderInfo("WsFederation", this.ClientId, "", typeof(WsFederationAuthProviderApi), new Dictionary<string, string>
			{
				{
					"Tenant",
					this.Tenant
				},
				{
					"MetaDataAddress",
					this.MetaDataAddress
				},
				{
					"Authority",
					this.Authority
				}
			}, this.JsonClaimMaps);
		}

		public virtual ExternalLoginProviderInfo GetExternalLoginInfo()
		{
			return this.ExternalLoginProviderInfo;
		}
	}
}
