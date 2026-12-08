<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonKeyspaces/Api/Operations.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRecords

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetRecords(GetRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRecordsRequest` | `src/AmazonKeyspaces/Requests/Operations/GetRecordsRequest.cs` |
| `XAmzTargetGetRecords` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetGetRecords.cs` |
| `GetRecordsError` | `src/AmazonKeyspaces/Errors/GetRecordsError.cs` |

### GetShardIterator

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetShardIterator(GetShardIteratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetShardIteratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetShardIteratorRequest` | `src/AmazonKeyspaces/Requests/Operations/GetShardIteratorRequest.cs` |
| `XAmzTargetGetShardIterator` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetGetShardIterator.cs` |
| `GetShardIteratorError` | `src/AmazonKeyspaces/Errors/GetShardIteratorError.cs` |

### GetStream

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetStream(GetStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStreamRequest` | `src/AmazonKeyspaces/Requests/Operations/GetStreamRequest.cs` |
| `XAmzTargetGetStream` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetGetStream.cs` |
| `GetStreamError` | `src/AmazonKeyspaces/Errors/GetStreamError.cs` |

### GetTableAutoScalingSettings

- **Auth**: `options.Sigv4`
- **Signature**: `GetTableAutoScalingSettings(GetTableAutoScalingSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTableAutoScalingSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTableAutoScalingSettingsOperationRequest` | `src/AmazonKeyspaces/Requests/Operations/GetTableAutoScalingSettingsOperationRequest.cs` |
| `XAmzTargetAmazonKeyspacesOperationsApi` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetAmazonKeyspacesOperationsApi.cs` |
| `GetTableAutoScalingSettingsError` | `src/AmazonKeyspaces/Errors/GetTableAutoScalingSettingsError.cs` |

### ListStreams

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListStreamsRequest` | `src/AmazonKeyspaces/Requests/Operations/ListStreamsRequest.cs` |
| `XAmzTargetListStreams` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetListStreams.cs` |
| `ListStreamsError` | `src/AmazonKeyspaces/Errors/ListStreamsError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonKeyspaces/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonKeyspaces/Errors/ListTagsForResourceError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonKeyspaces/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonKeyspaces/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 402, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonKeyspaces/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonKeyspaces/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonKeyspaces/Errors/UntagResourceError.cs` |

