namespace Cirreum.AuthenticationProvider.Tests.Registrars;

using Cirreum.AuthenticationProvider;
using Cirreum.AuthenticationProvider.Configuration;
using Cirreum.Security;

/// <summary>
/// Concrete test doubles for exercising
/// <see cref="HeaderAuthenticationProviderRegistrar{TSettings, TInstanceSettings}"/>.
/// </summary>
internal sealed class TestHeaderInstanceSettings : HeaderAuthenticationProviderInstanceSettings {
}

internal sealed class TestHeaderSettings : AuthenticationProviderSettings<TestHeaderInstanceSettings> {
}

internal sealed class TestHeaderRegistrar : HeaderAuthenticationProviderRegistrar<TestHeaderSettings, TestHeaderInstanceSettings> {

	public override string ProviderName => "TestHeader";

	public override SubjectKind SubjectKind => SubjectKind.Machine;

	public string? RejectClient { get; init; }

	public List<(string Key, string Scheme, string ClientId)> Added { get; } = [];

	public override void ValidateSettings(TestHeaderInstanceSettings settings) {
		if (this.RejectClient is not null && settings.ClientId == this.RejectClient) {
			throw new InvalidOperationException($"Client '{settings.ClientId}' is rejected.");
		}
	}

	protected override void AddAuthenticationHandler(
		string key,
		TestHeaderInstanceSettings settings,
		IAuthenticationBuilder builder) =>
		this.Added.Add((key, settings.Scheme, settings.ClientId));

}
