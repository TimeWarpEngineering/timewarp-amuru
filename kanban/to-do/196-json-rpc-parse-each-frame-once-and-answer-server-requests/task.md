# JSON-RPC: parse each frame once and answer server requests

## Description

A request from the server is dropped without an answer. Each response is parsed twice, and the two results can disagree. A fault keeps only a message, not its cause.

## Depends on

- 178

## Checklist

- [ ] **RR-jsonrpc-08:** Answer a server request with "method not found" instead of dropping it. Add a `ServerRequest` member to `JsonRpcInboundKind` and write `{"jsonrpc":"2.0","id":…,"error":{"code":-32601,"message":"Method not found"}}`, echoing the id with its original JSON type.
- [ ] **RR-jsonrpc-09:** Keep the exception and the bad line when a session faults. Store the exception on the context, pass it as the inner exception, and put a shortened copy of the line in the malformed-frame message.
- [ ] **RR-jsonrpc-11:** Delete the internal members the finding lists, which only tests use, and write both frames from one method with an optional id.
- [ ] **RR-jsonrpc-12:** Parse each response once. Have `ReadInbound` return a closed union (response with result text, response with error, server request, notification, malformed) and carry that on the `Response` signal. `JsonRpcMessages.Parse` goes away.
- [ ] **RR-jsonrpc-05:** Indented serializer options break the one-line frame. Write the parameters through the frame's own writer, which is not indented: `JsonSerializer.Serialize(utf8JsonWriter, value, jsonTypeInfo)`. This also drops one string copy.
- [ ] **RR-jsonrpc-06:** An error with an empty message throws `ArgumentException`. Delete the guard in the constructor. The text comes from another process, so an empty value is data and not a caller mistake.

## Constraints

- Tasks 083 and 139 ruled out dispatching server methods. A fixed "method not found" reply is not dispatch.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-26. It is recommendation T24 of the repository review in task 173. Before changing anything, read `repo-review/decisions.md` there, the note on T24 in `repo-review/recommendations.md`, and RR-jsonrpc-08, RR-jsonrpc-09, RR-jsonrpc-11, RR-jsonrpc-12, RR-jsonrpc-05, RR-jsonrpc-06 in `repo-review/disposition.md` and `repo-review/boundaries/`. Where they differ, decisions come first, then the disposition. The review looked at snapshot 5fd887f, so check that each place still looks the same.
