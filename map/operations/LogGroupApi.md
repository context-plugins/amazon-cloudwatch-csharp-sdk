<!-- Generated file — do not edit; regenerated with the SDK. -->

# LogGroupApi — operations

Accessor: `client.LogGroupApi` · Source: `src/AmazonCloudwatch/Api/LogGroupApi.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLogGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLogGroup(CreateLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLogGroupError>> CreateLogGroupAsResult(CreateLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLogGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLogGroupOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/CreateLogGroupOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchLogGroupApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchLogGroupApi.cs` |
| `CreateLogGroupError` | `src/AmazonCloudwatch/Errors/CreateLogGroupError.cs` |

### DeleteLogGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLogGroup(DeleteLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLogGroupError>> DeleteLogGroupAsResult(DeleteLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLogGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLogGroupOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/DeleteLogGroupOperationRequest.cs` |
| `XAmzTargetDeleteLogGroup` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteLogGroup.cs` |
| `DeleteLogGroupError` | `src/AmazonCloudwatch/Errors/DeleteLogGroupError.cs` |

### DescribeLogGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLogGroups(DescribeLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLogGroupsError>> DescribeLogGroupsAsResult(DescribeLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLogGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLogGroupsOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/DescribeLogGroupsOperationRequest.cs` |
| `XAmzTargetDescribeLogGroups` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeLogGroups.cs` |
| `DescribeLogGroupsError` | `src/AmazonCloudwatch/Errors/DescribeLogGroupsError.cs` |

### ListLogGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListLogGroups(ListLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListLogGroupsError>> ListLogGroupsAsResult(ListLogGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLogGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLogGroupsOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/ListLogGroupsOperationRequest.cs` |
| `XAmzTargetListLogGroups` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListLogGroups.cs` |
| `ListLogGroupsError` | `src/AmazonCloudwatch/Errors/ListLogGroupsError.cs` |

### ListLogGroupsForQuery

- **Auth**: `options.Sigv4`
- **Signature**: `ListLogGroupsForQuery(ListLogGroupsForQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListLogGroupsForQueryError>> ListLogGroupsForQueryAsResult(ListLogGroupsForQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLogGroupsForQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLogGroupsForQueryOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/ListLogGroupsForQueryOperationRequest.cs` |
| `XAmzTargetListLogGroupsForQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListLogGroupsForQuery.cs` |
| `ListLogGroupsForQueryError` | `src/AmazonCloudwatch/Errors/ListLogGroupsForQueryError.cs` |

### TagLogGroup

- **Auth**: `options.Sigv4`
- **Signature**: `TagLogGroup(TagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagLogGroupError>> TagLogGroupAsResult(TagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagLogGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagLogGroupOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/TagLogGroupOperationRequest.cs` |
| `XAmzTargetTagLogGroup` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetTagLogGroup.cs` |
| `TagLogGroupError` | `src/AmazonCloudwatch/Errors/TagLogGroupError.cs` |

### UntagLogGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UntagLogGroup(UntagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagLogGroupError>> UntagLogGroupAsResult(UntagLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagLogGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagLogGroupOperationRequest` | `src/AmazonCloudwatch/Requests/LogGroupApi/UntagLogGroupOperationRequest.cs` |
| `XAmzTargetUntagLogGroup` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUntagLogGroup.cs` |
| `UntagLogGroupError` | `src/AmazonCloudwatch/Errors/UntagLogGroupError.cs` |

