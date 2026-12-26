# DotNet Fluent API Reference

The `DotNet` class in `TimeWarp.Amuru` is a fluent wrapper over the `dotnet` CLI. Builders run through `RunAsync` (streams to the terminal, returns the exit code) and `CaptureAsync` (returns `CommandOutput`). There is no `ExecuteAsync`, `GetStringAsync`, or `GetLinesAsync`.

Default validation is `None`: a non-zero exit is the returned exit code or `CommandOutput.Success == false`. It is not thrown, and it is not rewritten into an empty string.

## Execution

```csharp
int exitCode = await DotNet.Build()
  .WithProject("MyApp.csproj")
  .WithConfiguration("Release")
  .WithNoRestore()
  .RunAsync();

CommandOutput output = await DotNet.Build()
  .WithProject("MyApp.csproj")
  .CaptureAsync();

string stdout = output.Stdout;
string[] lines = output.GetLines();
bool succeeded = output.Success;
```

Every executable dotnet builder supports the [shared execution and streaming methods](#shared-builder-members).

## Commands

### `DotNet.Run()`

```csharp
await DotNet.Run().RunAsync();

await DotNet.Run()
  .WithTarget(RunTarget.Project("MyApp.csproj"))
  .WithConfiguration("Release")
  .WithLaunchProfile("Production")
  .RunAsync();

await DotNet.Run()
  .WithTarget(RunTarget.File("app.cs"))
  .WithNoCache()
  .WithArtifactsPath("artifacts")
  .WithTimeout(TimeSpan.FromMinutes(10))
  .WithArguments("--verbose", "--port", "8080")
  .RunAsync();
```

`WithNoCache` adds `--no-cache` (always build). `WithArtifactsPath`, `WithTimeout`, and `WithTimeoutGracePeriod` match the build builder. `WithStandardInput` pipes text to the child. An empty string is immediate EOF. The text is not a command-line token. `DotNet.Builder()` has the same method.

### `DotNet.Build()`

`Build()` and `Build(string project)` both exist. The string overload is `WithProject`.

```csharp
await DotNet.Build().RunAsync();

await DotNet.Build("MyApp.csproj")
  .WithConfiguration("Release")
  .WithFramework("net11.0")
  .WithRuntime("win-x64")
  .WithProperty("Version", "1.0.0")
  .WithNoRestore()
  .WithNoLogo()
  .WithVerbosity(Verbosity.Minimal)
  .WithArtifactsPath("artifacts")
  .WithTimeout(TimeSpan.FromMinutes(10))
  .RunAsync();
```

`WithArtifactsPath` adds `--artifacts-path`. `WithNoLogo` adds `--nologo`. `WithTimeout` and `WithTimeoutGracePeriod` limit the process. They are not command-line tokens.

### `DotNet.MsBuild()`

`MsBuild()` and `MsBuild(string project)` both exist. `WithTarget`, `WithProperty`, `WithGetProperty`, `WithGetItem`, and `WithGetTargetResult` are repeatable and emit `-t:`, `-p:`, `-getProperty:`, `-getItem:`, and `-getTargetResult:` in call order. Setting a property name again replaces its value in place. Property and item queries without targets, target results or restore skip telemetry. Other calls add a `dotnet.build` event with `build.command` set to `msbuild`, and the span retains the build tags only when it has one such event.

```csharp
await DotNet.MsBuild("MyApp.csproj")
  .WithTarget("Clean")
  .WithTarget("Build")
  .WithProperty("Configuration", "Release")
  .WithRestore()
  .WithNoLogo()
  .WithBinaryLog("artifacts/build.binlog")
  .RunAsync();

CommandOutput version = await DotNet.MsBuild("MyApp.csproj")
  .WithGetProperty("Version")
  .CaptureAsync();

CommandOutput packable = await DotNet.MsBuild("MyApp.csproj")
  .WithNoLogo()
  .WithNodeReuse(false)
  .WithGetProperty("IsPackable,PackageId")
  .CaptureAsync();
```

`WithNodeReuse(false)` emits `-nodeReuse:false`. `WithNodeReuse(true)` emits `-nodeReuse:true`. Omitting it leaves the switch off the command line.

### `DotNet.Format()`

`Format()` and `Format(string projectOrSolution)` both exist. `WithExclude` is repeatable and emits `--exclude` in call order. `WithVerifyNoChanges` emits `--verify-no-changes`.

```csharp
await DotNet.Format("MyApp.slnx")
  .WithSeverity("warn")
  .WithExclude("**/benchmarks/**")
  .WithVerifyNoChanges()
  .RunAsync();
```

### `DotNet.Test()`

```csharp
await DotNet.Test().RunAsync();

CommandOutput testOutput = await DotNet.Test()
  .WithProject("MyApp.Tests.csproj")
  .WithConfiguration("Release")
  .WithFilter("Category=Unit")
  .WithLogger("trx;LogFileName=TestResults.trx")
  .WithBlame()
  .WithArguments("--coverage", "--coverage-output-format", "cobertura", "--coverage-output", "coverage.cobertura.xml")
  .WithTimeout(TimeSpan.FromMinutes(20))
  .CaptureAsync();
```

`WithArguments` appends tokens after the typed options and does not insert `--`. Use it for Microsoft.Testing.Platform extension options. `WithArtifactsPath`, `WithTimeout`, and `WithTimeoutGracePeriod` match the build builder.

### `DotNet.Clean()`

```csharp
await DotNet.Clean().RunAsync();

await DotNet.Clean("MyApp.csproj")
  .WithConfiguration("Release")
  .WithFramework("net11.0")
  .WithRuntime("win-x64")
  .RunAsync();
```

### `DotNet.Restore()`

Lock-file restore is `WithLockedMode()`, not `WithLockMode()`.

```csharp
await DotNet.Restore().RunAsync();

await DotNet.Restore()
  .WithProject("MyApp.csproj")
  .WithSource("https://api.nuget.org/v3/index.json")
  .WithNoCache()
  .WithLockedMode()
  .RunAsync();
```

### `DotNet.Publish()`

Single-file and trimming are `WithSingleFile()` and `WithTrimmed()`.

```csharp
await DotNet.Publish().RunAsync();

await DotNet.Publish("MyApp.csproj")
  .WithConfiguration("Release")
  .WithRuntime("win-x64")
  .WithSelfContained()
  .WithReadyToRun()
  .WithSingleFile()
  .WithTrimmed()
  .WithOutput("./publish")
  .WithArtifactsPath("artifacts")
  .RunAsync();
```

`WithArtifactsPath` adds `--artifacts-path`.

### `DotNet.Pack()`

```csharp
await DotNet.Pack().RunAsync();

await DotNet.Pack("MyLibrary.csproj")
  .WithConfiguration("Release")
  .WithOutput("./packages")
  .WithArtifactsPath("artifacts")
  .WithVersionSuffix("beta")
  .IncludeSymbols()
  .IncludeSource()
  .WithServiceable()
  .RunAsync();
```

`WithArtifactsPath` adds `--artifacts-path`.

### `DotNet.AddPackage()`

```csharp
await DotNet.AddPackage("Newtonsoft.Json").RunAsync();
await DotNet.AddPackage("Newtonsoft.Json", "13.0.3").RunAsync();

await DotNet.AddPackage("Microsoft.Extensions.Logging")
  .WithProject("MyApp.csproj")
  .WithFramework("net11.0")
  .WithPrerelease()
  .WithSource("https://api.nuget.org/v3/index.json")
  .WithNoRestore()
  .RunAsync();
```

### `DotNet.NuGet()`

Use `Push` and `Locals` for NuGet operations. Push passes API keys through the child environment (`NUGET_API_KEY` and `NUGET_SYMBOL_API_KEY`).

```csharp
await DotNet.NuGet()
  .Push("artifacts/packages/MyLibrary.1.0.0.nupkg")
  .WithSource("https://api.nuget.org/v3/index.json")
  .WithApiKey(apiKey)
  .WithSkipDuplicate()
  .RunAsync();

await DotNet.NuGet().Locals().Clear(NuGetCacheType.All).RunAsync();
```

## Shared builder members

Every executable dotnet builder inherits these methods from `CommandBuilder<TBuilder>`.

- Configure the process with `WithWorkingDirectory`, `WithEnvironmentVariable`, `WithStandardInput`, `WithTimeout(TimeSpan)` and `WithTimeoutGracePeriod`.
- Choose validation with `WithNoValidation` or `WithZeroExitCodeValidation`.
- Execute with `RunAsync`, `CaptureAsync`, `RunAndCaptureAsync`, `PassthroughAsync`, `TtyPassthroughAsync` or `SelectAsync`.
- Stream with `StreamStdoutAsync`, `StreamStderrAsync`, `StreamCombinedAsync` or `StreamToFileAsync`.

NuGet Push also has `WithTimeout(int)` for the CLI's `--timeout` flag in seconds. Use `WithTimeout(TimeSpan)` to limit the lifetime of the process.

Builders emit positional arguments first, then typed options in call order. Setting a flag twice emits it once. Setting a value or a named property again replaces it in place. Repeatable options such as sources keep every value.

`WithProperty("DefineConstants", "A;B")` emits `--property:DefineConstants=A%3BB` or, for MSBuild, `-p:DefineConstants=A%3BB`. The same escaping applies to `WithProperties`. An existing `%3B` stays unchanged.

Each `WithArguments` call appends tokens, including empty strings. A null array throws `ArgumentNullException`. Run and Tool Run put one `--` before the forwarded arguments. Test and the raw builder pass them through without a separator.

`WithTerminalLogger` emits one argument, `--tl:<mode>`, where available. `dotnet pack` has no framework switch. `dotnet test` data collection is `WithCollect(dataCollector)`. `dotnet dev-certs https` export is `WithExportPath(path)` and emits `--export-path`. `dotnet run` takes a single `RunTarget`. Tool install and uninstall take `WithLocation(ToolLocation.Global())`, `ToolLocation.Local()`, or `ToolLocation.Path(directory)`. To select a manifest, use `WithLocation(ToolLocation.Local("./dotnet-tools.json"))`. Changing the location replaces the manifest too. Tool restore still accepts `WithToolManifest(path)`.

```csharp
await DotNet.Build()
  .WithWorkingDirectory("/path/to/project")
  .WithEnvironmentVariable("DOTNET_CLI_TELEMETRY_OPTOUT", "1")
  .WithProperty("Version", "1.0.0")
  .WithNoValidation()
  .RunAsync();
```

`WithNoValidation()` is the default made explicit. `WithZeroExitCodeValidation()` opts into throwing when the exit code is not zero.

A sub-builder (`DotNet.DevCerts().Https()`, `DotNet.Tool().Install(...)`, and similar) copies the parent’s options and standard input when it is created. Set validation on the parent before creating the sub-builder, or on the sub-builder itself.

For commands without a typed builder, use `DotNet.Builder().WithArguments("watch")`.

Query helpers on `DotNet`:

```csharp
CommandOutput sdks = await DotNet.WithListSdks().CaptureAsync();
CommandOutput version = await DotNet.WithVersion().CaptureAsync();
```

## Error handling

```csharp
CommandOutput failed = await DotNet.Test()
  .WithProject("NonExistentProject.csproj")
  .CaptureAsync();

if (!failed.Success)
{
  int exitCode = failed.ExitCode;
  string stderr = failed.Stderr;
}
```

`CaptureAsync` still returns the real stdout, stderr, and exit code. It does not collapse failure into an empty string. `RunAsync` returns that same exit code and does not throw.

A command that never ran reports `CommandResult.NeverRanExitCode` (`-1`).

## Pipelines

Builders do not pipe directly. `Build()` returns a `CommandResult`, which does.

```csharp
CommandOutput filtered = await DotNet.Builder()
  .WithArguments("list", "package", "--outdated")
  .Build()
  .Pipe("grep", "Microsoft")
  .CaptureAsync();

string[] failedTests = (await DotNet.Test()
  .WithLogger("console;verbosity=detailed")
  .Build()
  .Pipe("grep", "Failed")
  .CaptureAsync()).GetLines();
```

## Microsoft documentation

Option meanings match the `dotnet` CLI:

- [dotnet run](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-run)
- [dotnet build](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-build)
- [dotnet msbuild](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-msbuild)
- [dotnet test](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test)
- [dotnet clean](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-clean)
- [dotnet restore](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-restore)
- [dotnet publish](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-publish)
- [dotnet pack](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-pack)
- [dotnet add package](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-add-package)
- [dotnet nuget push](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-nuget-push)
