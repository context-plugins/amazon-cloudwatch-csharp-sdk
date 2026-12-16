<!-- Generated file — do not edit; regenerated with the SDK. -->

# Metrics — operations

Accessor: `client.Metrics` · Source: `src/AmazonCloudwatch/Api/Metrics.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchCreateRumMetricDefinitions

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchCreateRumMetricDefinitions(BatchCreateRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`
- **Returns**: `BatchCreateRumMetricDefinitionsResponse`
- **Result**: `Task<ApiResult<BatchCreateRumMetricDefinitionsResponse, BatchCreateRumMetricDefinitionsApiError>> BatchCreateRumMetricDefinitionsAsResult(BatchCreateRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchCreateRumMetricDefinitionsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumServiceQuotaExceededException([NotNullWhen(true)] out RumServiceQuotaExceededException? value)` [402] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchCreateRumMetricDefinitionsRequest` | `src/AmazonCloudwatch/Requests/Metrics/BatchCreateRumMetricDefinitionsRequest.cs` |
| `RummetricsMetricsRequest` | `src/AmazonCloudwatch/Models/RummetricsMetricsRequest.cs` |
| `BatchCreateRumMetricDefinitionsResponse` | `src/AmazonCloudwatch/Models/BatchCreateRumMetricDefinitionsResponse.cs` |
| `BatchCreateRumMetricDefinitionsApiError` | `src/AmazonCloudwatch/Errors/BatchCreateRumMetricDefinitionsApiError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/RumServiceQuotaExceededException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### BatchDeleteRumMetricDefinitions

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteRumMetricDefinitions(BatchDeleteRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`, `Destination`, `MetricDefinitionIds`
- **Query params (wire ← C#)**: `destination` ← `Destination`, `metricDefinitionIds` ← `MetricDefinitionIds`, `destinationArn` ← `DestinationArn`
- **Returns**: `BatchDeleteRumMetricDefinitionsResponse`
- **Result**: `Task<ApiResult<BatchDeleteRumMetricDefinitionsResponse, BatchDeleteRumMetricDefinitionsApiError>> BatchDeleteRumMetricDefinitionsAsResult(BatchDeleteRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteRumMetricDefinitionsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteRumMetricDefinitionsRequest` | `src/AmazonCloudwatch/Requests/Metrics/BatchDeleteRumMetricDefinitionsRequest.cs` |
| `BatchDeleteRumMetricDefinitionsResponse` | `src/AmazonCloudwatch/Models/BatchDeleteRumMetricDefinitionsResponse.cs` |
| `BatchDeleteRumMetricDefinitionsApiError` | `src/AmazonCloudwatch/Errors/BatchDeleteRumMetricDefinitionsApiError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### BatchGetRumMetricDefinitions

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetRumMetricDefinitions(BatchGetRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`, `Destination`
- **Query params (wire ← C#)**: `destination` ← `Destination`, `destinationArn` ← `DestinationArn`, `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `BatchGetRumMetricDefinitionsResponse`
- **Result**: `Task<ApiResult<BatchGetRumMetricDefinitionsResponse, BatchGetRumMetricDefinitionsError>> BatchGetRumMetricDefinitionsAsResult(BatchGetRumMetricDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetRumMetricDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetRumMetricDefinitionsRequest` | `src/AmazonCloudwatch/Requests/Metrics/BatchGetRumMetricDefinitionsRequest.cs` |
| `BatchGetRumMetricDefinitionsResponse` | `src/AmazonCloudwatch/Models/BatchGetRumMetricDefinitionsResponse.cs` |
| `BatchGetRumMetricDefinitionsError` | `src/AmazonCloudwatch/Errors/BatchGetRumMetricDefinitionsError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### GetMetricData2

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricData2(GetMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMetricData2Error>> GetMetricData2AsResult(GetMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricData2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricData2Request` | `src/AmazonCloudwatch/Requests/Metrics/GetMetricData2Request.cs` |
| `XAmzTargetGetMetricData` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetMetricData.cs` |
| `GetMetricData2Error` | `src/AmazonCloudwatch/Errors/GetMetricData2Error.cs` |

### GetMetricStatistics2

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricStatistics2(GetMetricStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMetricStatistics2Error>> GetMetricStatistics2AsResult(GetMetricStatistics2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricStatistics2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricStatistics2Request` | `src/AmazonCloudwatch/Requests/Metrics/GetMetricStatistics2Request.cs` |
| `XAmzTargetGetMetricStatistics` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetMetricStatistics.cs` |
| `GetMetricStatistics2Error` | `src/AmazonCloudwatch/Errors/GetMetricStatistics2Error.cs` |

### ListMetrics

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListMetrics(ListMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListMetricsError>> ListMetricsAsResult(ListMetricsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMetricsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMetricsRequest` | `src/AmazonCloudwatch/Requests/Metrics/ListMetricsRequest.cs` |
| `XAmzTargetAmazonCloudWatchMetricsApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchMetricsApi.cs` |
| `ListMetricsError` | `src/AmazonCloudwatch/Errors/ListMetricsError.cs` |

### PutMetricData2

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutMetricData2(PutMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutMetricData2Error>> PutMetricData2AsResult(PutMetricData2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetricData2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetricData2Request` | `src/AmazonCloudwatch/Requests/Metrics/PutMetricData2Request.cs` |
| `XAmzTargetPutMetricData` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutMetricData.cs` |
| `PutMetricData2Error` | `src/AmazonCloudwatch/Errors/PutMetricData2Error.cs` |

### UpdateRumMetricDefinition

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateRumMetricDefinition(UpdateRumMetricDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateRumMetricDefinitionError>> UpdateRumMetricDefinitionAsResult(UpdateRumMetricDefinitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateRumMetricDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumServiceQuotaExceededException([NotNullWhen(true)] out RumServiceQuotaExceededException? value)` [402] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateRumMetricDefinitionRequest` | `src/AmazonCloudwatch/Requests/Metrics/UpdateRumMetricDefinitionRequest.cs` |
| `RummetricsMetricsRequestUpdateRumMetricDefinition` | `src/AmazonCloudwatch/Models/RummetricsMetricsRequestUpdateRumMetricDefinition.cs` |
| `UpdateRumMetricDefinitionError` | `src/AmazonCloudwatch/Errors/UpdateRumMetricDefinitionError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/RumServiceQuotaExceededException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

