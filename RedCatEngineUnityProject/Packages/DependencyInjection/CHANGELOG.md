# Changelog

All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.3.0] - 2026-12-12

### Added

- `ApplicationContainer` writes an `Error` to `IContainerDiagnostics` once per type when a type is resolved from a closed container (`TryGetSingle`, `GetSingle`). Resolving inside the container's own `Dispose` stays silent. The result of the resolve is unchanged.
- `AllowStateAttribute` and `StateFieldFinder` (`Specials/StateCheck`): find hidden instance state (fields Unity does not serialize) in long-living types, so tests of dependent packages can check themselves.

## [1.2.1] - 2026-10-14

### Fixed

- `BindArrayType<TBind, TImpl>()`, `BindType(Type)`, `BindArrayType(Type)` and auto-created instances now notify the providers and waiters of the bound type instead of the instance type, so `IArrayProvider<TBind>` / array waiters such as `ISaveApplierContainer` receive them.
- `ReBindAsSingle` now updates single providers of the type instead of array providers.

## [1.2.0] - 2026-10-12

### Added

- ChildTypesCache and child containers support.
- Created rules and DI diagnostics.
- Editor tooling.
- Tests for child containers, concrete/base resolve and Unity object auto-create guard.

### Changed

- ApplicationContainer, CashContainer, UnityGameContainer, MonoConstruct synchronized with the production code base.
