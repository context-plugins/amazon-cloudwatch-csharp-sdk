<!-- Generated file — do not edit; regenerated with the SDK. -->

# Component — operations

Accessor: `client.Component` · Source: `src/AmazonCloudwatch/Api/Component.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateComponent

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateComponent(CreateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateComponentError>> CreateComponentAsResult(CreateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateComponentOperationRequest` | `src/AmazonCloudwatch/Requests/Component/CreateComponentOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchComponentApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchComponentApi.cs` |
| `CreateComponentError` | `src/AmazonCloudwatch/Errors/CreateComponentError.cs` |

### DeleteComponent

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteComponent(DeleteComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteComponentError>> DeleteComponentAsResult(DeleteComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteComponentOperationRequest` | `src/AmazonCloudwatch/Requests/Component/DeleteComponentOperationRequest.cs` |
| `XAmzTargetDeleteComponent` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteComponent.cs` |
| `DeleteComponentError` | `src/AmazonCloudwatch/Errors/DeleteComponentError.cs` |

### DescribeComponent

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeComponent(DescribeComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeComponentError>> DescribeComponentAsResult(DescribeComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComponentOperationRequest` | `src/AmazonCloudwatch/Requests/Component/DescribeComponentOperationRequest.cs` |
| `XAmzTargetDescribeComponent` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeComponent.cs` |
| `DescribeComponentError` | `src/AmazonCloudwatch/Errors/DescribeComponentError.cs` |

### ListComponents

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListComponents(ListComponentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListComponentsError>> ListComponentsAsResult(ListComponentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListComponentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListComponentsOperationRequest` | `src/AmazonCloudwatch/Requests/Component/ListComponentsOperationRequest.cs` |
| `XAmzTargetListComponents` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListComponents.cs` |
| `ListComponentsError` | `src/AmazonCloudwatch/Errors/ListComponentsError.cs` |

### UpdateComponent

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateComponent(UpdateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateComponentError>> UpdateComponentAsResult(UpdateComponentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateComponentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateComponentOperationRequest` | `src/AmazonCloudwatch/Requests/Component/UpdateComponentOperationRequest.cs` |
| `XAmzTargetUpdateComponent` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateComponent.cs` |
| `UpdateComponentError` | `src/AmazonCloudwatch/Errors/UpdateComponentError.cs` |

