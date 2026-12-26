## Goal (implementer restatement)

JSON-RPC: parse each frame once and answer server requests
- **RR-jsonrpc-08:** Answer a server request with "method not found" instead of dropping it. Add a `ServerRequest` member to `JsonRpcInboundKind` and write `{"jsonrpc":"2.0","id":…,"error":{"code":-32601,"message":"Method not found"}}`, echoing the id with its original JSON type.
- **RR-jsonrpc-09:** Keep the exception and the bad line when a session faults. Store the exception on the context, pass it as the inner exception, and put a shortened copy of the line in the malformed-frame message.
- **RR-jsonrpc-11:** Delete the internal members the finding lists, which only tests use, and write both frames from one method with an optional id.
- **RR-jsonrpc-12:** Parse each response once. Have `ReadInbound` return a closed union (response with result text, response with error, server request, notification, malformed) and carry that on the `Response` signal. `JsonRpcMessages.Parse` goes away.
- **RR-jsonrpc-05:** Indented serializer options break the one-line frame. Write the parameters through the frame's own writer, which is not indented: `JsonSerializer.Serialize(utf8JsonWriter, value, jsonTypeInfo)`. This also drops one string copy.
- **RR-jsonrpc-06:** An error with an empty message throws `ArgumentException`. Delete the guard in the constructor. The text comes from another process, so an empty value is data and not a caller mistake.
- Tasks 083 and 139 ruled out dispatching server methods. A fixed "method not found" reply is not dispatch.

## Session

2026-12-26. Checked task 173 decisions, T24 and the six accepted JSON-RPC findings against the claimed branch.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T05:57:52Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 26f573a4-b93c-4881-bd14-366b796047a0, max-turns 120, artifacts verdict.json — 2026-12-26T06:00:36Z

- 2026-12-26. Addressed M1–M3. The first test run loaded stale assemblies. Moved aside the three runfile caches for this checkout and reran serially. The initial glob also tried json-rpc-session-machine.fake-seam.cs, a shared helper without a standalone entry point. It compiled through the machine tests.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:04:31Z

- 2026-12-26. Fix pass 3 merged origin/master (411f256) into task 196. Both sides shortened the analyzer design comments. Kept the compact version and stated which argument supplies the gh sub-verb. The executable code matched.
- Implement oracle: implement-fix-3 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T06:09:20Z
- Conflict: ci found origin/master (4c190c89e) conflicting in tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T06:07:39Z

## Spec corrections

RR-jsonrpc-08 says “Add a `ServerRequest` member to `JsonRpcInboundKind`”. Use a `ServerRequest` variant of the closed hierarchy in RR-jsonrpc-12 so only that variant carries a raw id (M2).

## Results

The JSON-RPC client parses each inbound envelope once and returns a fixed method-not-found error for server requests while preserving the id token. Requests and notifications share a compact frame writer. Only result and error variants can complete a request. Session faults retain the exception even on later sends and notifications and include up to 160 characters of malformed input. Empty remote error messages keep their error code. Removed the unused internal paths listed in RR-jsonrpc-11.

### How to validate

Smoke — Run the following gates in order. The test command has no files parameter, so each runfile runs separately.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` passed 22/22.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs` passed 28/28.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs` passed 14/14.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 24/24 after shortening the design comments to meet the audit line cap.
- `ganda repo audit --fix` passed 44 checks with one warning about the separate live task 177.

Expect — A server request using the pending client id receives -32601 with its original id type. Only the subsequent result completes the client call. Indented parameters stay on one line. Malformed stdout appears in the exception and a missing executable retains its Win32Exception. After a launcher banner faults the session, a second send and a notification retain the same JsonException and banner text.

### Fix pass 3 validation

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 24/24.
- `ganda repo audit --fix` passed 45 checks with zero warnings.

### Review disposition

Accepted exceptions after 3 rounds (roster: general). No finding is open. Round 3 covered the merge of origin/master (411f256) and raised nothing new. Files are under `review/`: `review-framework.md`, `round-1/`, `round-2/`, and `round-3/`.

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 (M1) | 0 |
| suggestion | 0 | 2 (M2, M3) | 0 |
| nit | 0 | 0 | 2 (M4, M5) |

- M4, wontfix by the reviewer: some odd response shapes fault the whole session. Constructed trigger. No org server is known to send them.
- M5, wontfix by the reviewer: `StartupBanner_Should_SurviveSubsequentRefusals` can fail when the banner faults the session before `StartAsync` returns. A probe hit this in 1 of 1,060 starts, only with 24 starts in parallel, and in 0 of 100 sequential starts. If it shows up in CI, have the child read one line before it prints the banner.

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
- Round 3: Done
