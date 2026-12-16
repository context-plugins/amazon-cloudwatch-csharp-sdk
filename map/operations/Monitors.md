<!-- Generated file — do not edit; regenerated with the SDK. -->

# Monitors — operations

Accessor: `client.Monitors` · Source: `src/AmazonCloudwatch/Api/Monitors.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateMonitor

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateMonitor(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateMonitorOutput`
- **Result**: `Task<ApiResult<CreateMonitorOutput, CreateMonitorError>> CreateMonitorAsResult(CreateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorConflictException([NotNullWhen(true)] out InternetmonitorConflictException? value)` [409] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateMonitorRequest` | `src/AmazonCloudwatch/Requests/Monitors/CreateMonitorRequest.cs` |
| `V20210603MonitorsRequest` | `src/AmazonCloudwatch/Models/V20210603MonitorsRequest.cs` |
| `CreateMonitorOutput` | `src/AmazonCloudwatch/Models/CreateMonitorOutput.cs` |
| `CreateMonitorError` | `src/AmazonCloudwatch/Errors/CreateMonitorError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorConflictException` | `src/AmazonCloudwatch/Models/InternetmonitorConflictException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### DeleteMonitor

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMonitor(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteMonitorError>> DeleteMonitorAsResult(DeleteMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMonitorRequest` | `src/AmazonCloudwatch/Requests/Monitors/DeleteMonitorRequest.cs` |
| `DeleteMonitorError` | `src/AmazonCloudwatch/Errors/DeleteMonitorError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### GetMonitor

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMonitor(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`
- **Query params (wire ← C#)**: `LinkedAccountId` ← `LinkedAccountId`
- **Returns**: `GetMonitorOutput`
- **Result**: `Task<ApiResult<GetMonitorOutput, GetMonitorError>> GetMonitorAsResult(GetMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMonitorRequest` | `src/AmazonCloudwatch/Requests/Monitors/GetMonitorRequest.cs` |
| `GetMonitorOutput` | `src/AmazonCloudwatch/Models/GetMonitorOutput.cs` |
| `GetMonitorError` | `src/AmazonCloudwatch/Errors/GetMonitorError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### ListMonitors

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListMonitors(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`, `MonitorStatus` ← `MonitorStatus`, `IncludeLinkedAccounts` ← `IncludeLinkedAccounts`
- **Returns**: `ListMonitorsOutput`
- **Result**: `Task<ApiResult<ListMonitorsOutput, ListMonitorsError>> ListMonitorsAsResult(ListMonitorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMonitorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMonitorsRequest` | `src/AmazonCloudwatch/Requests/Monitors/ListMonitorsRequest.cs` |
| `ListMonitorsOutput` | `src/AmazonCloudwatch/Models/ListMonitorsOutput.cs` |
| `ListMonitorsError` | `src/AmazonCloudwatch/Errors/ListMonitorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### UpdateMonitor

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateMonitor(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`
- **Returns**: `UpdateMonitorOutput`
- **Result**: `Task<ApiResult<UpdateMonitorOutput, UpdateMonitorError>> UpdateMonitorAsResult(UpdateMonitorRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateMonitorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorResourceNotFoundException([NotNullWhen(true)] out InternetmonitorResourceNotFoundException? value)` [404] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateMonitorRequest` | `src/AmazonCloudwatch/Requests/Monitors/UpdateMonitorRequest.cs` |
| `V20210603MonitorsRequestUpdateMonitor` | `src/AmazonCloudwatch/Models/V20210603MonitorsRequestUpdateMonitor.cs` |
| `UpdateMonitorOutput` | `src/AmazonCloudwatch/Models/UpdateMonitorOutput.cs` |
| `UpdateMonitorError` | `src/AmazonCloudwatch/Errors/UpdateMonitorError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorResourceNotFoundException` | `src/AmazonCloudwatch/Models/InternetmonitorResourceNotFoundException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

