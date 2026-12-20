namespace Cirreum.AuthenticationProvider.Tests.SessionTickets;

using Cirreum.AuthenticationProvider.SessionTicket;

public class SessionTicketTests {

	private static SessionTicket CreateTicket() => new() {
		TicketValue = "st_prod_secret",
		Subject = "user-1",
		Scheme = "descope",
		ExpiresAt = new DateTimeOffset(2026, 12, 19, 12, 0, 0, TimeSpan.Zero),
		Channel = "orders",
		Reference = "ref-7",
		Claims = new Dictionary<string, string> { ["tenant"] = "claim-value" }
	};

	[Fact]
	public void ToString_leaves_out_the_ticket_value_and_the_claims() {
		var text = CreateTicket().ToString();

		text.Should().NotContain("st_prod_secret");
		text.Should().NotContain("claim-value");
	}

	[Fact]
	public void ToString_still_identifies_the_ticket() {
		var text = CreateTicket().ToString();

		text.Should().Contain("user-1").And.Contain("descope").And.Contain("orders").And.Contain("ref-7");
	}

	[Fact]
	public void Tickets_with_different_values_are_not_equal() {
		var ticket = CreateTicket();

		(ticket with { TicketValue = "st_prod_other" }).Should().NotBe(ticket);
	}

}
