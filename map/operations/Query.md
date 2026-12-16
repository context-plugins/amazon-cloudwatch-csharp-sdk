<!-- Generated file — do not edit; regenerated with the SDK. -->

# Query — operations

Accessor: `client.Query` · Source: `src/AmazonCloudwatch/Api/Query.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeQueries

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQueries(DescribeQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeQueriesError>> DescribeQueriesAsResult(DescribeQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQueriesOperationRequest` | `src/AmazonCloudwatch/Requests/Query/DescribeQueriesOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchQueryApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchQueryApi.cs` |
| `DescribeQueriesError` | `src/AmazonCloudwatch/Errors/DescribeQueriesError.cs` |

### StartQuery2

- **Auth**: `options.Sigv4`
- **Signature**: `StartQuery2(StartQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartQuery2Error>> StartQuery2AsResult(StartQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQuery2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQuery2Request` | `src/AmazonCloudwatch/Requests/Query/StartQuery2Request.cs` |
| `XAmzTargetStartQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStartQuery.cs` |
| `StartQuery2Error` | `src/AmazonCloudwatch/Errors/StartQuery2Error.cs` |

### StartQueryAmazonCloudWatchQueryApi

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartQueryAmazonCloudWatchQueryApi(StartQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`
- **Returns**: `StartQueryOutput`
- **Result**: `Task<ApiResult<StartQueryOutput, StartQueryAmazonCloudWatchQueryApiError>> StartQueryAmazonCloudWatchQueryApiAsResult(StartQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQueryAmazonCloudWatchQueryApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryAmazonCloudWatchQueryApiRequest` | `src/AmazonCloudwatch/Requests/Query/StartQueryAmazonCloudWatchQueryApiRequest.cs` |
| `V20210603MonitorsQueriesRequest` | `src/AmazonCloudwatch/Models/V20210603MonitorsQueriesRequest.cs` |
| `StartQueryOutput` | `src/AmazonCloudwatch/Models/StartQueryOutput.cs` |
| `StartQueryAmazonCloudWatchQueryApiError` | `src/AmazonCloudwatch/Errors/StartQueryAmazonCloudWatchQueryApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### StopQuery2

- **Auth**: `options.Sigv4`
- **Signature**: `StopQuery2(StopQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopQuery2Error>> StopQuery2AsResult(StopQuery2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopQuery2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopQuery2Request` | `src/AmazonCloudwatch/Requests/Query/StopQuery2Request.cs` |
| `XAmzTargetStopQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStopQuery.cs` |
| `StopQuery2Error` | `src/AmazonCloudwatch/Errors/StopQuery2Error.cs` |

### StopQueryAmazonCloudWatchQueryApi

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopQueryAmazonCloudWatchQueryApi(StopQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`, `QueryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopQueryAmazonCloudWatchQueryApiError>> StopQueryAmazonCloudWatchQueryApiAsResult(StopQueryAmazonCloudWatchQueryApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopQueryAmazonCloudWatchQueryApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopQueryAmazonCloudWatchQueryApiRequest` | `src/AmazonCloudwatch/Requests/Query/StopQueryAmazonCloudWatchQueryApiRequest.cs` |
| `StopQueryAmazonCloudWatchQueryApiError` | `src/AmazonCloudwatch/Errors/StopQueryAmazonCloudWatchQueryApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

