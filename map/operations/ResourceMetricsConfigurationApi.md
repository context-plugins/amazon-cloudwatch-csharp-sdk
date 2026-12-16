<!-- Generated file — do not edit; regenerated with the SDK. -->

# ResourceMetricsConfigurationApi — operations

Accessor: `client.ResourceMetricsConfigurationApi` · Source: `src/AmazonCloudwatch/Api/ResourceMetricsConfigurationApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateResourceMetricsConfiguration

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateResourceMetricsConfiguration(CreateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateResourceMetricsConfigurationError>> CreateResourceMetricsConfigurationAsResult(CreateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateResourceMetricsConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateResourceMetricsConfigurationRequest` | `src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/CreateResourceMetricsConfigurationRequest.cs` |
| `XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchResourceMetricsConfigurationApi.cs` |
| `CreateResourceMetricsConfigurationError` | `src/AmazonCloudwatch/Errors/CreateResourceMetricsConfigurationError.cs` |

### DeleteResourceMetricsConfiguration

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteResourceMetricsConfiguration(DeleteResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteResourceMetricsConfigurationError>> DeleteResourceMetricsConfigurationAsResult(DeleteResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteResourceMetricsConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteResourceMetricsConfigurationRequest` | `src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/DeleteResourceMetricsConfigurationRequest.cs` |
| `XAmzTargetDeleteResourceMetricsConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteResourceMetricsConfiguration.cs` |
| `DeleteResourceMetricsConfigurationError` | `src/AmazonCloudwatch/Errors/DeleteResourceMetricsConfigurationError.cs` |

### GetResourceMetricsConfiguration

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetResourceMetricsConfiguration(GetResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetResourceMetricsConfigurationError>> GetResourceMetricsConfigurationAsResult(GetResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetResourceMetricsConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceMetricsConfigurationRequest` | `src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/GetResourceMetricsConfigurationRequest.cs` |
| `XAmzTargetGetResourceMetricsConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetResourceMetricsConfiguration.cs` |
| `GetResourceMetricsConfigurationError` | `src/AmazonCloudwatch/Errors/GetResourceMetricsConfigurationError.cs` |

### UpdateResourceMetricsConfiguration

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateResourceMetricsConfiguration(UpdateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateResourceMetricsConfigurationError>> UpdateResourceMetricsConfigurationAsResult(UpdateResourceMetricsConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateResourceMetricsConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateResourceMetricsConfigurationRequest` | `src/AmazonCloudwatch/Requests/ResourceMetricsConfigurationApi/UpdateResourceMetricsConfigurationRequest.cs` |
| `XAmzTargetUpdateResourceMetricsConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateResourceMetricsConfiguration.cs` |
| `UpdateResourceMetricsConfigurationError` | `src/AmazonCloudwatch/Errors/UpdateResourceMetricsConfigurationError.cs` |

