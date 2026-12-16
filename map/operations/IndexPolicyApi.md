<!-- Generated file — do not edit; regenerated with the SDK. -->

# IndexPolicyApi — operations

Accessor: `client.IndexPolicyApi` · Source: `src/AmazonCloudwatch/Api/IndexPolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteIndexPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIndexPolicy(DeleteIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteIndexPolicyError>> DeleteIndexPolicyAsResult(DeleteIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIndexPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIndexPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/IndexPolicyApi/DeleteIndexPolicyOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchIndexPolicyApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchIndexPolicyApi.cs` |
| `DeleteIndexPolicyError` | `src/AmazonCloudwatch/Errors/DeleteIndexPolicyError.cs` |

### DescribeIndexPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIndexPolicies(DescribeIndexPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeIndexPoliciesError>> DescribeIndexPoliciesAsResult(DescribeIndexPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeIndexPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIndexPoliciesOperationRequest` | `src/AmazonCloudwatch/Requests/IndexPolicyApi/DescribeIndexPoliciesOperationRequest.cs` |
| `XAmzTargetDescribeIndexPolicies` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeIndexPolicies.cs` |
| `DescribeIndexPoliciesError` | `src/AmazonCloudwatch/Errors/DescribeIndexPoliciesError.cs` |

### PutIndexPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutIndexPolicy(PutIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutIndexPolicyError>> PutIndexPolicyAsResult(PutIndexPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutIndexPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutIndexPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/IndexPolicyApi/PutIndexPolicyOperationRequest.cs` |
| `XAmzTargetPutIndexPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutIndexPolicy.cs` |
| `PutIndexPolicyError` | `src/AmazonCloudwatch/Errors/PutIndexPolicyError.cs` |

