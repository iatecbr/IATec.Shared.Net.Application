# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [3.0.1-rc.1] - 2026-12-24

### Added
- Added `samples/IATec.Shared.Application.Samples`, a runnable example for `FilterParams` and `Page<T>.Set`.

### Changed
- Moved package version ownership to `eng/versions.json`, matching the independent package versioning convention used by `IATec.Shared.Net.Report`.
- Centralized dependency versions in `Directory.Packages.props` and committed restore lock files.
- Updated package metadata to include the root README and MIT license expression.
- Updated the README with the Samples entry point, version source and API coverage.

## [3.0.0] - 2026-12-24
### Changed
- **BREAKING**: Removed the EF Core-specific `PagePaginate` extensions from `IATec.Shared.Application`. The asynchronous pagination implementation now belongs to `IATec.Shared.EF.Repository` in `IATec.Shared.Net.Persistence.EF`.
- `IATec.Shared.Application` now contains only application pagination contracts and wrappers (`FilterParams` and `Page<T>`), without an Entity Framework dependency.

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
