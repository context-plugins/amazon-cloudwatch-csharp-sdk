<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetricFilterApi — operations

Accessor: `client.MetricFilterApi` · Source: `src/AmazonCloudwatch/Api/MetricFilterApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteMetricFilter

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMetricFilter(DeleteMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteMetricFilterError>> DeleteMetricFilterAsResult(DeleteMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMetricFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMetricFilterOperationRequest` | `src/AmazonCloudwatch/Requests/MetricFilterApi/DeleteMetricFilterOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchMetricFilterApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchMetricFilterApi.cs` |
| `DeleteMetricFilterError` | `src/AmazonCloudwatch/Errors/DeleteMetricFilterError.cs` |

### DescribeMetricFilters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeMetricFilters(DescribeMetricFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeMetricFiltersError>> DescribeMetricFiltersAsResult(DescribeMetricFiltersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeMetricFiltersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeMetricFiltersOperationRequest` | `src/AmazonCloudwatch/Requests/MetricFilterApi/DescribeMetricFiltersOperationRequest.cs` |
| `XAmzTargetDescribeMetricFilters` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeMetricFilters.cs` |
| `DescribeMetricFiltersError` | `src/AmazonCloudwatch/Errors/DescribeMetricFiltersError.cs` |

### PutMetricFilter

- **Auth**: `options.Sigv4`
- **Signature**: `PutMetricFilter(PutMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutMetricFilterError>> PutMetricFilterAsResult(PutMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetricFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetricFilterOperationRequest` | `src/AmazonCloudwatch/Requests/MetricFilterApi/PutMetricFilterOperationRequest.cs` |
| `XAmzTargetPutMetricFilter` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutMetricFilter.cs` |
| `PutMetricFilterError` | `src/AmazonCloudwatch/Errors/PutMetricFilterError.cs` |

### TestMetricFilter

- **Auth**: `options.Sigv4`
- **Signature**: `TestMetricFilter(TestMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TestMetricFilterError>> TestMetricFilterAsResult(TestMetricFilterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestMetricFilterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestMetricFilterOperationRequest` | `src/AmazonCloudwatch/Requests/MetricFilterApi/TestMetricFilterOperationRequest.cs` |
| `XAmzTargetTestMetricFilter` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetTestMetricFilter.cs` |
| `TestMetricFilterError` | `src/AmazonCloudwatch/Errors/TestMetricFilterError.cs` |

