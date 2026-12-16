<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeliverySourceApi — operations

Accessor: `client.DeliverySourceApi` · Source: `src/AmazonCloudwatch/Api/DeliverySourceApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDeliverySource

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeliverySource(DeleteDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeliverySourceError>> DeleteDeliverySourceAsResult(DeleteDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeliverySourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeliverySourceOperationRequest` | `src/AmazonCloudwatch/Requests/DeliverySourceApi/DeleteDeliverySourceOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchDeliverySourceApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDeliverySourceApi.cs` |
| `DeleteDeliverySourceError` | `src/AmazonCloudwatch/Errors/DeleteDeliverySourceError.cs` |

### DescribeDeliverySources

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDeliverySources(DescribeDeliverySourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDeliverySourcesError>> DescribeDeliverySourcesAsResult(DescribeDeliverySourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDeliverySourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDeliverySourcesOperationRequest` | `src/AmazonCloudwatch/Requests/DeliverySourceApi/DescribeDeliverySourcesOperationRequest.cs` |
| `XAmzTargetDescribeDeliverySources` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeDeliverySources.cs` |
| `DescribeDeliverySourcesError` | `src/AmazonCloudwatch/Errors/DescribeDeliverySourcesError.cs` |

### GetDeliverySource

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeliverySource(GetDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeliverySourceError>> GetDeliverySourceAsResult(GetDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeliverySourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeliverySourceOperationRequest` | `src/AmazonCloudwatch/Requests/DeliverySourceApi/GetDeliverySourceOperationRequest.cs` |
| `XAmzTargetGetDeliverySource` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDeliverySource.cs` |
| `GetDeliverySourceError` | `src/AmazonCloudwatch/Errors/GetDeliverySourceError.cs` |

### PutDeliverySource

- **Auth**: `options.Sigv4`
- **Signature**: `PutDeliverySource(PutDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDeliverySourceError>> PutDeliverySourceAsResult(PutDeliverySourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDeliverySourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDeliverySourceOperationRequest` | `src/AmazonCloudwatch/Requests/DeliverySourceApi/PutDeliverySourceOperationRequest.cs` |
| `XAmzTargetPutDeliverySource` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDeliverySource.cs` |
| `PutDeliverySourceError` | `src/AmazonCloudwatch/Errors/PutDeliverySourceError.cs` |

