<!-- Generated file — do not edit; regenerated with the SDK. -->

# LogStreamApi — operations

Accessor: `client.LogStreamApi` · Source: `src/AmazonCloudwatch/Api/LogStreamApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLogStream

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLogStream(CreateLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLogStreamError>> CreateLogStreamAsResult(CreateLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLogStreamOperationRequest` | `src/AmazonCloudwatch/Requests/LogStreamApi/CreateLogStreamOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchLogStreamApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchLogStreamApi.cs` |
| `CreateLogStreamError` | `src/AmazonCloudwatch/Errors/CreateLogStreamError.cs` |

### DeleteLogStream

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLogStream(DeleteLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLogStreamError>> DeleteLogStreamAsResult(DeleteLogStreamOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLogStreamOperationRequest` | `src/AmazonCloudwatch/Requests/LogStreamApi/DeleteLogStreamOperationRequest.cs` |
| `XAmzTargetDeleteLogStream` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteLogStream.cs` |
| `DeleteLogStreamError` | `src/AmazonCloudwatch/Errors/DeleteLogStreamError.cs` |

### DescribeLogStreams

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLogStreams(DescribeLogStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLogStreamsError>> DescribeLogStreamsAsResult(DescribeLogStreamsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLogStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLogStreamsOperationRequest` | `src/AmazonCloudwatch/Requests/LogStreamApi/DescribeLogStreamsOperationRequest.cs` |
| `XAmzTargetDescribeLogStreams` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeLogStreams.cs` |
| `DescribeLogStreamsError` | `src/AmazonCloudwatch/Errors/DescribeLogStreamsError.cs` |

