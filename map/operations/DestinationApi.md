<!-- Generated file — do not edit; regenerated with the SDK. -->

# DestinationApi — operations

Accessor: `client.DestinationApi` · Source: `src/AmazonCloudwatch/Api/DestinationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDestination(DeleteDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDestinationError>> DeleteDestinationAsResult(DeleteDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDestinationOperationRequest` | `src/AmazonCloudwatch/Requests/DestinationApi/DeleteDestinationOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchDestinationApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDestinationApi.cs` |
| `DeleteDestinationError` | `src/AmazonCloudwatch/Errors/DeleteDestinationError.cs` |

### DescribeDestinations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDestinations(DescribeDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDestinationsError>> DescribeDestinationsAsResult(DescribeDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDestinationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDestinationsOperationRequest` | `src/AmazonCloudwatch/Requests/DestinationApi/DescribeDestinationsOperationRequest.cs` |
| `XAmzTargetDescribeDestinations` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeDestinations.cs` |
| `DescribeDestinationsError` | `src/AmazonCloudwatch/Errors/DescribeDestinationsError.cs` |

### PutDestination

- **Auth**: `options.Sigv4`
- **Signature**: `PutDestination(PutDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDestinationError>> PutDestinationAsResult(PutDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDestinationOperationRequest` | `src/AmazonCloudwatch/Requests/DestinationApi/PutDestinationOperationRequest.cs` |
| `XAmzTargetPutDestination` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDestination.cs` |
| `PutDestinationError` | `src/AmazonCloudwatch/Errors/PutDestinationError.cs` |

