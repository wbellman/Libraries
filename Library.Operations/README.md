# Library.Operations

A small result type for .NET. An operation returns an `Outcome<T>`: a value or an error, never both and never neither.
Steps chain without `try`/`catch` or null checks, and an error skips the steps after it.

```csharp
using Library.Operations.Extensions;
using static Library.Operations.Functions.Outcomes;

Task<Outcome<Course>> SetCourse(Heading heading)
    => ReadPower()
        .AsDependency("Main power")
        .Next(power => Plot(heading, power))
        .TapError(error => log.LogWarning("{Error}", error));
```

- **Stack:** C#, .NET 10, no dependencies. Ready for trimming and AOT.
- **Package:** `LogicalArtisan.Library.Operations` on GitHub Packages.
- **Techniques and reference:** [docs/CORE_CONCEPTS.md](docs/CORE_CONCEPTS.md)

## Build and test

From the repository root:

```powershell
dotnet build Library.Operations
dotnet test --project tests/Library.Operations.Tests
```
