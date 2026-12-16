<!-- Generated file — do not edit; regenerated with the SDK. -->

# Alarms — operations

Accessor: `client.Alarms` · Source: `src/AmazonCloudwatch/Api/Alarms.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAlarms

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAlarms(DeleteAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteAlarmsError>> DeleteAlarmsAsResult(DeleteAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteAlarmsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAlarmsRequest` | `src/AmazonCloudwatch/Requests/Alarms/DeleteAlarmsRequest.cs` |
| `XAmzTargetAmazonCloudWatchAlarmsApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchAlarmsApi.cs` |
| `DeleteAlarmsError` | `src/AmazonCloudwatch/Errors/DeleteAlarmsError.cs` |

### DescribeAlarms

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAlarms(DescribeAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAlarmsError>> DescribeAlarmsAsResult(DescribeAlarmsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAlarmsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAlarmsRequest` | `src/AmazonCloudwatch/Requests/Alarms/DescribeAlarmsRequest.cs` |
| `XAmzTargetDescribeAlarms` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeAlarms.cs` |
| `DescribeAlarmsError` | `src/AmazonCloudwatch/Errors/DescribeAlarmsError.cs` |

### DescribeAlarmsForMetric

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAlarmsForMetric(DescribeAlarmsForMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeAlarmsForMetricAsResult(DescribeAlarmsForMetricRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeAlarmsForMetricRequest` | `src/AmazonCloudwatch/Requests/Alarms/DescribeAlarmsForMetricRequest.cs` |
| `XAmzTargetDescribeAlarmsForMetric` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeAlarmsForMetric.cs` |

### PutMetricAlarm

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutMetricAlarm(PutMetricAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutMetricAlarmError>> PutMetricAlarmAsResult(PutMetricAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetricAlarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetricAlarmRequest` | `src/AmazonCloudwatch/Requests/Alarms/PutMetricAlarmRequest.cs` |
| `XAmzTargetPutMetricAlarm` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutMetricAlarm.cs` |
| `PutMetricAlarmError` | `src/AmazonCloudwatch/Errors/PutMetricAlarmError.cs` |

