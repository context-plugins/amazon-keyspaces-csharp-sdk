# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonKeyspacesClient](src/AmazonKeyspaces/AmazonKeyspacesClient.cs)

## Keyspaces

> Source: [Keyspaces](src/AmazonKeyspaces/Api/Keyspaces.cs)

<details>
<summary><code>Task CreateKeyspace(CreateKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateKeyspace operation adds a new keyspace to your account. In an Amazon Web Services account, keyspace names must be unique within each Region. CreateKeyspace is an asynchronous operation. You can monitor the creation status of the new keyspace by using the GetKeyspace operation. For more information, see Create a keyspace in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Keyspaces.CreateKeyspace(new CreateKeyspaceOperationRequest
    {
        XAmzTarget = XAmzTarget.KeyspacesServiceCreateKeyspace,
    });
}
catch (ApiException<CreateKeyspaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateKeyspaceOperationRequest](src/AmazonKeyspaces/Requests/Keyspaces/CreateKeyspaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[CreateKeyspaceError](src/AmazonKeyspaces/Errors/CreateKeyspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteKeyspace(DeleteKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DeleteKeyspace operation deletes a keyspace and all of its tables.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Keyspaces.DeleteKeyspace(new DeleteKeyspaceOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteKeyspace.KeyspacesServiceDeleteKeyspace,
    });
}
catch (ApiException<DeleteKeyspaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteKeyspaceOperationRequest](src/AmazonKeyspaces/Requests/Keyspaces/DeleteKeyspaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[DeleteKeyspaceError](src/AmazonKeyspaces/Errors/DeleteKeyspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetKeyspace(GetKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the name of the specified keyspace, the Amazon Resource Name (ARN), the replication strategy, the Amazon Web Services Regions of a multi-Region keyspace, and the status of newly added Regions after an UpdateKeyspace operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Keyspaces.GetKeyspace(new GetKeyspaceOperationRequest
    {
        XAmzTarget = XAmzTargetGetKeyspace.KeyspacesServiceGetKeyspace,
    });
}
catch (ApiException<GetKeyspaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetKeyspaceOperationRequest](src/AmazonKeyspaces/Requests/Keyspaces/GetKeyspaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetKeyspaceError](src/AmazonKeyspaces/Errors/GetKeyspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListKeyspaces(ListKeyspacesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The ListKeyspaces operation returns a list of keyspaces.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Keyspaces.ListKeyspaces(new ListKeyspacesOperationRequest
    {
        XAmzTarget = XAmzTargetListKeyspaces.KeyspacesServiceListKeyspaces,
    });
}
catch (ApiException<ListKeyspacesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListKeyspacesOperationRequest](src/AmazonKeyspaces/Requests/Keyspaces/ListKeyspacesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[ListKeyspacesError](src/AmazonKeyspaces/Errors/ListKeyspacesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateKeyspace(UpdateKeyspaceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds a new Amazon Web Services Region to the keyspace. You can add a new Region to a keyspace that is either a single or a multi-Region keyspace. Amazon Keyspaces is going to replicate all tables in the keyspace to the new Region. To successfully replicate all tables to the new Region, they must use client-side timestamps for conflict resolution. To enable client-side timestamps, specify clientSideTimestamps.status = enabled when invoking the API. For more information about client-side timestamps, see Client-side timestamps in Amazon Keyspaces in the Amazon Keyspaces Developer Guide. To add a Region to a keyspace using the UpdateKeyspace API, the IAM principal needs permissions for the following IAM actions: cassandra:Alter cassandra:AlterMultiRegionResource cassandra:Create cassandra:CreateMultiRegionResource cassandra:Select cassandra:SelectMultiRegionResource cassandra:Modify cassandra:ModifyMultiRegionResource If the keyspace contains a table that is configured in provisioned mode with auto scaling enabled, the following additional IAM actions need to be allowed. application-autoscaling:RegisterScalableTarget application-autoscaling:DeregisterScalableTarget application-autoscal

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Keyspaces.UpdateKeyspace(new UpdateKeyspaceOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateKeyspace.KeyspacesServiceUpdateKeyspace,
    });
}
catch (ApiException<UpdateKeyspaceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateKeyspaceOperationRequest](src/AmazonKeyspaces/Requests/Keyspaces/UpdateKeyspaceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[UpdateKeyspaceError](src/AmazonKeyspaces/Errors/UpdateKeyspaceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonKeyspaces/Api/Operations.cs)

<details>
<summary><code>Task GetRecords(GetRecordsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves data records from a specified shard in an Amazon Keyspaces data stream. This operation returns a collection of data records from the shard, including the primary key columns and information about modifications made to the captured table data. Each record represents a single data modification in the Amazon Keyspaces table and includes metadata about when the change occurred.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetRecords(new GetRecordsRequest
    {
        XAmzTarget = XAmzTargetGetRecords.KeyspacesStreamsGetRecords,
    });
}
catch (ApiException<GetRecordsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetRecordsRequest](src/AmazonKeyspaces/Requests/Operations/GetRecordsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetRecordsError](src/AmazonKeyspaces/Errors/GetRecordsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetShardIterator(GetShardIteratorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a shard iterator that serves as a bookmark for reading data from a specific position in an Amazon Keyspaces data stream's shard. The shard iterator specifies the shard position from which to start reading data records sequentially. You can specify whether to begin reading at the latest record, the oldest record, or at a particular sequence number within the shard.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetShardIterator(new GetShardIteratorRequest
    {
        XAmzTarget = XAmzTargetGetShardIterator.KeyspacesStreamsGetShardIterator,
    });
}
catch (ApiException<GetShardIteratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetShardIteratorRequest](src/AmazonKeyspaces/Requests/Operations/GetShardIteratorRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetShardIteratorError](src/AmazonKeyspaces/Errors/GetShardIteratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetStream(GetStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns detailed information about a specific data capture stream for an Amazon Keyspaces table. The information includes the stream's Amazon Resource Name (ARN), creation time, current status, retention period, shard composition, and associated table details. This operation helps you monitor and manage the configuration of your Amazon Keyspaces data streams.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetStream(new GetStreamRequest
    {
        XAmzTarget = XAmzTargetGetStream.KeyspacesStreamsGetStream,
    });
}
catch (ApiException<GetStreamError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetStreamRequest](src/AmazonKeyspaces/Requests/Operations/GetStreamRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetStreamError](src/AmazonKeyspaces/Errors/GetStreamError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTableAutoScalingSettings(GetTableAutoScalingSettingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns auto scaling related settings of the specified table in JSON format. If the table is a multi-Region table, the Amazon Web Services Region specific auto scaling settings of the table are included. Amazon Keyspaces auto scaling helps you provision throughput capacity for variable workloads efficiently by increasing and decreasing your table's read and write capacity automatically in response to application traffic. For more information, see Managing throughput capacity automatically with Amazon Keyspaces auto scaling in the Amazon Keyspaces Developer Guide. GetTableAutoScalingSettings can't be used as an action in an IAM policy. To define permissions for GetTableAutoScalingSettings, you must allow the following two actions in the IAM policy statement's Action element: application-autoscaling:DescribeScalableTargets application-autoscaling:DescribeScalingPolicies

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.GetTableAutoScalingSettings(new GetTableAutoScalingSettingsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonKeyspacesOperationsApi.KeyspacesServiceGetTableAutoScalingSettings,
    });
}
catch (ApiException<GetTableAutoScalingSettingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTableAutoScalingSettingsOperationRequest](src/AmazonKeyspaces/Requests/Operations/GetTableAutoScalingSettingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetTableAutoScalingSettingsError](src/AmazonKeyspaces/Errors/GetTableAutoScalingSettingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListStreams(ListStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all data capture streams associated with your Amazon Keyspaces account or for a specific keyspace or table. The response includes information such as stream ARNs, table associations, creation timestamps, and current status. This operation helps you discover and manage all active data streams in your Amazon Keyspaces environment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListStreams(new ListStreamsRequest
    {
        XAmzTarget = XAmzTargetListStreams.KeyspacesStreamsListStreams,
    });
}
catch (ApiException<ListStreamsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListStreamsRequest](src/AmazonKeyspaces/Requests/Operations/ListStreamsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[ListStreamsError](src/AmazonKeyspaces/Errors/ListStreamsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of all tags associated with the specified Amazon Keyspaces resource. To read keyspace metadata using ListTagsForResource, the IAM principal needs Select action permissions for the specified resource and the system keyspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.KeyspacesServiceListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonKeyspaces/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonKeyspaces/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associates a set of tags with a Amazon Keyspaces resource. You can then activate these user-defined tags so that they appear on the Cost Management Console for cost allocation tracking. For more information, see Adding tags and labels to Amazon Keyspaces resources in the Amazon Keyspaces Developer Guide. For IAM policy examples that show how to control access to Amazon Keyspaces resources based on tags, see Amazon Keyspaces resource access based on tags in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.KeyspacesServiceTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonKeyspaces/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonKeyspaces/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the association of tags from a Amazon Keyspaces resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.KeyspacesServiceUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonKeyspaces/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonKeyspaces/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tables

> Source: [Tables](src/AmazonKeyspaces/Api/Tables.cs)

<details>
<summary><code>Task CreateTable(CreateTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateTable operation adds a new table to the specified keyspace. Within a keyspace, table names must be unique. CreateTable is an asynchronous operation. When the request is received, the status of the table is set to CREATING. You can monitor the creation status of the new table by using the GetTable operation, which returns the current status of the table. You can start using a table when the status is ACTIVE. For more information, see Create a table in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.CreateTable(new CreateTableOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonKeyspacesTablesApi.KeyspacesServiceCreateTable,
    });
}
catch (ApiException<CreateTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTableOperationRequest](src/AmazonKeyspaces/Requests/Tables/CreateTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[CreateTableError](src/AmazonKeyspaces/Errors/CreateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteTable(DeleteTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DeleteTable operation deletes a table and all of its data. After a DeleteTable request is received, the specified table is in the DELETING state until Amazon Keyspaces completes the deletion. If the table is in the ACTIVE state, you can delete it. If a table is either in the CREATING or UPDATING states, then Amazon Keyspaces returns a ResourceInUseException. If the specified table does not exist, Amazon Keyspaces returns a ResourceNotFoundException. If the table is already in the DELETING state, no error is returned.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.DeleteTable(new DeleteTableOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteTable.KeyspacesServiceDeleteTable,
    });
}
catch (ApiException<DeleteTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTableOperationRequest](src/AmazonKeyspaces/Requests/Tables/DeleteTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[DeleteTableError](src/AmazonKeyspaces/Errors/DeleteTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetTable(GetTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the table, including the table's name and current status, the keyspace name, configuration settings, and metadata. To read table metadata using GetTable, the IAM principal needs Select action permissions for the table and the system keyspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.GetTable(new GetTableOperationRequest
    {
        XAmzTarget = XAmzTargetGetTable.KeyspacesServiceGetTable,
    });
}
catch (ApiException<GetTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTableOperationRequest](src/AmazonKeyspaces/Requests/Tables/GetTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetTableError](src/AmazonKeyspaces/Errors/GetTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTables(ListTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The ListTables operation returns a list of tables for a specified keyspace. To read keyspace metadata using ListTables, the IAM principal needs Select action permissions for the system keyspace.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.ListTables(new ListTablesOperationRequest
    {
        XAmzTarget = XAmzTargetListTables.KeyspacesServiceListTables,
    });
}
catch (ApiException<ListTablesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTablesOperationRequest](src/AmazonKeyspaces/Requests/Tables/ListTablesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[ListTablesError](src/AmazonKeyspaces/Errors/ListTablesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RestoreTable(RestoreTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Restores the table to the specified point in time within the earliest_restorable_timestamp and the current time. For more information about restore points, see Time window for PITR continuous backups in the Amazon Keyspaces Developer Guide. Any number of users can execute up to 4 concurrent restores (any type of restore) in a given account. When you restore using point in time recovery, Amazon Keyspaces restores your source table's schema and data to the state based on the selected timestamp (day:hour:minute:second) to a new table. The Time to Live (TTL) settings are also restored to the state based on the selected timestamp. In addition to the table's schema, data, and TTL settings, RestoreTable restores the capacity mode, auto scaling settings, encryption settings, and point-in-time recovery settings from the source table. Unlike the table's schema data and TTL settings, which are restored based on the selected timestamp, these settings are always restored based on the table's settings as of the current time or when the table was deleted. You can also overwrite these settings during restore: Read/write capacity mode Provisioned throughput capacity units Auto scaling settings Poin

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.RestoreTable(new RestoreTableOperationRequest
    {
        XAmzTarget = XAmzTargetRestoreTable.KeyspacesServiceRestoreTable,
    });
}
catch (ApiException<RestoreTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RestoreTableOperationRequest](src/AmazonKeyspaces/Requests/Tables/RestoreTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[RestoreTableError](src/AmazonKeyspaces/Errors/RestoreTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateTable(UpdateTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds new columns to the table or updates one of the table's settings, for example capacity mode, auto scaling, encryption, point-in-time recovery, or ttl settings. Note that you can only update one specific table setting per update operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Tables.UpdateTable(new UpdateTableOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateTable.KeyspacesServiceUpdateTable,
    });
}
catch (ApiException<UpdateTableError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateTableOperationRequest](src/AmazonKeyspaces/Requests/Tables/UpdateTableOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[UpdateTableError](src/AmazonKeyspaces/Errors/UpdateTableError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TypeApi

> Source: [TypeApi](src/AmazonKeyspaces/Api/TypeApi.cs)

<details>
<summary><code>Task CreateType(CreateTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The CreateType operation creates a new user-defined type in the specified keyspace. To configure the required permissions, see Permissions to create a UDT in the Amazon Keyspaces Developer Guide. For more information, see User-defined types (UDTs) in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.CreateType(new CreateTypeOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonKeyspacesTypeApi.KeyspacesServiceCreateType,
    });
}
catch (ApiException<CreateTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateTypeOperationRequest](src/AmazonKeyspaces/Requests/TypeApi/CreateTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[CreateTypeError](src/AmazonKeyspaces/Errors/CreateTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteType(DeleteTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The DeleteType operation deletes a user-defined type (UDT). You can only delete a type that is not used in a table or another UDT. To configure the required permissions, see Permissions to delete a UDT in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.DeleteType(new DeleteTypeOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteType.KeyspacesServiceDeleteType,
    });
}
catch (ApiException<DeleteTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteTypeOperationRequest](src/AmazonKeyspaces/Requests/TypeApi/DeleteTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[DeleteTypeError](src/AmazonKeyspaces/Errors/DeleteTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetType(GetTypeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The GetType operation returns information about the type, for example the field definitions, the timestamp when the type was last modified, the level of nesting, the status, and details about if the type is used in other types and tables. To read keyspace metadata using GetType, the IAM principal needs Select action permissions for the system keyspace. To configure the required permissions, see Permissions to view a UDT in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.GetType(new GetTypeOperationRequest
    {
        XAmzTarget = XAmzTargetGetType.KeyspacesServiceGetType,
    });
}
catch (ApiException<GetTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetTypeOperationRequest](src/AmazonKeyspaces/Requests/TypeApi/GetTypeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[GetTypeError](src/AmazonKeyspaces/Errors/GetTypeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTypes(ListTypesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The ListTypes operation returns a list of types for a specified keyspace. To read keyspace metadata using ListTypes, the IAM principal needs Select action permissions for the system keyspace. To configure the required permissions, see Permissions to view a UDT in the Amazon Keyspaces Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TypeApi.ListTypes(new ListTypesOperationRequest
    {
        XAmzTarget = XAmzTargetListTypes.KeyspacesServiceListTypes,
    });
}
catch (ApiException<ListTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTypesOperationRequest](src/AmazonKeyspaces/Requests/TypeApi/ListTypesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonKeyspaces/Core/Exceptions/ApiException.cs)&lt;[ListTypesError](src/AmazonKeyspaces/Errors/ListTypesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

