# dev CLI telemetry

`dev` calls `UseTelemetry()` with the service name `timewarp-amuru-dev`. The OTLP endpoint is not set in code. A run exports traces, metrics, and logs only when the endpoint variable below is set. An unset variable exports nothing.

Every route, including the DevCli routes (`clean`, `check-version`, `release`, `self-install`), gets one `TimeWarp.Nuru.Behavior` command span and a duration metric.

`dev` also registers the `TimeWarp.Amuru.Gh` `ActivitySource` (`Gh.ActivitySourceName`). The `workflow` routes call `gh` through the typed `Gh` builder, and each call is a `gh <verb> <sub-verb>` child span of the command span, tagged `gh.command`, `gh.repo` when set, `gh.api.endpoint` (path only) for `gh api`, `gh.exit_code`, and `gh.elapsed_ms`. No token, request body, or field value is tagged. See `source/timewarp-amuru-tools/gh-commands/gh.md`.

Each build, publish, pack, test or MSBuild command adds a `dotnet.build` event to `Activity.Current` (the command span). MSBuild skips property and item queries unless they also request targets, target results or restore. The first event also sets the span's `build.*` tags. A second event clears all three span tags, so look at the events for individual builds in routes such as `verify-samples`. Each event carries the fields below. Amuru exports no other arguments, paths or property values.

| Tag | Value |
|-----|-------|
| `build.command` | `build`, `publish`, `pack`, `test` or `msbuild` |
| `build.configuration` | The configuration passed with `WithConfiguration` or a `Configuration` property. Absent when none is passed. |
| `build.publish_aot` | `true` for a Native AOT publish: a `PublishAot` property, a `.cs` runfile (the SDK default) without `#:property PublishAot=false`, or a project file with `<PublishAot>true</PublishAot>`. `false` otherwise. |

`dev build` goes through `DotNet.Build()`, and `dev self-install` publishes `dev.cs` through `DotNet.Publish()`, so the two are told apart by `build.command` and `build.publish_aot`. `dev test` runs the test runfile with `dotnet run` and carries no `build.*` tags.

The GitHub Actions workflows in this repo do not set a collector or an endpoint.

## Environment

Set these on the `dev` process when a GitHub Actions job or a ganda walk wants the trace:

| Variable | Required | Meaning |
|----------|----------|---------|
| `OTEL_EXPORTER_OTLP_ENDPOINT` | to export | OTLP collector base URL. Unset means `dev` exports nothing. |
| `OTEL_SERVICE_NAME` | no | Overrides `timewarp-amuru-dev`. |
| `TRACEPARENT` | no | W3C trace context (`00-{trace-id}-{span-id}-{flags}`) when ganda, or another parent process, is the caller. |
| `TRACESTATE` | no | Optional W3C tracestate that accompanies `TRACEPARENT`. |

`OTEL_EXPORTER_OTLP_PROTOCOL` may be `grpc` (the SDK default) or `http/protobuf`.

`TelemetryBehavior` parents the command span to `Activity.Current`. When `TRACEPARENT` is valid, `dev` restores that context onto `Activity.Current` before `RunAsync`, using the caller's trace id and span id, so the command span joins the caller's trace. The restored activity is not itself exported.
