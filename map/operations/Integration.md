<!-- Generated file — do not edit; regenerated with the SDK. -->

# Integration — operations

Accessor: `client.Integration` · Source: `src/AmazonCloudwatch/Api/Integration.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIntegration(DeleteIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteIntegrationError>> DeleteIntegrationAsResult(DeleteIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntegrationOperationRequest` | `src/AmazonCloudwatch/Requests/Integration/DeleteIntegrationOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchIntegrationApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchIntegrationApi.cs` |
| `DeleteIntegrationError` | `src/AmazonCloudwatch/Errors/DeleteIntegrationError.cs` |

### GetIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `GetIntegration(GetIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetIntegrationError>> GetIntegrationAsResult(GetIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntegrationOperationRequest` | `src/AmazonCloudwatch/Requests/Integration/GetIntegrationOperationRequest.cs` |
| `XAmzTargetGetIntegration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetIntegration.cs` |
| `GetIntegrationError` | `src/AmazonCloudwatch/Errors/GetIntegrationError.cs` |

### ListIntegrations

- **Auth**: `options.Sigv4`
- **Signature**: `ListIntegrations(ListIntegrationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListIntegrationsError>> ListIntegrationsAsResult(ListIntegrationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListIntegrationsOperationRequest` | `src/AmazonCloudwatch/Requests/Integration/ListIntegrationsOperationRequest.cs` |
| `XAmzTargetListIntegrations` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListIntegrations.cs` |
| `ListIntegrationsError` | `src/AmazonCloudwatch/Errors/ListIntegrationsError.cs` |

### PutIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `PutIntegration(PutIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutIntegrationError>> PutIntegrationAsResult(PutIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutIntegrationOperationRequest` | `src/AmazonCloudwatch/Requests/Integration/PutIntegrationOperationRequest.cs` |
| `XAmzTargetPutIntegration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutIntegration.cs` |
| `PutIntegrationError` | `src/AmazonCloudwatch/Errors/PutIntegrationError.cs` |

