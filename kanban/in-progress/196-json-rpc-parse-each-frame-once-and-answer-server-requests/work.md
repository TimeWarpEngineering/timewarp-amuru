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

## Results

The JSON-RPC client parses each inbound envelope once and returns a fixed method-not-found error for server requests while preserving the id token. Requests and notifications share a compact frame writer. Session faults retain the exception and include up to 160 characters of malformed input. Empty remote error messages keep their error code. Removed the unused internal paths listed in RR-jsonrpc-11.

### How to validate

Smoke — Run the following gates in order. The test command has no files parameter, so each runfile runs separately.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-client.send-async.cs` passed 21/21.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.cs` passed 28/28.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/json-rpc/json-rpc-session-machine.send-async.guard.cs` passed 14/14.
- `dotnet run --file tests/timewarp-amuru/single-file-tests/analyzers/shell-builder-analyzer.cs` passed 24/24 after shortening the design comments to meet the audit line cap.
- `ganda repo audit --fix` passed 44 checks with one warning about the separate live task 186.

Expect — A server request using the pending client id receives -32601 with its original id type. Only the subsequent result completes the client call. Indented parameters stay on one line. Malformed stdout appears in the exception and a missing executable retains its Win32Exception.

## Review

- Round 1: Blocked — open M1, M2, M3
