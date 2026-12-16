<!-- Generated file — do not edit; regenerated with the SDK. -->

# DataProtectionPolicy — operations

Accessor: `client.DataProtectionPolicy` · Source: `src/AmazonCloudwatch/Api/DataProtectionPolicy.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDataProtectionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDataProtectionPolicy(DeleteDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteDataProtectionPolicyError>> DeleteDataProtectionPolicyAsResult(DeleteDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteDataProtectionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDataProtectionPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/DataProtectionPolicy/DeleteDataProtectionPolicyOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchDataProtectionPolicyApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchDataProtectionPolicyApi.cs` |
| `DeleteDataProtectionPolicyError` | `src/AmazonCloudwatch/Errors/DeleteDataProtectionPolicyError.cs` |

### GetDataProtectionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetDataProtectionPolicy(GetDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDataProtectionPolicyError>> GetDataProtectionPolicyAsResult(GetDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDataProtectionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDataProtectionPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/DataProtectionPolicy/GetDataProtectionPolicyOperationRequest.cs` |
| `XAmzTargetGetDataProtectionPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDataProtectionPolicy.cs` |
| `GetDataProtectionPolicyError` | `src/AmazonCloudwatch/Errors/GetDataProtectionPolicyError.cs` |

### PutDataProtectionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutDataProtectionPolicy(PutDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDataProtectionPolicyError>> PutDataProtectionPolicyAsResult(PutDataProtectionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDataProtectionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDataProtectionPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/DataProtectionPolicy/PutDataProtectionPolicyOperationRequest.cs` |
| `XAmzTargetPutDataProtectionPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDataProtectionPolicy.cs` |
| `PutDataProtectionPolicyError` | `src/AmazonCloudwatch/Errors/PutDataProtectionPolicyError.cs` |

