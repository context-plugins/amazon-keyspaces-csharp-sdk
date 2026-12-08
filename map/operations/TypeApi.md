<!-- Generated file — do not edit; regenerated with the SDK. -->

# TypeApi — operations

Accessor: `client.TypeApi` · Source: `src/AmazonKeyspaces/Api/TypeApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateType

- **Auth**: `options.Sigv4`
- **Signature**: `CreateType(CreateTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTypeOperationRequest` | `src/AmazonKeyspaces/Requests/TypeApi/CreateTypeOperationRequest.cs` |
| `XAmzTargetAmazonKeyspacesTypeApi` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetAmazonKeyspacesTypeApi.cs` |
| `CreateTypeError` | `src/AmazonKeyspaces/Errors/CreateTypeError.cs` |

### DeleteType

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteType(DeleteTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTypeOperationRequest` | `src/AmazonKeyspaces/Requests/TypeApi/DeleteTypeOperationRequest.cs` |
| `XAmzTargetDeleteType` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetDeleteType.cs` |
| `DeleteTypeError` | `src/AmazonKeyspaces/Errors/DeleteTypeError.cs` |

### GetType

- **Auth**: `options.Sigv4`
- **Signature**: `GetType(GetTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTypeOperationRequest` | `src/AmazonKeyspaces/Requests/TypeApi/GetTypeOperationRequest.cs` |
| `XAmzTargetGetType` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetGetType.cs` |
| `GetTypeError` | `src/AmazonKeyspaces/Errors/GetTypeError.cs` |

### ListTypes

- **Auth**: `options.Sigv4`
- **Signature**: `ListTypes(ListTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTypesOperationRequest` | `src/AmazonKeyspaces/Requests/TypeApi/ListTypesOperationRequest.cs` |
| `XAmzTargetListTypes` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetListTypes.cs` |
| `ListTypesError` | `src/AmazonKeyspaces/Errors/ListTypesError.cs` |

