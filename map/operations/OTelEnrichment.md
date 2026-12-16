<!-- Generated file — do not edit; regenerated with the SDK. -->

# OTelEnrichment — operations

Accessor: `client.OTelEnrichment` · Source: `src/AmazonCloudwatch/Api/OTelEnrichment.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetOTelEnrichment

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetOTelEnrichment(GetOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetOTelEnrichmentAsResult(GetOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetOTelEnrichmentRequest` | `src/AmazonCloudwatch/Requests/OTelEnrichment/GetOTelEnrichmentRequest.cs` |
| `XAmzTargetAmazonCloudWatchOTelEnrichmentApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchOTelEnrichmentApi.cs` |

### StartOTelEnrichment

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartOTelEnrichment(StartOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartOTelEnrichmentError>> StartOTelEnrichmentAsResult(StartOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartOTelEnrichmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartOTelEnrichmentRequest` | `src/AmazonCloudwatch/Requests/OTelEnrichment/StartOTelEnrichmentRequest.cs` |
| `XAmzTargetStartOTelEnrichment` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStartOTelEnrichment.cs` |
| `StartOTelEnrichmentError` | `src/AmazonCloudwatch/Errors/StartOTelEnrichmentError.cs` |

### StopOTelEnrichment

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopOTelEnrichment(StopOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> StopOTelEnrichmentAsResult(StopOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `StopOTelEnrichmentRequest` | `src/AmazonCloudwatch/Requests/OTelEnrichment/StopOTelEnrichmentRequest.cs` |
| `XAmzTargetStopOTelEnrichment` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStopOTelEnrichment.cs` |

### UpdateOTelEnrichment

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateOTelEnrichment(UpdateOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateOTelEnrichmentError>> UpdateOTelEnrichmentAsResult(UpdateOTelEnrichmentRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateOTelEnrichmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateOTelEnrichmentRequest` | `src/AmazonCloudwatch/Requests/OTelEnrichment/UpdateOTelEnrichmentRequest.cs` |
| `XAmzTargetUpdateOTelEnrichment` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateOTelEnrichment.cs` |
| `UpdateOTelEnrichmentError` | `src/AmazonCloudwatch/Errors/UpdateOTelEnrichmentError.cs` |

