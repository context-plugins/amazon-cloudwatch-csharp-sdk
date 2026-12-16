<!-- Generated file — do not edit; regenerated with the SDK. -->

# LogPatternApi — operations

Accessor: `client.LogPatternApi` · Source: `src/AmazonCloudwatch/Api/LogPatternApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLogPattern

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateLogPattern(CreateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLogPatternError>> CreateLogPatternAsResult(CreateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLogPatternError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLogPatternOperationRequest` | `src/AmazonCloudwatch/Requests/LogPatternApi/CreateLogPatternOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchLogPatternApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchLogPatternApi.cs` |
| `CreateLogPatternError` | `src/AmazonCloudwatch/Errors/CreateLogPatternError.cs` |

### DeleteLogPattern

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLogPattern(DeleteLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLogPatternError>> DeleteLogPatternAsResult(DeleteLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLogPatternError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLogPatternOperationRequest` | `src/AmazonCloudwatch/Requests/LogPatternApi/DeleteLogPatternOperationRequest.cs` |
| `XAmzTargetDeleteLogPattern` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteLogPattern.cs` |
| `DeleteLogPatternError` | `src/AmazonCloudwatch/Errors/DeleteLogPatternError.cs` |

### DescribeLogPattern

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLogPattern(DescribeLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLogPatternError>> DescribeLogPatternAsResult(DescribeLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLogPatternError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLogPatternOperationRequest` | `src/AmazonCloudwatch/Requests/LogPatternApi/DescribeLogPatternOperationRequest.cs` |
| `XAmzTargetDescribeLogPattern` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeLogPattern.cs` |
| `DescribeLogPatternError` | `src/AmazonCloudwatch/Errors/DescribeLogPatternError.cs` |

### ListLogPatterns

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListLogPatterns(ListLogPatternsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListLogPatternsError>> ListLogPatternsAsResult(ListLogPatternsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLogPatternsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLogPatternsOperationRequest` | `src/AmazonCloudwatch/Requests/LogPatternApi/ListLogPatternsOperationRequest.cs` |
| `XAmzTargetListLogPatterns` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListLogPatterns.cs` |
| `ListLogPatternsError` | `src/AmazonCloudwatch/Errors/ListLogPatternsError.cs` |

### UpdateLogPattern

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLogPattern(UpdateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateLogPatternError>> UpdateLogPatternAsResult(UpdateLogPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLogPatternError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLogPatternOperationRequest` | `src/AmazonCloudwatch/Requests/LogPatternApi/UpdateLogPatternOperationRequest.cs` |
| `XAmzTargetUpdateLogPattern` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateLogPattern.cs` |
| `UpdateLogPatternError` | `src/AmazonCloudwatch/Errors/UpdateLogPatternError.cs` |

