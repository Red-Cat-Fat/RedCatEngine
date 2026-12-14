# Changelog

All notable changes to Conditions package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.2] - 2026-12-12

### Added

- `ConditionsStateFieldTests`: the package checks itself with `StateFieldFinder` — long-living types must not hold hidden instance state (use `[AllowState("reason")]` for legal state).

### Changed

- Dependencies updated: Dependency Injection (1.3.0), Values (1.1.2).

## [1.1.1] - 2026-10-14

### Fixed

- `ConditionConfig` is no longer abstract, so the *Configs/Condition/Config container* menu item creates assets.

## [1.1.0] - 2026-10-12

### Added

- IsActiveGameObject condition.

### Changed

- BaseSingleServiceCondition synchronized with the production code base.

## [1.0.0] - 2024-07-15

### Added

- Base configs