<!-- Generated file — do not edit; regenerated with the SDK. -->

# NlWeb — operations

Accessor: `client.NlWeb` · Source: `src/AgentReadyDev/Api/NlWeb.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AskGet

- **Signature**: `AskGet(AskGetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Query`
- **Query params (wire ← C#)**: `query` ← `Query`, `mode` ← `Mode`, `itemType` ← `ItemType`, `stream` ← `Stream`
- **Returns**: `AskResponseAskGet`
- **Error**: `ApiException<AskGetError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500, 503] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AskGetRequest` | `src/AgentReadyDev/Requests/NlWeb/AskGetRequest.cs` |
| `Mode` | `src/AgentReadyDev/Models/Enums/Mode.cs` |
| `ItemTypeAskGet` | `src/AgentReadyDev/Models/Enums/ItemTypeAskGet.cs` |
| `Stream` | `src/AgentReadyDev/Models/Enums/Stream.cs` |
| `AskResponseAskGet` | `src/AgentReadyDev/Models/AnyOf/AskResponseAskGet.cs` |
| `AskGetError` | `src/AgentReadyDev/Errors/AskGetError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

### AskPost

- **Signature**: `AskPost(AskPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AskResponseAskGet`
- **Error**: `ApiException<AskPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetError([NotNullWhen(true)] out Error? value)` [400, 429, 500, 503] · `TryGetAskResponseAskGet([NotNullWhen(true)] out AskResponseAskGet? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AskPostRequest` | `src/AgentReadyDev/Requests/NlWeb/AskPostRequest.cs` |
| `AskRequest` | `src/AgentReadyDev/Models/AskRequest.cs` |
| `AskResponseAskGet` | `src/AgentReadyDev/Models/AnyOf/AskResponseAskGet.cs` |
| `AskPostError` | `src/AgentReadyDev/Errors/AskPostError.cs` |
| `Error` | `src/AgentReadyDev/Models/Error.cs` |

