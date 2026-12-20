namespace Cirreum.AuthenticationProvider.Tests.Registrars;

using Cirreum.AuthenticationProvider;
using Cirreum.AuthenticationProvider.Configuration;
using Cirreum.Providers;
using Cirreum.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;

/// <summary>
/// Concrete test doubles for exercising
/// <see cref="AudienceAuthenticationProviderRegistrar{TSettings, TInstanceSettings}"/>
/// (and, through it, the registrar base's instance-key guard and scheme derivation).
/// </summary>
internal sealed class TestAudienceInstanceSettings : AudienceAuthenticationProviderInstanceSettings {
}

internal sealed class TestAudienceSettings : AuthenticationProviderSettings<TestAudienceInstanceSettings> {
}

internal sealed class TestAudienceRegistrar(ProviderRuntimeType runtimeType = ProviderRuntimeType.WebApi) : AudienceAuthenticationProviderRegistrar<TestAudienceSettings, TestAudienceInstanceSettings> {

	public override string ProviderName => "TestAudience";

	internal override ProviderRuntimeType RuntimeType => runtimeType;

	// Audience-based schemes validate JWTs issued to people. The declaration is per provider,
	// so the instance-key and scheme-derivation tests below all inherit it.
	public override SubjectKind SubjectKind => SubjectKind.Human;

	public List<string> WebApiSchemes { get; } = [];

	public List<string> WebAppSchemes { get; } = [];

	public override void AddAuthenticationForWebApi(
		IConfigurationSection instanceSection,
		TestAudienceInstanceSettings providerSettings,
		IAuthenticationBuilder builder) {
		this.WebApiSchemes.Add(providerSettings.Scheme);
	}

	public override void AddAuthenticationForWebApp(
		IConfigurationSection instanceSection,
		TestAudienceInstanceSettings providerSettings,
		IAuthenticationBuilder builder) {
		this.WebAppSchemes.Add(providerSettings.Scheme);
	}

}
