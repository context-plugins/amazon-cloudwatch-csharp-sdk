<!-- Generated file — do not edit; regenerated with the SDK. -->

# ProblemApi — operations

Accessor: `client.ProblemApi` · Source: `src/AmazonCloudwatch/Api/ProblemApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DescribeProblem

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProblem(DescribeProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeProblemError>> DescribeProblemAsResult(DescribeProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeProblemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProblemOperationRequest` | `src/AmazonCloudwatch/Requests/ProblemApi/DescribeProblemOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchProblemApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchProblemApi.cs` |
| `DescribeProblemError` | `src/AmazonCloudwatch/Errors/DescribeProblemError.cs` |

### ListProblems

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListProblems(ListProblemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListProblemsError>> ListProblemsAsResult(ListProblemsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListProblemsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProblemsOperationRequest` | `src/AmazonCloudwatch/Requests/ProblemApi/ListProblemsOperationRequest.cs` |
| `XAmzTargetListProblems` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListProblems.cs` |
| `ListProblemsError` | `src/AmazonCloudwatch/Errors/ListProblemsError.cs` |

### UpdateProblem

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateProblem(UpdateProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateProblemError>> UpdateProblemAsResult(UpdateProblemOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateProblemError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateProblemOperationRequest` | `src/AmazonCloudwatch/Requests/ProblemApi/UpdateProblemOperationRequest.cs` |
| `XAmzTargetUpdateProblem` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateProblem.cs` |
| `UpdateProblemError` | `src/AmazonCloudwatch/Errors/UpdateProblemError.cs` |

