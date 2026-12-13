# WebNet.OrleansToolkit.MartenGrainDirectory

A PostgreSQL-backed grain directory provider for [Microsoft Orleans](https://learn.microsoft.com/dotnet/orleans/), implemented with [Marten](https://martendb.io/).

`MartenGrainDirectory` implements Orleans' `IGrainDirectory` interface and persists grain activation addresses as Marten documents. This lets grain directory entries live in PostgreSQL instead of a silo-local or distributed in-memory directory.

## Features

- Implements `Orleans.GrainDirectory.IGrainDirectory`
- Uses Marten lightweight document sessions
- Stores one document per Orleans `GrainId`
- Supports lookup, registration, and registration removal
- Supports Marten's configurable PostgreSQL schema and connection settings
- Automatically disposes the underlying Marten `DocumentStore`

## Requirements

- .NET 11
- Microsoft Orleans 10.4.2 or a compatible 10.x release
- PostgreSQL
- Marten 10

## Installation

From the repository root:

```shell
dotnet add package WebNet.OrleansToolkit.MartenGrainDirectory
```

Or install the package with its project URL through NuGet in your usual package workflow:

```text
https://github.com/miserix13/WebNet.OrleansToolkit.MartenGrainDirectory
```

## Configuration

Create a Marten `StoreOptions` instance, configure its PostgreSQL connection, and add the grain directory to your silo builder:

```csharp
using Marten;
using Orleans.Hosting;
using WebNet.OrleansToolkit.MartenGrainDirectory;

var martenOptions = new StoreOptions();
martenOptions.Connection("Host=localhost;Database=orleans;Username=postgres;Password=postgres");

// Optional: keep the directory documents outside Marten's default schema.
martenOptions.DatabaseSchemaName = "orleans_directory";

var host = Host.CreateDefaultBuilder(args)
    .UseOrleans(siloBuilder =>
    {
        siloBuilder.AddGrainDirectory(
            "Marten",
            (serviceProvider, name) => new MartenGrainDirectory(martenOptions));

        // Add cluster, endpoint, and membership configuration here.
    })
    .Build();

await host.RunAsync();
```

The directory name must match the directory name selected for the grain types that should use this provider. Configure all silos in the cluster consistently.

## How it Works

`MartenGrainDirectory` stores an activation record containing:

- Grain ID
- Activation ID
- Silo address
- Membership version

The Marten document key is the string form of `GrainId`.

| Operation | Behavior |
| --- | --- |
| `Lookup` | Loads the matching `DirectoryEntry`; returns `null` when no document exists. |
| `Register` | Stores or replaces the document for the grain address. |
| `Unregister` | Deletes the matching document when it exists. |
| `UnregisterSilos` | Not implemented by this provider; throws `NotSupportedException`. |
| `DisposeAsync` | Disposes the Marten `DocumentStore`. |

## PostgreSQL Schema

Marten may create the document table and required database objects according to your `StoreOptions` and Marten configuration. In production, provision and migrate PostgreSQL schema separately or configure Marten's auto-create behavior explicitly. Ensure every silo has network access to the same database and sufficient permissions to read and write directory records.

## Limitations

- `UnregisterSilos(List<SiloAddress>)` is not currently implemented.
- The implementation does not currently perform its own silo-cleanup sweep or stale-registration policy beyond Orleans directory calls.
- Use the same PostgreSQL database and consistent Marten options across silos that share directory state.

For background information, see the [Orleans grain directory documentation](https://learn.microsoft.com/dotnet/orleans/implementation/grain-directory).

## Building

```shell
dotnet build
```

The project produces a NuGet package when it builds.

## License

Licensed under the [MIT License](LICENSE.txt).