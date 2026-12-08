<!-- Generated file — do not edit; regenerated with the SDK. -->

# Keyspaces — operations

Accessor: `client.Keyspaces` · Source: `src/AmazonKeyspaces/Api/Keyspaces.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateKeyspace

- **Auth**: `options.Sigv4`
- **Signature**: `CreateKeyspace(CreateKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateKeyspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateKeyspaceOperationRequest` | `src/AmazonKeyspaces/Requests/Keyspaces/CreateKeyspaceOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonKeyspaces/Models/Enums/XAmzTarget.cs` |
| `CreateKeyspaceError` | `src/AmazonKeyspaces/Errors/CreateKeyspaceError.cs` |

### DeleteKeyspace

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteKeyspace(DeleteKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteKeyspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteKeyspaceOperationRequest` | `src/AmazonKeyspaces/Requests/Keyspaces/DeleteKeyspaceOperationRequest.cs` |
| `XAmzTargetDeleteKeyspace` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetDeleteKeyspace.cs` |
| `DeleteKeyspaceError` | `src/AmazonKeyspaces/Errors/DeleteKeyspaceError.cs` |

### GetKeyspace

- **Auth**: `options.Sigv4`
- **Signature**: `GetKeyspace(GetKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetKeyspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetKeyspaceOperationRequest` | `src/AmazonKeyspaces/Requests/Keyspaces/GetKeyspaceOperationRequest.cs` |
| `XAmzTargetGetKeyspace` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetGetKeyspace.cs` |
| `GetKeyspaceError` | `src/AmazonKeyspaces/Errors/GetKeyspaceError.cs` |

### ListKeyspaces

- **Auth**: `options.Sigv4`
- **Signature**: `ListKeyspaces(ListKeyspacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListKeyspacesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListKeyspacesOperationRequest` | `src/AmazonKeyspaces/Requests/Keyspaces/ListKeyspacesOperationRequest.cs` |
| `XAmzTargetListKeyspaces` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetListKeyspaces.cs` |
| `ListKeyspacesError` | `src/AmazonKeyspaces/Errors/ListKeyspacesError.cs` |

### UpdateKeyspace

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateKeyspace(UpdateKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateKeyspaceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateKeyspaceOperationRequest` | `src/AmazonKeyspaces/Requests/Keyspaces/UpdateKeyspaceOperationRequest.cs` |
| `XAmzTargetUpdateKeyspace` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetUpdateKeyspace.cs` |
| `UpdateKeyspaceError` | `src/AmazonKeyspaces/Errors/UpdateKeyspaceError.cs` |

