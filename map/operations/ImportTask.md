<!-- Generated file — do not edit; regenerated with the SDK. -->

# ImportTask — operations

Accessor: `client.ImportTask` · Source: `src/AmazonCloudwatch/Api/ImportTask.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelImportTask

- **Auth**: `options.Sigv4`
- **Signature**: `CancelImportTask(CancelImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelImportTaskError>> CancelImportTaskAsResult(CancelImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelImportTaskOperationRequest` | `src/AmazonCloudwatch/Requests/ImportTask/CancelImportTaskOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchImportTaskApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchImportTaskApi.cs` |
| `CancelImportTaskError` | `src/AmazonCloudwatch/Errors/CancelImportTaskError.cs` |

### CreateImportTask

- **Auth**: `options.Sigv4`
- **Signature**: `CreateImportTask(CreateImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateImportTaskError>> CreateImportTaskAsResult(CreateImportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateImportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateImportTaskOperationRequest` | `src/AmazonCloudwatch/Requests/ImportTask/CreateImportTaskOperationRequest.cs` |
| `XAmzTargetCreateImportTask` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetCreateImportTask.cs` |
| `CreateImportTaskError` | `src/AmazonCloudwatch/Errors/CreateImportTaskError.cs` |

### DescribeImportTasks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImportTasks(DescribeImportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeImportTasksError>> DescribeImportTasksAsResult(DescribeImportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeImportTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeImportTasksOperationRequest` | `src/AmazonCloudwatch/Requests/ImportTask/DescribeImportTasksOperationRequest.cs` |
| `XAmzTargetDescribeImportTasks` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeImportTasks.cs` |
| `DescribeImportTasksError` | `src/AmazonCloudwatch/Errors/DescribeImportTasksError.cs` |

