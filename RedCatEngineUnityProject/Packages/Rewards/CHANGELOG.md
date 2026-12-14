# Changelog

All notable changes to Rewards package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.3] - 2026-12-12

### Added

- `RewardsStateFieldTests`: the package checks itself with `StateFieldFinder` — long-living types must not hold hidden instance state (use `[AllowState("reason")]` for legal state).

### Changed

- Dependencies updated: Dependency Injection (1.3.0), Conditions (1.1.2), Values (1.1.2).

## [1.0.2] - 2026-10-14

### Changed

- Dependencies updated to the fixed versions of Conditions (1.1.1), Configs (1.1.1), Dependency Injection (1.2.1) and Values (1.1.1).

## [1.0.1] - 2026-10-12

### Added

- Smoke tests.

## [1.0.0] - 2024-07-15

### Added

- Base configs