<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeliveryApi — operations

Accessor: `client.DeliveryApi` · Source: `src/AmazonCloudwatch/Api/DeliveryApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDelivery

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDelivery(CreateDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateDeliveryError>> CreateDeliveryAsResult(CreateDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateDeliveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDeliveryOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryApi/CreateDeliveryOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchDeliveryApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDeliveryApi.cs` |
| `CreateDeliveryError` | `src/AmazonCloudwatch/Errors/CreateDeliveryError.cs` |

### DeleteDelivery

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDelivery(DeleteDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeliveryError>> DeleteDeliveryAsResult(DeleteDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeliveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeliveryOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryApi/DeleteDeliveryOperationRequest.cs` |
| `XAmzTargetDeleteDelivery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteDelivery.cs` |
| `DeleteDeliveryError` | `src/AmazonCloudwatch/Errors/DeleteDeliveryError.cs` |

### DescribeDeliveries

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDeliveries(DescribeDeliveriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeDeliveriesError>> DescribeDeliveriesAsResult(DescribeDeliveriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeDeliveriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDeliveriesOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryApi/DescribeDeliveriesOperationRequest.cs` |
| `XAmzTargetDescribeDeliveries` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeDeliveries.cs` |
| `DescribeDeliveriesError` | `src/AmazonCloudwatch/Errors/DescribeDeliveriesError.cs` |

### GetDelivery

- **Auth**: `options.Sigv4`
- **Signature**: `GetDelivery(GetDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeliveryError>> GetDeliveryAsResult(GetDeliveryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeliveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeliveryOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryApi/GetDeliveryOperationRequest.cs` |
| `XAmzTargetGetDelivery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDelivery.cs` |
| `GetDeliveryError` | `src/AmazonCloudwatch/Errors/GetDeliveryError.cs` |

