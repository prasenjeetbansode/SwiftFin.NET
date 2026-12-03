# SwiftFin.NET

A C# library for parsing, modeling, building, and serializing SWIFT FIN (ISO 15022) MT messages. It includes FIN blocks 1-5, typed MT103/MT202/MT940/MT950 models, RJE/PPC readers and writers, BIC/IBAN utilities, and JSON conversion. Targets .NET Standard 2.0 and .NET 8.

The public API currently uses the `ProwideCore.*` namespaces. See the [package README](src/ProwideCore.NET/README.md) for features, installation, and usage examples.

## Build and test

```powershell
dotnet test ProwideCore.NET.slnx
```

## License

Apache-2.0. See [LICENSE.txt](LICENSE.txt).
