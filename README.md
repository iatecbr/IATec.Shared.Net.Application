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
- **EF Core pagination**: the `PaginateAsync` extensions live in `IATec.Shared.EF.Repository`, because database execution belongs to the persistence layer. See the `IATec.Shared.Net.Persistence.EF` repository.

## Compatibility

- **Target Frameworks:** `net8.0`, `net9.0`, `net10.0`

## Dependencies

This package has no runtime or package dependencies.

## Repository

[https://github.com/iatecbr/IATec.Shared.Net.Application](https://github.com/iatecbr/IATec.Shared.Net.Application)

## Changelog

See [CHANGELOG.md](CHANGELOG.md) for a detailed history of changes.

