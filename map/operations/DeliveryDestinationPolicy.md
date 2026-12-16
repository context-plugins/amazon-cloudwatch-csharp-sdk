<!-- Generated file — do not edit; regenerated with the SDK. -->

# DeliveryDestinationPolicy — operations

Accessor: `client.DeliveryDestinationPolicy` · Source: `src/AmazonCloudwatch/Api/DeliveryDestinationPolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDeliveryDestinationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDeliveryDestinationPolicy(DeleteDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDeliveryDestinationPolicyError>> DeleteDeliveryDestinationPolicyAsResult(DeleteDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDeliveryDestinationPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDeliveryDestinationPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationPolicy/DeleteDeliveryDestinationPolicyOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDeliveryDestinationPolicyApi.cs` |
| `DeleteDeliveryDestinationPolicyError` | `src/AmazonCloudwatch/Errors/DeleteDeliveryDestinationPolicyError.cs` |

### GetDeliveryDestinationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetDeliveryDestinationPolicy(GetDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDeliveryDestinationPolicyError>> GetDeliveryDestinationPolicyAsResult(GetDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDeliveryDestinationPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDeliveryDestinationPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationPolicy/GetDeliveryDestinationPolicyOperationRequest.cs` |
| `XAmzTargetGetDeliveryDestinationPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDeliveryDestinationPolicy.cs` |
| `GetDeliveryDestinationPolicyError` | `src/AmazonCloudwatch/Errors/GetDeliveryDestinationPolicyError.cs` |

### PutDeliveryDestinationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutDeliveryDestinationPolicy(PutDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDeliveryDestinationPolicyError>> PutDeliveryDestinationPolicyAsResult(PutDeliveryDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDeliveryDestinationPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDeliveryDestinationPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/DeliveryDestinationPolicy/PutDeliveryDestinationPolicyOperationRequest.cs` |
| `XAmzTargetPutDeliveryDestinationPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDeliveryDestinationPolicy.cs` |
| `PutDeliveryDestinationPolicyError` | `src/AmazonCloudwatch/Errors/PutDeliveryDestinationPolicyError.cs` |

