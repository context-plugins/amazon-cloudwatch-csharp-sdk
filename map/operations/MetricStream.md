<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetricStream — operations

Accessor: `client.MetricStream` · Source: `src/AmazonCloudwatch/Api/MetricStream.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteMetricStream

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteMetricStream(DeleteMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteMetricStreamError>> DeleteMetricStreamAsResult(DeleteMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteMetricStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteMetricStreamRequest` | `src/AmazonCloudwatch/Requests/MetricStream/DeleteMetricStreamRequest.cs` |
| `XAmzTargetAmazonCloudWatchMetricStreamApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchMetricStreamApi.cs` |
| `DeleteMetricStreamError` | `src/AmazonCloudwatch/Errors/DeleteMetricStreamError.cs` |

### GetMetricStream

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricStream(GetMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMetricStreamError>> GetMetricStreamAsResult(GetMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricStreamRequest` | `src/AmazonCloudwatch/Requests/MetricStream/GetMetricStreamRequest.cs` |
| `XAmzTargetGetMetricStream` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetMetricStream.cs` |
| `GetMetricStreamError` | `src/AmazonCloudwatch/Errors/GetMetricStreamError.cs` |

### ListMetricStreams

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListMetricStreams(ListMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListMetricStreamsError>> ListMetricStreamsAsResult(ListMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListMetricStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListMetricStreamsRequest` | `src/AmazonCloudwatch/Requests/MetricStream/ListMetricStreamsRequest.cs` |
| `XAmzTargetListMetricStreams` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListMetricStreams.cs` |
| `ListMetricStreamsError` | `src/AmazonCloudwatch/Errors/ListMetricStreamsError.cs` |

### PutMetricStream

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutMetricStream(PutMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutMetricStreamError>> PutMetricStreamAsResult(PutMetricStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetricStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetricStreamRequest` | `src/AmazonCloudwatch/Requests/MetricStream/PutMetricStreamRequest.cs` |
| `XAmzTargetPutMetricStream` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutMetricStream.cs` |
| `PutMetricStreamError` | `src/AmazonCloudwatch/Errors/PutMetricStreamError.cs` |

### StartMetricStreams

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartMetricStreams(StartMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMetricStreamsError>> StartMetricStreamsAsResult(StartMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMetricStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMetricStreamsRequest` | `src/AmazonCloudwatch/Requests/MetricStream/StartMetricStreamsRequest.cs` |
| `XAmzTargetStartMetricStreams` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStartMetricStreams.cs` |
| `StartMetricStreamsError` | `src/AmazonCloudwatch/Errors/StartMetricStreamsError.cs` |

### StopMetricStreams

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopMetricStreams(StopMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopMetricStreamsError>> StopMetricStreamsAsResult(StopMetricStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopMetricStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopMetricStreamsRequest` | `src/AmazonCloudwatch/Requests/MetricStream/StopMetricStreamsRequest.cs` |
| `XAmzTargetStopMetricStreams` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStopMetricStreams.cs` |
| `StopMetricStreamsError` | `src/AmazonCloudwatch/Errors/StopMetricStreamsError.cs` |

