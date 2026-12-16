<!-- Generated file — do not edit; regenerated with the SDK. -->

# CanaryApi — operations

Accessor: `client.CanaryApi` · Source: `src/AmazonCloudwatch/Api/CanaryApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCanary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateCanary(CreateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateCanaryResponse`
- **Result**: `Task<ApiResult<CreateCanaryResponse, CreateCanaryError>> CreateCanaryAsResult(CreateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCanaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value)` [413] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCanaryRequest` | `src/AmazonCloudwatch/Requests/CanaryApi/CreateCanaryRequest.cs` |
| `CanaryRequest` | `src/AmazonCloudwatch/Models/CanaryRequest.cs` |
| `CreateCanaryResponse` | `src/AmazonCloudwatch/Models/CreateCanaryResponse.cs` |
| `CreateCanaryError` | `src/AmazonCloudwatch/Errors/CreateCanaryError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `RequestEntityTooLargeException` | `src/AmazonCloudwatch/Models/RequestEntityTooLargeException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DeleteCanary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCanary(DeleteCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `deleteLambda` ← `DeleteLambda`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteCanaryError>> DeleteCanaryAsResult(DeleteCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCanaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCanaryRequest` | `src/AmazonCloudwatch/Requests/CanaryApi/DeleteCanaryRequest.cs` |
| `DeleteCanaryError` | `src/AmazonCloudwatch/Errors/DeleteCanaryError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DescribeCanaries

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCanaries(DescribeCanariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeCanariesResponse`
- **Result**: `Task<ApiResult<DescribeCanariesResponse, DescribeCanariesError>> DescribeCanariesAsResult(DescribeCanariesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCanariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCanariesRequest` | `src/AmazonCloudwatch/Requests/CanaryApi/DescribeCanariesRequest.cs` |
| `CanariesRequest` | `src/AmazonCloudwatch/Models/CanariesRequest.cs` |
| `DescribeCanariesResponse` | `src/AmazonCloudwatch/Models/DescribeCanariesResponse.cs` |
| `DescribeCanariesError` | `src/AmazonCloudwatch/Errors/DescribeCanariesError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DescribeCanariesLastRun

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCanariesLastRun(DescribeCanariesLastRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeCanariesLastRunResponse`
- **Result**: `Task<ApiResult<DescribeCanariesLastRunResponse, DescribeCanariesLastRunError>> DescribeCanariesLastRunAsResult(DescribeCanariesLastRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCanariesLastRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCanariesLastRunRequest` | `src/AmazonCloudwatch/Requests/CanaryApi/DescribeCanariesLastRunRequest.cs` |
| `CanariesLastRunRequest` | `src/AmazonCloudwatch/Models/CanariesLastRunRequest.cs` |
| `DescribeCanariesLastRunResponse` | `src/AmazonCloudwatch/Models/DescribeCanariesLastRunResponse.cs` |
| `DescribeCanariesLastRunError` | `src/AmazonCloudwatch/Errors/DescribeCanariesLastRunError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### GetCanary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCanary(GetCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `dryRunId` ← `DryRunId`
- **Returns**: `GetCanaryResponse`
- **Result**: `Task<ApiResult<GetCanaryResponse, GetCanaryError>> GetCanaryAsResult(GetCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCanaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCanaryRequest` | `src/AmazonCloudwatch/Requests/CanaryApi/GetCanaryRequest.cs` |
| `GetCanaryResponse` | `src/AmazonCloudwatch/Models/GetCanaryResponse.cs` |
| `GetCanaryError` | `src/AmazonCloudwatch/Errors/GetCanaryError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### UpdateCanary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCanary(UpdateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UpdateCanaryError>> UpdateCanaryAsResult(UpdateCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateCanaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsAccessDeniedException([NotNullWhen(true)] out SyntheticsAccessDeniedException? value)` [403] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value)` [413] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCanaryRequest` | `src/AmazonCloudwatch/Requests/CanaryApi/UpdateCanaryRequest.cs` |
| `CanaryRequestUpdateCanary` | `src/AmazonCloudwatch/Models/CanaryRequestUpdateCanary.cs` |
| `UpdateCanaryError` | `src/AmazonCloudwatch/Errors/UpdateCanaryError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsAccessDeniedException` | `src/AmazonCloudwatch/Models/SyntheticsAccessDeniedException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `RequestEntityTooLargeException` | `src/AmazonCloudwatch/Models/RequestEntityTooLargeException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

