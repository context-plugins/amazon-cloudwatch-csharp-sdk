<!-- Generated file — do not edit; regenerated with the SDK. -->

# AppmonitorApi — operations

Accessor: `client.AppmonitorApi` · Source: `src/AmazonCloudwatch/Api/AppmonitorApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateAppMonitor

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateAppMonitor(CreateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateAppMonitorResponse`
- **Result**: `Task<ApiResult<CreateAppMonitorResponse, CreateAppMonitorError>> CreateAppMonitorAsResult(CreateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateAppMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumServiceQuotaExceededException([NotNullWhen(true)] out RumServiceQuotaExceededException? value)` [402] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAppMonitorRequest` | `src/AmazonCloudwatch/Requests/AppmonitorApi/CreateAppMonitorRequest.cs` |
| `AppmonitorRequest` | `src/AmazonCloudwatch/Models/AppmonitorRequest.cs` |
| `CreateAppMonitorResponse` | `src/AmazonCloudwatch/Models/CreateAppMonitorResponse.cs` |
| `CreateAppMonitorError` | `src/AmazonCloudwatch/Errors/CreateAppMonitorError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/RumServiceQuotaExceededException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### DeleteAppMonitor

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAppMonitor(DeleteAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteAppMonitorError>> DeleteAppMonitorAsResult(DeleteAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAppMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAppMonitorRequest` | `src/AmazonCloudwatch/Requests/AppmonitorApi/DeleteAppMonitorRequest.cs` |
| `DeleteAppMonitorError` | `src/AmazonCloudwatch/Errors/DeleteAppMonitorError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### GetAppMonitor

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAppMonitor(GetAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetAppMonitorResponse`
- **Result**: `Task<ApiResult<GetAppMonitorResponse, GetAppMonitorError>> GetAppMonitorAsResult(GetAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAppMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAppMonitorRequest` | `src/AmazonCloudwatch/Requests/AppmonitorApi/GetAppMonitorRequest.cs` |
| `GetAppMonitorResponse` | `src/AmazonCloudwatch/Models/GetAppMonitorResponse.cs` |
| `GetAppMonitorError` | `src/AmazonCloudwatch/Errors/GetAppMonitorError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### ListAppMonitors

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAppMonitors(ListAppMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAppMonitorsResponse`
- **Result**: `Task<ApiResult<ListAppMonitorsResponse, ListAppMonitorsError>> ListAppMonitorsAsResult(ListAppMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAppMonitorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAppMonitorsRequest` | `src/AmazonCloudwatch/Requests/AppmonitorApi/ListAppMonitorsRequest.cs` |
| `ListAppMonitorsResponse` | `src/AmazonCloudwatch/Models/ListAppMonitorsResponse.cs` |
| `ListAppMonitorsError` | `src/AmazonCloudwatch/Errors/ListAppMonitorsError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### PutRumEvents

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutRumEvents(PutRumEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutRumEventsError>> PutRumEventsAsResult(PutRumEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRumEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRumEventsRequest` | `src/AmazonCloudwatch/Requests/AppmonitorApi/PutRumEventsRequest.cs` |
| `AppmonitorsRequest` | `src/AmazonCloudwatch/Models/AppmonitorsRequest.cs` |
| `PutRumEventsError` | `src/AmazonCloudwatch/Errors/PutRumEventsError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### UpdateAppMonitor

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAppMonitor(UpdateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateAppMonitorError>> UpdateAppMonitorAsResult(UpdateAppMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAppMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAppMonitorRequest` | `src/AmazonCloudwatch/Requests/AppmonitorApi/UpdateAppMonitorRequest.cs` |
| `AppmonitorRequestUpdateAppMonitor` | `src/AmazonCloudwatch/Models/AppmonitorRequestUpdateAppMonitor.cs` |
| `UpdateAppMonitorError` | `src/AmazonCloudwatch/Errors/UpdateAppMonitorError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

