<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyslogConfigurationApi — operations

Accessor: `client.SyslogConfigurationApi` · Source: `src/AmazonCloudwatch/Api/SyslogConfigurationApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteSyslogConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSyslogConfiguration(DeleteSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSyslogConfigurationError>> DeleteSyslogConfigurationAsResult(DeleteSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSyslogConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSyslogConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/SyslogConfigurationApi/DeleteSyslogConfigurationOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchSyslogConfigurationApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchSyslogConfigurationApi.cs` |
| `DeleteSyslogConfigurationError` | `src/AmazonCloudwatch/Errors/DeleteSyslogConfigurationError.cs` |

### ListSyslogConfigurations

- **Auth**: `options.Sigv4`
- **Signature**: `ListSyslogConfigurations(ListSyslogConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListSyslogConfigurationsError>> ListSyslogConfigurationsAsResult(ListSyslogConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSyslogConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSyslogConfigurationsOperationRequest` | `src/AmazonCloudwatch/Requests/SyslogConfigurationApi/ListSyslogConfigurationsOperationRequest.cs` |
| `XAmzTargetListSyslogConfigurations` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListSyslogConfigurations.cs` |
| `ListSyslogConfigurationsError` | `src/AmazonCloudwatch/Errors/ListSyslogConfigurationsError.cs` |

### PutSyslogConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `PutSyslogConfiguration(PutSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutSyslogConfigurationError>> PutSyslogConfigurationAsResult(PutSyslogConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutSyslogConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutSyslogConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/SyslogConfigurationApi/PutSyslogConfigurationOperationRequest.cs` |
| `XAmzTargetPutSyslogConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutSyslogConfiguration.cs` |
| `PutSyslogConfigurationError` | `src/AmazonCloudwatch/Errors/PutSyslogConfigurationError.cs` |

