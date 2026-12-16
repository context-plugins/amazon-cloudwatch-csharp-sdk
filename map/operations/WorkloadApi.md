<!-- Generated file — do not edit; regenerated with the SDK. -->

# WorkloadApi — operations

Accessor: `client.WorkloadApi` · Source: `src/AmazonCloudwatch/Api/WorkloadApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddWorkload

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AddWorkload(AddWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddWorkloadError>> AddWorkloadAsResult(AddWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddWorkloadOperationRequest` | `src/AmazonCloudwatch/Requests/WorkloadApi/AddWorkloadOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchWorkloadApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchWorkloadApi.cs` |
| `AddWorkloadError` | `src/AmazonCloudwatch/Errors/AddWorkloadError.cs` |

### DescribeWorkload

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeWorkload(DescribeWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeWorkloadError>> DescribeWorkloadAsResult(DescribeWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeWorkloadOperationRequest` | `src/AmazonCloudwatch/Requests/WorkloadApi/DescribeWorkloadOperationRequest.cs` |
| `XAmzTargetDescribeWorkload` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeWorkload.cs` |
| `DescribeWorkloadError` | `src/AmazonCloudwatch/Errors/DescribeWorkloadError.cs` |

### ListWorkloads

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListWorkloads(ListWorkloadsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListWorkloadsError>> ListWorkloadsAsResult(ListWorkloadsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWorkloadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWorkloadsOperationRequest` | `src/AmazonCloudwatch/Requests/WorkloadApi/ListWorkloadsOperationRequest.cs` |
| `XAmzTargetListWorkloads` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListWorkloads.cs` |
| `ListWorkloadsError` | `src/AmazonCloudwatch/Errors/ListWorkloadsError.cs` |

### RemoveWorkload

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `RemoveWorkload(RemoveWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveWorkloadError>> RemoveWorkloadAsResult(RemoveWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveWorkloadOperationRequest` | `src/AmazonCloudwatch/Requests/WorkloadApi/RemoveWorkloadOperationRequest.cs` |
| `XAmzTargetRemoveWorkload` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetRemoveWorkload.cs` |
| `RemoveWorkloadError` | `src/AmazonCloudwatch/Errors/RemoveWorkloadError.cs` |

### UpdateWorkload

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateWorkload(UpdateWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateWorkloadError>> UpdateWorkloadAsResult(UpdateWorkloadOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateWorkloadOperationRequest` | `src/AmazonCloudwatch/Requests/WorkloadApi/UpdateWorkloadOperationRequest.cs` |
| `XAmzTargetUpdateWorkload` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateWorkload.cs` |
| `UpdateWorkloadError` | `src/AmazonCloudwatch/Errors/UpdateWorkloadError.cs` |

