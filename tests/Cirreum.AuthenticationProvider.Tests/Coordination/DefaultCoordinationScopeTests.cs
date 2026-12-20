namespace Cirreum.AuthenticationProvider.Tests.Coordination;

using Cirreum;
using Cirreum.Authentication;
using Cirreum.Coordination;
using Microsoft.Extensions.DependencyInjection;

public class DefaultCoordinationScopeTests {

	private static ServiceCollection ServicesWithEnvironment() {
		var environment = Substitute.For<IDomainEnvironment>();
		environment.ApplicationName.Returns("orders");
		environment.EnvironmentName.Returns("Production");
		var services = new ServiceCollection();
		services.AddSingleton(environment);
		return services;
	}

	private static CoordinationScope Resolve(IServiceCollection services) {
		using var provider = services.BuildServiceProvider();
		return provider.GetRequiredService<CoordinationScope>();
	}

	[Fact]
	public void Default_scope_is_the_application_and_its_environment() {
		var services = ServicesWithEnvironment();

		services.AddDefaultCoordinationScope();

		Resolve(services).Should().Be(CoordinationScope.For("orders", "Production"));
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public void Explicit_scope_wins_in_any_order(bool explicitFirst) {
		var services = ServicesWithEnvironment();
		void AddExplicit() => services.AddCoordination(c => c.UseInMemory().WithScope("shared"));

		if (explicitFirst) {
			AddExplicit();
			services.AddDefaultCoordinationScope();
		} else {
			services.AddDefaultCoordinationScope();
			AddExplicit();
		}

		Resolve(services).Should().Be(new CoordinationScope("shared"));
	}

	[Fact]
	public void Missing_environment_says_what_to_do() {
		var services = new ServiceCollection();
		services.AddDefaultCoordinationScope();

		var act = () => Resolve(services);

		act.Should().Throw<InvalidOperationException>().WithMessage("*IDomainEnvironment*WithScope*");
	}

}
