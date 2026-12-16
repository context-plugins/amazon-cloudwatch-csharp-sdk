<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourcePolicyApi — operations

Accessor: `client.ResourcePolicyApi` · Source: `src/AmazonCloudwatch/Api/ResourcePolicyApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteResourcePolicy2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourcePolicy2(DeleteResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteResourcePolicy2Error>> DeleteResourcePolicy2AsResult(DeleteResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourcePolicy2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourcePolicy2Request` | `src/AmazonCloudwatch/Requests/ResourcePolicyApi/DeleteResourcePolicy2Request.cs` |
| `XAmzTargetAmazonCloudWatchResourcePolicyApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchResourcePolicyApi.cs` |
| `DeleteResourcePolicy2Error` | `src/AmazonCloudwatch/Errors/DeleteResourcePolicy2Error.cs` |

### DescribeResourcePolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeResourcePolicies(DescribeResourcePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeResourcePoliciesError>> DescribeResourcePoliciesAsResult(DescribeResourcePoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeResourcePoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeResourcePoliciesOperationRequest` | `src/AmazonCloudwatch/Requests/ResourcePolicyApi/DescribeResourcePoliciesOperationRequest.cs` |
| `XAmzTargetDescribeResourcePolicies` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeResourcePolicies.cs` |
| `DescribeResourcePoliciesError` | `src/AmazonCloudwatch/Errors/DescribeResourcePoliciesError.cs` |

### PutResourcePolicy2

- **Auth**: `options.Sigv4`
- **Signature**: `PutResourcePolicy2(PutResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutResourcePolicy2Error>> PutResourcePolicy2AsResult(PutResourcePolicy2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutResourcePolicy2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutResourcePolicy2Request` | `src/AmazonCloudwatch/Requests/ResourcePolicyApi/PutResourcePolicy2Request.cs` |
| `XAmzTargetPutResourcePolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutResourcePolicy.cs` |
| `PutResourcePolicy2Error` | `src/AmazonCloudwatch/Errors/PutResourcePolicy2Error.cs` |

