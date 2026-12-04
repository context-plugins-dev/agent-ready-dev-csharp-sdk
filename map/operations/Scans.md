<!-- Generated file — do not edit; regenerated with the SDK. -->

# Scans — operations

Accessor: `client.Scans` · Source: `src/AgentReadyDev/Api/Scans.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetScan

- **Auth**: `options.ApiKey`
- **Signature**: `GetScan(GetScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `Scan`
- **Error**: `ApiException<GetScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 404, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScanRequest` | `src/AgentReadyDev/Requests/Scans/GetScanRequest.cs` |
| `Scan` | `src/AgentReadyDev/Models/Scan.cs` |
| `GetScanError` | `src/AgentReadyDev/Errors/GetScanError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

### ListScans

- **Auth**: `options.ApiKey`
- **Signature**: `ListScans(ListScansRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `limit` ← `Limit`, `cursor` ← `Cursor`
- **Returns**: `ScanListResponse`
- **Error**: `ApiException<ListScansError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [401, 403, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScansRequest` | `src/AgentReadyDev/Requests/Scans/ListScansRequest.cs` |
| `ScanListResponse` | `src/AgentReadyDev/Models/ScanListResponse.cs` |
| `ListScansError` | `src/AgentReadyDev/Errors/ListScansError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

### StartScan

- **Auth**: `options.ApiKey`
- **Signature**: `StartScan(StartScanOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `StartScanResponse`
- **Error**: `ApiException<StartScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 401, 403, 409, 422, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartScanOperationRequest` | `src/AgentReadyDev/Requests/Scans/StartScanOperationRequest.cs` |
| `StartScanRequest` | `src/AgentReadyDev/Models/StartScanRequest.cs` |
| `StartScanResponse` | `src/AgentReadyDev/Models/StartScanResponse.cs` |
| `StartScanError` | `src/AgentReadyDev/Errors/StartScanError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

### X402Scan

- **Signature**: `X402Scan(X402ScanRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PaidScanResponse`
- **Error**: `ApiException<X402ScanError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 402, 502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `X402ScanRequest` | `src/AgentReadyDev/Requests/Scans/X402ScanRequest.cs` |
| `ApiX402ScanRequest` | `src/AgentReadyDev/Models/ApiX402ScanRequest.cs` |
| `PaidScanResponse` | `src/AgentReadyDev/Models/PaidScanResponse.cs` |
| `X402ScanError` | `src/AgentReadyDev/Errors/X402ScanError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

### X402ScanChallenge

- **Signature**: `X402ScanChallenge(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<X402ScanChallengeError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [402] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `X402ScanChallengeError` | `src/AgentReadyDev/Errors/X402ScanChallengeError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

