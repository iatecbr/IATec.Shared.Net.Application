# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [3.0.0] - 2026-12-28

First stable version of the 3.x line. It was validated as release candidate `3.0.0-rc.1`, which has the same content.

> **Do not use `3.0.1-rc.1` or `3.0.1-rc.2`.** They were published to the feed with a wrong version number: the patch number was raised without any fix after a version that was never released. Their content is the same as this version, except that `3.0.1-rc.1` still has the misspelled package title. Version `3.0.0` supersedes them, even though NuGet sorts it below them: reference `3.0.0` explicitly.

### Changed

- **BREAKING**: Removed the `PagePaginate` extensions (`PaginateAsync`) from `IATec.Shared.Application`. EF Core pagination now belongs to `IATec.Shared.EF.Repository` (repository `IATec.Shared.Net.Persistence.EF`). This package keeps only the pagination contracts `FilterParams` and `Page<T>`.
- The package version is read from `eng/versions.json` (same convention as `IATec.Shared.Net.Report`) instead of the project file.
- Dependency versions are centralized in `Directory.Packages.props` and restored with committed lock files.

### Removed

- **BREAKING**: Removed the `FluentResults` package dependency. Projects that received `FluentResults` transitively through this package must reference it directly or through `IATec.Shared.EF.Repository`.

### Fixed

- NuGet package title corrected from "IATec Sheare .Net Application" to "IATec Shared .Net Application".

### Added

- Unit tests for the `FilterParams` defaults and `Page<T>`, run by the pipeline before packing.
- `samples/IATec.Shared.Application.Samples`, a runnable example for `FilterParams` and `Page<T>.Set`.
- The NuGet package now contains the README and declares the MIT license expression.

### Migration

- Add `IATec.Shared.EF.Repository` to projects that paginate EF Core queries.
- Import `IATec.Shared.EF.Repository.Extensions` and call `PaginateAsync` from that package.

## [2.0.0] - 2026-05-20

### Added
- XML documentation (`///`) on all public members.
- Updated `README.md` with project overview, structure, features, compatibility, and dependencies.

### Changed
- **BREAKING**: Renamed `Paginate` extension methods to `PaginateAsync` to follow async naming conventions.
- **BREAKING**: Changed `Page<T>.Rows` from `IEnumerable<T>?` to `IReadOnlyList<T>` to prevent multiple enumerations and enforce non-null collections.
- **BREAKING**: Replaced AutoMapper-based mapping with a projection selector (`Func<TSource, TResult>`) in `PaginateAsync`, removing the external AutoMapper dependency.

### Removed
- Removed `AutoMapper` package dependency.

### Fixed
- Fixed anti-pattern where `Task.RunSynchronously()` was used to create synchronous Tasks.
- Fixed `.Take((page * limit)..limit)` range operator bug in `IQueryable<T>` pagination.
- Fixed incorrect `Length` assignment when query result is empty (was passing `page` instead of `0`).

## [1.1.0] - 2026-01-09

### Changed
- Updated target frameworks to include .NET 10 (`net10.0`).
- Updated library dependencies to latest compatible versions.

## [1.0.0] - 2025-08-11

### Added
- Initial release of the shared application library.
- `FilterParams` abstract class for pagination and sorting parameters.
- `Page<T>` generic wrapper for paginated results.
- `PagePaginate` extension methods for `IQueryable<T>` with FluentResults integration.
- Multi-target framework support (`net8.0`, `net9.0`).
- NuGet package configuration with metadata, icon, and license.
