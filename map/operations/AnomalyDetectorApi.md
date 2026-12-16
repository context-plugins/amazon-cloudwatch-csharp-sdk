<!-- Generated file — do not edit; regenerated with the SDK. -->

# AnomalyDetectorApi — operations

Accessor: `client.AnomalyDetectorApi` · Source: `src/AmazonCloudwatch/Api/AnomalyDetectorApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAnomalyDetector

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnomalyDetector(DeleteAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAnomalyDetectorError>> DeleteAnomalyDetectorAsResult(DeleteAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnomalyDetectorRequest` | `src/AmazonCloudwatch/Requests/AnomalyDetectorApi/DeleteAnomalyDetectorRequest.cs` |
| `XAmzTargetAmazonCloudWatchAnomalyDetectorApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchAnomalyDetectorApi.cs` |
| `DeleteAnomalyDetectorError` | `src/AmazonCloudwatch/Errors/DeleteAnomalyDetectorError.cs` |

### DescribeAnomalyDetectors

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAnomalyDetectors(DescribeAnomalyDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAnomalyDetectorsError>> DescribeAnomalyDetectorsAsResult(DescribeAnomalyDetectorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAnomalyDetectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAnomalyDetectorsRequest` | `src/AmazonCloudwatch/Requests/AnomalyDetectorApi/DescribeAnomalyDetectorsRequest.cs` |
| `XAmzTargetDescribeAnomalyDetectors` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeAnomalyDetectors.cs` |
| `DescribeAnomalyDetectorsError` | `src/AmazonCloudwatch/Errors/DescribeAnomalyDetectorsError.cs` |

### PutAnomalyDetector

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAnomalyDetector(PutAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAnomalyDetectorError>> PutAnomalyDetectorAsResult(PutAnomalyDetectorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAnomalyDetectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAnomalyDetectorRequest` | `src/AmazonCloudwatch/Requests/AnomalyDetectorApi/PutAnomalyDetectorRequest.cs` |
| `XAmzTargetPutAnomalyDetector` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutAnomalyDetector.cs` |
| `PutAnomalyDetectorError` | `src/AmazonCloudwatch/Errors/PutAnomalyDetectorError.cs` |

