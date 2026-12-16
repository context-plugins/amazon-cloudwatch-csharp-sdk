<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeliveryDestinationApi — operations

Accessor: `client.DeliveryDestinationApi` · Source: `src/AmazonCloudwatch/Api/DeliveryDestinationApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDeliveryDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeliveryDestination(DeleteDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeliveryDestinationError>> DeleteDeliveryDestinationAsResult(DeleteDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeliveryDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeliveryDestinationOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationApi/DeleteDeliveryDestinationOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchDeliveryDestinationApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDeliveryDestinationApi.cs` |
| `DeleteDeliveryDestinationError` | `src/AmazonCloudwatch/Errors/DeleteDeliveryDestinationError.cs` |

### DescribeDeliveryDestinations

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDeliveryDestinations(DescribeDeliveryDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDeliveryDestinationsError>> DescribeDeliveryDestinationsAsResult(DescribeDeliveryDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDeliveryDestinationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDeliveryDestinationsOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationApi/DescribeDeliveryDestinationsOperationRequest.cs` |
| `XAmzTargetDescribeDeliveryDestinations` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeDeliveryDestinations.cs` |
| `DescribeDeliveryDestinationsError` | `src/AmazonCloudwatch/Errors/DescribeDeliveryDestinationsError.cs` |

### GetDeliveryDestination

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeliveryDestination(GetDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeliveryDestinationError>> GetDeliveryDestinationAsResult(GetDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeliveryDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeliveryDestinationOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationApi/GetDeliveryDestinationOperationRequest.cs` |
| `XAmzTargetGetDeliveryDestination` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDeliveryDestination.cs` |
| `GetDeliveryDestinationError` | `src/AmazonCloudwatch/Errors/GetDeliveryDestinationError.cs` |

### PutDeliveryDestination

- **Auth**: `options.Sigv4`
- **Signature**: `PutDeliveryDestination(PutDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDeliveryDestinationError>> PutDeliveryDestinationAsResult(PutDeliveryDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDeliveryDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDeliveryDestinationOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationApi/PutDeliveryDestinationOperationRequest.cs` |
| `XAmzTargetPutDeliveryDestination` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDeliveryDestination.cs` |
| `PutDeliveryDestinationError` | `src/AmazonCloudwatch/Errors/PutDeliveryDestinationError.cs` |

