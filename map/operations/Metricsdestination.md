<!-- Generated file — do not edit; regenerated with the SDK. -->

# Metricsdestination — operations

Accessor: `client.Metricsdestination` · Source: `src/AmazonCloudwatch/Api/Metricsdestination.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRumMetricsDestination

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRumMetricsDestination(DeleteRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`, `Destination`
- **Query params (wire ← C#)**: `destination` ← `Destination`, `destinationArn` ← `DestinationArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteRumMetricsDestinationError>> DeleteRumMetricsDestinationAsResult(DeleteRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRumMetricsDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRumMetricsDestinationRequest` | `src/AmazonCloudwatch/Requests/Metricsdestination/DeleteRumMetricsDestinationRequest.cs` |
| `DeleteRumMetricsDestinationError` | `src/AmazonCloudwatch/Errors/DeleteRumMetricsDestinationError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### ListRumMetricsDestinations

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListRumMetricsDestinations(ListRumMetricsDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListRumMetricsDestinationsResponse`
- **Result**: `Task<ApiResult<ListRumMetricsDestinationsResponse, ListRumMetricsDestinationsError>> ListRumMetricsDestinationsAsResult(ListRumMetricsDestinationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRumMetricsDestinationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRumMetricsDestinationsRequest` | `src/AmazonCloudwatch/Requests/Metricsdestination/ListRumMetricsDestinationsRequest.cs` |
| `ListRumMetricsDestinationsResponse` | `src/AmazonCloudwatch/Models/ListRumMetricsDestinationsResponse.cs` |
| `ListRumMetricsDestinationsError` | `src/AmazonCloudwatch/Errors/ListRumMetricsDestinationsError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### PutRumMetricsDestination

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutRumMetricsDestination(PutRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AppMonitorName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutRumMetricsDestinationError>> PutRumMetricsDestinationAsResult(PutRumMetricsDestinationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRumMetricsDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRumMetricsDestinationRequest` | `src/AmazonCloudwatch/Requests/Metricsdestination/PutRumMetricsDestinationRequest.cs` |
| `RummetricsMetricsdestinationRequest` | `src/AmazonCloudwatch/Models/RummetricsMetricsdestinationRequest.cs` |
| `PutRumMetricsDestinationError` | `src/AmazonCloudwatch/Errors/PutRumMetricsDestinationError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

