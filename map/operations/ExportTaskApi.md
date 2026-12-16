<!-- Generated file — do not edit; regenerated with the SDK. -->

# ExportTaskApi — operations

Accessor: `client.ExportTaskApi` · Source: `src/AmazonCloudwatch/Api/ExportTaskApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelExportTask

- **Auth**: `options.Sigv4`
- **Signature**: `CancelExportTask(CancelExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CancelExportTaskError>> CancelExportTaskAsResult(CancelExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelExportTaskOperationRequest` | `src/AmazonCloudwatch/Requests/ExportTaskApi/CancelExportTaskOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchExportTaskApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchExportTaskApi.cs` |
| `CancelExportTaskError` | `src/AmazonCloudwatch/Errors/CancelExportTaskError.cs` |

### CreateExportTask

- **Auth**: `options.Sigv4`
- **Signature**: `CreateExportTask(CreateExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateExportTaskError>> CreateExportTaskAsResult(CreateExportTaskOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateExportTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateExportTaskOperationRequest` | `src/AmazonCloudwatch/Requests/ExportTaskApi/CreateExportTaskOperationRequest.cs` |
| `XAmzTargetCreateExportTask` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetCreateExportTask.cs` |
| `CreateExportTaskError` | `src/AmazonCloudwatch/Errors/CreateExportTaskError.cs` |

### DescribeExportTasks

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExportTasks(DescribeExportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeExportTasksError>> DescribeExportTasksAsResult(DescribeExportTasksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeExportTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExportTasksOperationRequest` | `src/AmazonCloudwatch/Requests/ExportTaskApi/DescribeExportTasksOperationRequest.cs` |
| `XAmzTargetDescribeExportTasks` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeExportTasks.cs` |
| `DescribeExportTasksError` | `src/AmazonCloudwatch/Errors/DescribeExportTasksError.cs` |

