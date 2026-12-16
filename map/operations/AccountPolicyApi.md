<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccountPolicyApi — operations

Accessor: `client.AccountPolicyApi` · Source: `src/AmazonCloudwatch/Api/AccountPolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccountPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccountPolicy(DeleteAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAccountPolicyError>> DeleteAccountPolicyAsResult(DeleteAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAccountPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccountPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/AccountPolicyApi/DeleteAccountPolicyOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonCloudwatch/Models/Enums/XAmzTarget.cs` |
| `DeleteAccountPolicyError` | `src/AmazonCloudwatch/Errors/DeleteAccountPolicyError.cs` |

### DescribeAccountPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccountPolicies(DescribeAccountPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAccountPoliciesError>> DescribeAccountPoliciesAsResult(DescribeAccountPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAccountPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAccountPoliciesOperationRequest` | `src/AmazonCloudwatch/Requests/AccountPolicyApi/DescribeAccountPoliciesOperationRequest.cs` |
| `XAmzTargetDescribeAccountPolicies` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeAccountPolicies.cs` |
| `DescribeAccountPoliciesError` | `src/AmazonCloudwatch/Errors/DescribeAccountPoliciesError.cs` |

### PutAccountPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutAccountPolicy(PutAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAccountPolicyError>> PutAccountPolicyAsResult(PutAccountPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAccountPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccountPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/AccountPolicyApi/PutAccountPolicyOperationRequest.cs` |
| `XAmzTargetPutAccountPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutAccountPolicy.cs` |
| `PutAccountPolicyError` | `src/AmazonCloudwatch/Errors/PutAccountPolicyError.cs` |

