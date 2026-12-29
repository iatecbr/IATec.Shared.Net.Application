# IATec.Shared.Net.Application

Shared library by IATec to assist in the development of .NET applications.

## Purpose

Provide common utility classes and wrappers for data pagination, standardizing paginated list responses across internal projects.

## Structure

```
src/
└── Wrappers/
    ├── FilterParams.cs    # Pagination parameters (Page, Limit, OrderBy, OrderDirection)
    └── Page.cs            # Generic paginated result wrapper (Length, Rows)
```

## Features

- **FilterParams**: abstract class with default properties for pagination and sorting.
- **Page<T>**: wrapper for paginated results with a non-null `IReadOnlyList<T>`.
- **EF Core pagination**: the `PaginateAsync` extensions live in `IATec.Shared.EF.Repository`, because database execution belongs to the persistence layer. See the `IATec.Shared.Net.Persistence.EF` repository. `IATec.Shared.EF.Repository` 2.0.0 targets `net9.0` and `net10.0`, so a `net8.0` project can use these contracts but not `PaginateAsync`. To migrate from `PaginateAsync` in version 2.0.0, see the Migration section of the 3.0.0 entry in `CHANGELOG.md`.

## Compatibility

- **Target Frameworks:** `net8.0`, `net9.0`, `net10.0`

## Installation

```xml
<PackageReference Include="IATec.Shared.Application" Version="3.0.0" />
```

## Samples

`samples/IATec.Shared.Application.Samples` is a runnable console project demonstrating `FilterParams` and `Page<T>.Set`.

```bash
dotnet run --project samples/IATec.Shared.Application.Samples
```

## Versioning

The package version is the value for `IATec.Shared.Application` in `eng/versions.json`. Dependency versions are centralized in `Directory.Packages.props` and restored with lock files. Package changes are recorded in `CHANGELOG.md` using independent Semantic Versioning entries.

## Dependencies

This package has no runtime or package dependencies.

## Repository

[https://github.com/iatecbr/IATec.Shared.Net.Application](https://github.com/iatecbr/IATec.Shared.Net.Application)

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for a detailed history of changes.

