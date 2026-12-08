<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tables — operations

Accessor: `client.Tables` · Source: `src/AmazonKeyspaces/Api/Tables.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateTable(CreateTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateTableOperationRequest` | `src/AmazonKeyspaces/Requests/Tables/CreateTableOperationRequest.cs` |
| `XAmzTargetAmazonKeyspacesTablesApi` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetAmazonKeyspacesTablesApi.cs` |
| `CreateTableError` | `src/AmazonKeyspaces/Errors/CreateTableError.cs` |

### DeleteTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTable(DeleteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTableOperationRequest` | `src/AmazonKeyspaces/Requests/Tables/DeleteTableOperationRequest.cs` |
| `XAmzTargetDeleteTable` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetDeleteTable.cs` |
| `DeleteTableError` | `src/AmazonKeyspaces/Errors/DeleteTableError.cs` |

### GetTable

- **Auth**: `options.Sigv4`
- **Signature**: `GetTable(GetTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTableOperationRequest` | `src/AmazonKeyspaces/Requests/Tables/GetTableOperationRequest.cs` |
| `XAmzTargetGetTable` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetGetTable.cs` |
| `GetTableError` | `src/AmazonKeyspaces/Errors/GetTableError.cs` |

### ListTables

- **Auth**: `options.Sigv4`
- **Signature**: `ListTables(ListTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTablesOperationRequest` | `src/AmazonKeyspaces/Requests/Tables/ListTablesOperationRequest.cs` |
| `XAmzTargetListTables` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetListTables.cs` |
| `ListTablesError` | `src/AmazonKeyspaces/Errors/ListTablesError.cs` |

### RestoreTable

- **Auth**: `options.Sigv4`
- **Signature**: `RestoreTable(RestoreTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RestoreTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RestoreTableOperationRequest` | `src/AmazonKeyspaces/Requests/Tables/RestoreTableOperationRequest.cs` |
| `XAmzTargetRestoreTable` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetRestoreTable.cs` |
| `RestoreTableError` | `src/AmazonKeyspaces/Errors/RestoreTableError.cs` |

### UpdateTable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateTable(UpdateTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateTableOperationRequest` | `src/AmazonKeyspaces/Requests/Tables/UpdateTableOperationRequest.cs` |
| `XAmzTargetUpdateTable` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetUpdateTable.cs` |
| `UpdateTableError` | `src/AmazonKeyspaces/Errors/UpdateTableError.cs` |

