# Cirreum.AuthenticationProvider 4.0.0-preview.1 — the authentication contracts on .NET 11

The first preview of Cirreum.AuthenticationProvider 4.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 3.x, which continues to be serviced.

**On the .NET 11 previews below it.** `Cirreum.Contracts` 7.0.0-preview.2, `Cirreum.Providers`
2.0.0-preview.1 and `Cirreum.Coordination` 2.0.0-preview.1.

**One unused setting is gone.** `AuthenticationProviderInstanceSettings.Section` was never set or read.

**Everything in 3.2.6 is included.** `SessionTicket.ToString()` does not contain the ticket value.

## Compatibility

Breaking: see [MIGRATION-v4.md](MIGRATION-v4.md). The configuration does not change. This is a prerelease; the
4.0.0 surface may still change before GA.

## See also

- [MIGRATION-v4.md](MIGRATION-v4.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 4.0.0 change across the previews.
