namespace Cirreum.AuthenticationProvider.Tests.Registrars;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public class HeaderAuthenticationProviderRegistrarTests {

	private static TestAuthenticationBuilder Builder() => new(new ServiceCollection());

	private static TestHeaderInstanceSettings Instance(string clientId = "partner", string headerName = "X-Api-Key") => new() {
		Enabled = true,
		ClientId = clientId,
		HeaderName = headerName
	};

	[Fact]
	public void Enabled_instance_adds_a_handler_named_after_its_key() {
		var registrar = new TestHeaderRegistrar();

		registrar.RegisterInstance("partnerA", Instance(), Builder());

		registrar.Added.Should().Equal(("partnerA", "partnerA", "partner"));
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void Missing_client_id_is_refused(string clientId) {
		var registrar = new TestHeaderRegistrar();

		var act = () => registrar.RegisterInstance("partnerA", Instance(clientId), Builder());

		act.Should().Throw<InvalidOperationException>().WithMessage("*partnerA*ClientId*");
		registrar.Added.Should().BeEmpty();
	}

	[Theory]
	[InlineData("")]
	[InlineData("   ")]
	public void Missing_header_name_is_refused(string headerName) {
		var registrar = new TestHeaderRegistrar();

		var act = () => registrar.RegisterInstance("partnerA", Instance(headerName: headerName), Builder());

		act.Should().Throw<InvalidOperationException>().WithMessage("*partnerA*HeaderName*");
		registrar.Added.Should().BeEmpty();
	}

	[Fact]
	public void Rejected_settings_never_reach_the_handler() {
		var registrar = new TestHeaderRegistrar { RejectClient = "partner" };

		var act = () => registrar.RegisterInstance("partnerA", Instance(), Builder());

		act.Should().Throw<InvalidOperationException>().WithMessage("*rejected*");
		registrar.Added.Should().BeEmpty();
	}

	[Fact]
	public void Instances_are_bound_from_configuration_and_disabled_ones_skipped() {
		var settings = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string?> {
				["Instances:partnerA:Enabled"] = "true",
				["Instances:partnerA:ClientId"] = "a",
				["Instances:partnerB:ClientId"] = "b",
				["Instances:partnerC:Enabled"] = "false",
				["Instances:partnerC:ClientId"] = "c"
			})
			.Build()
			.Get<TestHeaderSettings>()!;
		var registrar = new TestHeaderRegistrar();

		registrar.Register(settings, Builder());

		settings.Instances["partnerA"].HeaderName.Should().Be("X-Api-Key");
		registrar.Added.Should().Equal(("partnerA", "partnerA", "a"));
	}

	[Fact]
	public void The_same_key_may_be_used_by_two_providers() {
		// The duplicate guard is per provider. ASP.NET Core refuses the second scheme of the same name.
		var builder = Builder();
		new TestAudienceRegistrar().RegisterInstance("main", new() { Enabled = true, Audience = "aud" }, builder);
		var registrar = new TestHeaderRegistrar();

		registrar.RegisterInstance("main", Instance(), builder);

		registrar.Added.Should().ContainSingle();
	}

}
