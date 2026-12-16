<!-- Generated file — do not edit; regenerated with the SDK. -->

# SourceApi — operations

Accessor: `client.SourceApi` · Source: `src/AmazonCloudwatch/Api/SourceApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateSourceToS3TableIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateSourceToS3TableIntegration(AssociateSourceToS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateSourceToS3TableIntegrationError>> AssociateSourceToS3TableIntegrationAsResult(AssociateSourceToS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateSourceToS3TableIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateSourceToS3TableIntegrationOperationRequest` | `src/AmazonCloudwatch/Requests/SourceApi/AssociateSourceToS3TableIntegrationOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchSourceApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchSourceApi.cs` |
| `AssociateSourceToS3TableIntegrationError` | `src/AmazonCloudwatch/Errors/AssociateSourceToS3TableIntegrationError.cs` |

### DisassociateSourceFromS3TableIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateSourceFromS3TableIntegration(DisassociateSourceFromS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateSourceFromS3TableIntegrationError>> DisassociateSourceFromS3TableIntegrationAsResult(DisassociateSourceFromS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateSourceFromS3TableIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateSourceFromS3TableIntegrationOperationRequest` | `src/AmazonCloudwatch/Requests/SourceApi/DisassociateSourceFromS3TableIntegrationOperationRequest.cs` |
| `XAmzTargetDisassociateSourceFromS3TableIntegration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDisassociateSourceFromS3TableIntegration.cs` |
| `DisassociateSourceFromS3TableIntegrationError` | `src/AmazonCloudwatch/Errors/DisassociateSourceFromS3TableIntegrationError.cs` |

### ListSourcesForS3TableIntegration

- **Auth**: `options.Sigv4`
- **Signature**: `ListSourcesForS3TableIntegration(ListSourcesForS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSourcesForS3TableIntegrationError>> ListSourcesForS3TableIntegrationAsResult(ListSourcesForS3TableIntegrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSourcesForS3TableIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSourcesForS3TableIntegrationOperationRequest` | `src/AmazonCloudwatch/Requests/SourceApi/ListSourcesForS3TableIntegrationOperationRequest.cs` |
| `XAmzTargetListSourcesForS3TableIntegration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListSourcesForS3TableIntegration.cs` |
| `ListSourcesForS3TableIntegrationError` | `src/AmazonCloudwatch/Errors/ListSourcesForS3TableIntegrationError.cs` |

