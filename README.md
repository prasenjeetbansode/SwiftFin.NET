# SwiftFin.NET

A C# library for parsing, modeling, building, and serializing SWIFT FIN (ISO 15022) MT messages. It includes FIN blocks 1-5, typed MT103/MT202/MT940/MT950 models, RJE/PPC readers and writers, BIC/IBAN utilities, and JSON conversion. Targets .NET Standard 2.0 and .NET 8.

The public API currently uses the `ProwideCore.*` namespaces. See the [package README](src/ProwideCore.NET/README.md) for features, installation, and usage examples.

## Build and test

```powershell
dotnet test ProwideCore.NET.slnx
```

## Release

The GitHub Actions release workflow runs when a `v*` tag is pushed. Add a repository Actions secret named `NUGET_API_KEY` containing a NuGet.org key with package push permission, then push a version tag:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

The workflow tests the solution, packs the library using the tag as its version, publishes the package and symbols to NuGet.org, and creates a GitHub Release with both package files. Existing NuGet versions are skipped.

## License

Apache-2.0. See [LICENSE.txt](LICENSE.txt).
