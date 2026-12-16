<!-- Generated file — do not edit; regenerated with the SDK. -->

# Application — operations

Accessor: `client.Application` · Source: `src/AmazonCloudwatch/Api/Application.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApplication

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateApplication(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateApplicationError>> CreateApplicationAsResult(CreateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApplicationOperationRequest` | `src/AmazonCloudwatch/Requests/Application/CreateApplicationOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchApplicationApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchApplicationApi.cs` |
| `CreateApplicationError` | `src/AmazonCloudwatch/Errors/CreateApplicationError.cs` |

### DeleteApplication

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApplication(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteApplicationError>> DeleteApplicationAsResult(DeleteApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApplicationOperationRequest` | `src/AmazonCloudwatch/Requests/Application/DeleteApplicationOperationRequest.cs` |
| `XAmzTargetDeleteApplication` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteApplication.cs` |
| `DeleteApplicationError` | `src/AmazonCloudwatch/Errors/DeleteApplicationError.cs` |

### DescribeApplication

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApplication(DescribeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeApplicationError>> DescribeApplicationAsResult(DescribeApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApplicationOperationRequest` | `src/AmazonCloudwatch/Requests/Application/DescribeApplicationOperationRequest.cs` |
| `XAmzTargetDescribeApplication` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeApplication.cs` |
| `DescribeApplicationError` | `src/AmazonCloudwatch/Errors/DescribeApplicationError.cs` |

### ListApplications

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListApplications(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListApplicationsError>> ListApplicationsAsResult(ListApplicationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListApplicationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApplicationsOperationRequest` | `src/AmazonCloudwatch/Requests/Application/ListApplicationsOperationRequest.cs` |
| `XAmzTargetListApplications` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListApplications.cs` |
| `ListApplicationsError` | `src/AmazonCloudwatch/Errors/ListApplicationsError.cs` |

### UpdateApplication

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApplication(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateApplicationError>> UpdateApplicationAsResult(UpdateApplicationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateApplicationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApplicationOperationRequest` | `src/AmazonCloudwatch/Requests/Application/UpdateApplicationOperationRequest.cs` |
| `XAmzTargetUpdateApplication` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateApplication.cs` |
| `UpdateApplicationError` | `src/AmazonCloudwatch/Errors/UpdateApplicationError.cs` |

