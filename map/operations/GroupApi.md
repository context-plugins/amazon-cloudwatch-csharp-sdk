<!-- Generated file — do not edit; regenerated with the SDK. -->

# GroupApi — operations

Accessor: `client.GroupApi` · Source: `src/AmazonCloudwatch/Api/GroupApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateGroup(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateGroupResponse`
- **Result**: `Task<ApiResult<CreateGroupResponse, CreateGroupError>> CreateGroupAsResult(CreateGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsServiceQuotaExceededException([NotNullWhen(true)] out SyntheticsServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGroupRequest` | `src/AmazonCloudwatch/Requests/GroupApi/CreateGroupRequest.cs` |
| `GroupRequest` | `src/AmazonCloudwatch/Models/GroupRequest.cs` |
| `CreateGroupResponse` | `src/AmazonCloudwatch/Models/CreateGroupResponse.cs` |
| `CreateGroupError` | `src/AmazonCloudwatch/Errors/CreateGroupError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/SyntheticsServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DeleteGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroup(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteGroupError>> DeleteGroupAsResult(DeleteGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupRequest` | `src/AmazonCloudwatch/Requests/GroupApi/DeleteGroupRequest.cs` |
| `DeleteGroupError` | `src/AmazonCloudwatch/Errors/DeleteGroupError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### GetGroup

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetGroup(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupIdentifier`
- **Returns**: `GetGroupResponse`
- **Result**: `Task<ApiResult<GetGroupResponse, GetGroupError>> GetGroupAsResult(GetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGroupRequest` | `src/AmazonCloudwatch/Requests/GroupApi/GetGroupRequest.cs` |
| `GetGroupResponse` | `src/AmazonCloudwatch/Models/GetGroupResponse.cs` |
| `GetGroupError` | `src/AmazonCloudwatch/Errors/GetGroupError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### ListAssociatedGroups

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssociatedGroups(ListAssociatedGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListAssociatedGroupsResponse`
- **Result**: `Task<ApiResult<ListAssociatedGroupsResponse, ListAssociatedGroupsError>> ListAssociatedGroupsAsResult(ListAssociatedGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssociatedGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssociatedGroupsRequest` | `src/AmazonCloudwatch/Requests/GroupApi/ListAssociatedGroupsRequest.cs` |
| `ResourceGroupsRequest` | `src/AmazonCloudwatch/Models/ResourceGroupsRequest.cs` |
| `ListAssociatedGroupsResponse` | `src/AmazonCloudwatch/Models/ListAssociatedGroupsResponse.cs` |
| `ListAssociatedGroupsError` | `src/AmazonCloudwatch/Errors/ListAssociatedGroupsError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### ListGroups

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListGroupsResponse`
- **Result**: `Task<ApiResult<ListGroupsResponse, ListGroupsError>> ListGroupsAsResult(ListGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupsRequest` | `src/AmazonCloudwatch/Requests/GroupApi/ListGroupsRequest.cs` |
| `GroupsRequest` | `src/AmazonCloudwatch/Models/GroupsRequest.cs` |
| `ListGroupsResponse` | `src/AmazonCloudwatch/Models/ListGroupsResponse.cs` |
| `ListGroupsError` | `src/AmazonCloudwatch/Errors/ListGroupsError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

