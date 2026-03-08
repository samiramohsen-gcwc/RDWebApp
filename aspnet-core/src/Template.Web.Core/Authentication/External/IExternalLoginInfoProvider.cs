namespace Template.Authentication.External
{
	public interface IExternalLoginInfoProvider
	{
		string Name { get; }
		ExternalLoginProviderInfo GetExternalLoginInfo();
	}
}
