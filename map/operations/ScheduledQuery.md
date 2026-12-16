<!-- Generated file — do not edit; regenerated with the SDK. -->

# ScheduledQuery — operations

Accessor: `client.ScheduledQuery` · Source: `src/AmazonCloudwatch/Api/ScheduledQuery.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateScheduledQuery

- **Auth**: `options.Sigv4`
- **Signature**: `CreateScheduledQuery(CreateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateScheduledQueryError>> CreateScheduledQueryAsResult(CreateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateScheduledQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateScheduledQueryOperationRequest` | `src/AmazonCloudwatch/Requests/ScheduledQuery/CreateScheduledQueryOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchScheduledQueryApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchScheduledQueryApi.cs` |
| `CreateScheduledQueryError` | `src/AmazonCloudwatch/Errors/CreateScheduledQueryError.cs` |

### DeleteScheduledQuery

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteScheduledQuery(DeleteScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteScheduledQueryError>> DeleteScheduledQueryAsResult(DeleteScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteScheduledQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteScheduledQueryOperationRequest` | `src/AmazonCloudwatch/Requests/ScheduledQuery/DeleteScheduledQueryOperationRequest.cs` |
| `XAmzTargetDeleteScheduledQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteScheduledQuery.cs` |
| `DeleteScheduledQueryError` | `src/AmazonCloudwatch/Errors/DeleteScheduledQueryError.cs` |

### GetScheduledQuery

- **Auth**: `options.Sigv4`
- **Signature**: `GetScheduledQuery(GetScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetScheduledQueryError>> GetScheduledQueryAsResult(GetScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScheduledQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScheduledQueryOperationRequest` | `src/AmazonCloudwatch/Requests/ScheduledQuery/GetScheduledQueryOperationRequest.cs` |
| `XAmzTargetGetScheduledQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetScheduledQuery.cs` |
| `GetScheduledQueryError` | `src/AmazonCloudwatch/Errors/GetScheduledQueryError.cs` |

### ListScheduledQueries

- **Auth**: `options.Sigv4`
- **Signature**: `ListScheduledQueries(ListScheduledQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListScheduledQueriesError>> ListScheduledQueriesAsResult(ListScheduledQueriesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListScheduledQueriesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListScheduledQueriesOperationRequest` | `src/AmazonCloudwatch/Requests/ScheduledQuery/ListScheduledQueriesOperationRequest.cs` |
| `XAmzTargetListScheduledQueries` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListScheduledQueries.cs` |
| `ListScheduledQueriesError` | `src/AmazonCloudwatch/Errors/ListScheduledQueriesError.cs` |

### UpdateScheduledQuery

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScheduledQuery(UpdateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateScheduledQueryError>> UpdateScheduledQueryAsResult(UpdateScheduledQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateScheduledQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScheduledQueryOperationRequest` | `src/AmazonCloudwatch/Requests/ScheduledQuery/UpdateScheduledQueryOperationRequest.cs` |
| `XAmzTargetUpdateScheduledQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateScheduledQuery.cs` |
| `UpdateScheduledQueryError` | `src/AmazonCloudwatch/Errors/UpdateScheduledQueryError.cs` |

