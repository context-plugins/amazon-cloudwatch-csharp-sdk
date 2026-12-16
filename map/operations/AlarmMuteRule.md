<!-- Generated file — do not edit; regenerated with the SDK. -->

# AlarmMuteRule — operations

Accessor: `client.AlarmMuteRule` · Source: `src/AmazonCloudwatch/Api/AlarmMuteRule.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAlarmMuteRule

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAlarmMuteRule(DeleteAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DeleteAlarmMuteRuleAsResult(DeleteAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DeleteAlarmMuteRuleRequest` | `src/AmazonCloudwatch/Requests/AlarmMuteRule/DeleteAlarmMuteRuleRequest.cs` |
| `XAmzTargetAmazonCloudWatchAlarmMuteRuleApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchAlarmMuteRuleApi.cs` |

### GetAlarmMuteRule

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAlarmMuteRule(GetAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetAlarmMuteRuleError>> GetAlarmMuteRuleAsResult(GetAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAlarmMuteRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAlarmMuteRuleRequest` | `src/AmazonCloudwatch/Requests/AlarmMuteRule/GetAlarmMuteRuleRequest.cs` |
| `XAmzTargetGetAlarmMuteRule` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetAlarmMuteRule.cs` |
| `GetAlarmMuteRuleError` | `src/AmazonCloudwatch/Errors/GetAlarmMuteRuleError.cs` |

### ListAlarmMuteRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAlarmMuteRules(ListAlarmMuteRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAlarmMuteRulesError>> ListAlarmMuteRulesAsResult(ListAlarmMuteRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAlarmMuteRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAlarmMuteRulesRequest` | `src/AmazonCloudwatch/Requests/AlarmMuteRule/ListAlarmMuteRulesRequest.cs` |
| `XAmzTargetListAlarmMuteRules` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListAlarmMuteRules.cs` |
| `ListAlarmMuteRulesError` | `src/AmazonCloudwatch/Errors/ListAlarmMuteRulesError.cs` |

### PutAlarmMuteRule

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutAlarmMuteRule(PutAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutAlarmMuteRuleError>> PutAlarmMuteRuleAsResult(PutAlarmMuteRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutAlarmMuteRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAlarmMuteRuleRequest` | `src/AmazonCloudwatch/Requests/AlarmMuteRule/PutAlarmMuteRuleRequest.cs` |
| `XAmzTargetPutAlarmMuteRule` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutAlarmMuteRule.cs` |
| `PutAlarmMuteRuleError` | `src/AmazonCloudwatch/Errors/PutAlarmMuteRuleError.cs` |

