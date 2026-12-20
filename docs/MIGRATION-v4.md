# Cirreum.AuthenticationProvider v3 → v4 Migration

## Why v4

v4 is the package's move to .NET 11. It also removes one setting that was never used.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 3.x. |
| `AuthenticationProviderInstanceSettings.Section` | The `instanceSection` argument of `AddAuthenticationForWebApi` and `AddAuthenticationForWebApp`. In another registrar: `builder.Configuration.GetSection(this.GetInstanceSectionPath(key))`. |

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **If you wrote your own registrar,** check whether it reads `settings.Section`. It was always `null`.

Applications that only configure the providers that Cirreum ships have nothing else to change.

## What Didn't Change

- The configuration: the same sections, keys and defaults.
- The registrar base classes, `IAuthenticationBuilder`, `ISchemeSelector` and the session ticket contracts.
- `ConfigureCoordination` and `AddDefaultCoordinationScope`.

## Downstream Package Impact

The `Cirreum.Authentication.*` packages, `Cirreum.Runtime.AuthenticationProvider` and
`Cirreum.Runtime.Authentication` need a version that targets `net11.0`. `Cirreum.Contracts` 7.0,
`Cirreum.Providers` 2.0 and `Cirreum.Coordination` 2.0 have migration guides of their own.

## See also

- [CHANGELOG.md](CHANGELOG.md)
