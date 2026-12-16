<!-- Generated file — do not edit; regenerated with the SDK. -->

# PolicyApi — operations

Accessor: `client.PolicyApi` · Source: `src/AmazonCloudwatch/Api/PolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Query params (wire ← C#)**: `policyRevisionId` ← `PolicyRevisionId`
- **Returns**: `DeleteResourcePolicyResponse`
- **Result**: `Task<ApiResult<DeleteResourcePolicyResponse, DeleteResourcePolicyError>> DeleteResourcePolicyAsResult(DeleteResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidPolicyRevisionIdException([NotNullWhen(true)] out InvalidPolicyRevisionIdException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetPolicyNotFoundException([NotNullWhen(true)] out PolicyNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicyOperationRequest` | `src/AmazonCloudwatch/Requests/PolicyApi/DeleteResourcePolicyOperationRequest.cs` |
| `DeleteResourcePolicyResponse` | `src/AmazonCloudwatch/Models/DeleteResourcePolicyResponse.cs` |
| `DeleteResourcePolicyError` | `src/AmazonCloudwatch/Errors/DeleteResourcePolicyError.cs` |
| `InvalidPolicyRevisionIdException` | `src/AmazonCloudwatch/Models/InvalidPolicyRevisionIdException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `PolicyNotFoundException` | `src/AmazonCloudwatch/Models/PolicyNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### GetResourcePolicy

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourcePolicy(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetResourcePolicyResponse`
- **Result**: `Task<ApiResult<GetResourcePolicyResponse, GetResourcePolicyError>> GetResourcePolicyAsResult(GetResourcePolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetPolicyNotFoundException([NotNullWhen(true)] out PolicyNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourcePolicyRequest` | `src/AmazonCloudwatch/Requests/PolicyApi/GetResourcePolicyRequest.cs` |
| `GetResourcePolicyResponse` | `src/AmazonCloudwatch/Models/GetResourcePolicyResponse.cs` |
| `GetResourcePolicyError` | `src/AmazonCloudwatch/Errors/GetResourcePolicyError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `PolicyNotFoundException` | `src/AmazonCloudwatch/Models/PolicyNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### PutResourcePolicy

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `RumPutResourcePolicyResponse`
- **Result**: `Task<ApiResult<RumPutResourcePolicyResponse, PutResourcePolicyError>> PutResourcePolicyAsResult(PutResourcePolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutResourcePolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetInvalidPolicyRevisionIdException([NotNullWhen(true)] out InvalidPolicyRevisionIdException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicyOperationRequest` | `src/AmazonCloudwatch/Requests/PolicyApi/PutResourcePolicyOperationRequest.cs` |
| `AppmonitorPolicyRequest` | `src/AmazonCloudwatch/Models/AppmonitorPolicyRequest.cs` |
| `RumPutResourcePolicyResponse` | `src/AmazonCloudwatch/Models/RumPutResourcePolicyResponse.cs` |
| `PutResourcePolicyError` | `src/AmazonCloudwatch/Errors/PutResourcePolicyError.cs` |
| `InvalidPolicyRevisionIdException` | `src/AmazonCloudwatch/Models/InvalidPolicyRevisionIdException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `RumConflictException` | `src/AmazonCloudwatch/Models/RumConflictException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

