<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionFilterApi — operations

Accessor: `client.SubscriptionFilterApi` · Source: `src/AmazonCloudwatch/Api/SubscriptionFilterApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSubscriptionFilter

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSubscriptionFilter(DeleteSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSubscriptionFilterError>> DeleteSubscriptionFilterAsResult(DeleteSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSubscriptionFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSubscriptionFilterOperationRequest` | `src/AmazonCloudwatch/Requests/SubscriptionFilterApi/DeleteSubscriptionFilterOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchSubscriptionFilterApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchSubscriptionFilterApi.cs` |
| `DeleteSubscriptionFilterError` | `src/AmazonCloudwatch/Errors/DeleteSubscriptionFilterError.cs` |

### DescribeSubscriptionFilters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSubscriptionFilters(DescribeSubscriptionFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeSubscriptionFiltersError>> DescribeSubscriptionFiltersAsResult(DescribeSubscriptionFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSubscriptionFiltersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSubscriptionFiltersOperationRequest` | `src/AmazonCloudwatch/Requests/SubscriptionFilterApi/DescribeSubscriptionFiltersOperationRequest.cs` |
| `XAmzTargetDescribeSubscriptionFilters` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeSubscriptionFilters.cs` |
| `DescribeSubscriptionFiltersError` | `src/AmazonCloudwatch/Errors/DescribeSubscriptionFiltersError.cs` |

### PutSubscriptionFilter

- **Auth**: `options.Sigv4`
- **Signature**: `PutSubscriptionFilter(PutSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutSubscriptionFilterError>> PutSubscriptionFilterAsResult(PutSubscriptionFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutSubscriptionFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutSubscriptionFilterOperationRequest` | `src/AmazonCloudwatch/Requests/SubscriptionFilterApi/PutSubscriptionFilterOperationRequest.cs` |
| `XAmzTargetPutSubscriptionFilter` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutSubscriptionFilter.cs` |
| `PutSubscriptionFilterError` | `src/AmazonCloudwatch/Errors/PutSubscriptionFilterError.cs` |

