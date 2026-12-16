<!-- Generated file — do not edit; regenerated with the SDK. -->

# Dashboards — operations

Accessor: `client.Dashboards` · Source: `src/AmazonCloudwatch/Api/Dashboards.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDashboards

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDashboards(DeleteDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDashboardsError>> DeleteDashboardsAsResult(DeleteDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDashboardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDashboardsRequest` | `src/AmazonCloudwatch/Requests/Dashboards/DeleteDashboardsRequest.cs` |
| `XAmzTargetAmazonCloudWatchDashboardsApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDashboardsApi.cs` |
| `DeleteDashboardsError` | `src/AmazonCloudwatch/Errors/DeleteDashboardsError.cs` |

### GetDashboard

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDashboard(GetDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDashboardError>> GetDashboardAsResult(GetDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDashboardRequest` | `src/AmazonCloudwatch/Requests/Dashboards/GetDashboardRequest.cs` |
| `XAmzTargetGetDashboard` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDashboard.cs` |
| `GetDashboardError` | `src/AmazonCloudwatch/Errors/GetDashboardError.cs` |

### ListDashboards

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListDashboards(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDashboardsError>> ListDashboardsAsResult(ListDashboardsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDashboardsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDashboardsRequest` | `src/AmazonCloudwatch/Requests/Dashboards/ListDashboardsRequest.cs` |
| `XAmzTargetListDashboards` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListDashboards.cs` |
| `ListDashboardsError` | `src/AmazonCloudwatch/Errors/ListDashboardsError.cs` |

### PutDashboard

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutDashboard(PutDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDashboardError>> PutDashboardAsResult(PutDashboardRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDashboardError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDashboardRequest` | `src/AmazonCloudwatch/Requests/Dashboards/PutDashboardRequest.cs` |
| `XAmzTargetPutDashboard` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDashboard.cs` |
| `PutDashboardError` | `src/AmazonCloudwatch/Errors/PutDashboardError.cs` |

