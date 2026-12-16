<!-- Generated file — do not edit; regenerated with the SDK. -->

# LogAnomalyDetector — operations

Accessor: `client.LogAnomalyDetector` · Source: `src/AmazonCloudwatch/Api/LogAnomalyDetector.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLogAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLogAnomalyDetector(CreateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLogAnomalyDetectorError>> CreateLogAnomalyDetectorAsResult(CreateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLogAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLogAnomalyDetectorOperationRequest` | `src/AmazonCloudwatch/Requests/LogAnomalyDetector/CreateLogAnomalyDetectorOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchLogAnomalyDetectorApi.cs` |
| `CreateLogAnomalyDetectorError` | `src/AmazonCloudwatch/Errors/CreateLogAnomalyDetectorError.cs` |

### DeleteLogAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLogAnomalyDetector(DeleteLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLogAnomalyDetectorError>> DeleteLogAnomalyDetectorAsResult(DeleteLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLogAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLogAnomalyDetectorOperationRequest` | `src/AmazonCloudwatch/Requests/LogAnomalyDetector/DeleteLogAnomalyDetectorOperationRequest.cs` |
| `XAmzTargetDeleteLogAnomalyDetector` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteLogAnomalyDetector.cs` |
| `DeleteLogAnomalyDetectorError` | `src/AmazonCloudwatch/Errors/DeleteLogAnomalyDetectorError.cs` |

### GetLogAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `GetLogAnomalyDetector(GetLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLogAnomalyDetectorError>> GetLogAnomalyDetectorAsResult(GetLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogAnomalyDetectorOperationRequest` | `src/AmazonCloudwatch/Requests/LogAnomalyDetector/GetLogAnomalyDetectorOperationRequest.cs` |
| `XAmzTargetGetLogAnomalyDetector` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLogAnomalyDetector.cs` |
| `GetLogAnomalyDetectorError` | `src/AmazonCloudwatch/Errors/GetLogAnomalyDetectorError.cs` |

### ListLogAnomalyDetectors

- **Auth**: `options.Sigv4`
- **Signature**: `ListLogAnomalyDetectors(ListLogAnomalyDetectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListLogAnomalyDetectorsError>> ListLogAnomalyDetectorsAsResult(ListLogAnomalyDetectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLogAnomalyDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLogAnomalyDetectorsOperationRequest` | `src/AmazonCloudwatch/Requests/LogAnomalyDetector/ListLogAnomalyDetectorsOperationRequest.cs` |
| `XAmzTargetListLogAnomalyDetectors` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListLogAnomalyDetectors.cs` |
| `ListLogAnomalyDetectorsError` | `src/AmazonCloudwatch/Errors/ListLogAnomalyDetectorsError.cs` |

### UpdateLogAnomalyDetector

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLogAnomalyDetector(UpdateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateLogAnomalyDetectorError>> UpdateLogAnomalyDetectorAsResult(UpdateLogAnomalyDetectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLogAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLogAnomalyDetectorOperationRequest` | `src/AmazonCloudwatch/Requests/LogAnomalyDetector/UpdateLogAnomalyDetectorOperationRequest.cs` |
| `XAmzTargetUpdateLogAnomalyDetector` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateLogAnomalyDetector.cs` |
| `UpdateLogAnomalyDetectorError` | `src/AmazonCloudwatch/Errors/UpdateLogAnomalyDetectorError.cs` |

