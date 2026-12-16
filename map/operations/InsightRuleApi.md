<!-- Generated file — do not edit; regenerated with the SDK. -->

# InsightRuleApi — operations

Accessor: `client.InsightRuleApi` · Source: `src/AmazonCloudwatch/Api/InsightRuleApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteInsightRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInsightRules(DeleteInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteInsightRulesError>> DeleteInsightRulesAsResult(DeleteInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInsightRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInsightRulesRequest` | `src/AmazonCloudwatch/Requests/InsightRuleApi/DeleteInsightRulesRequest.cs` |
| `XAmzTargetAmazonCloudWatchInsightRuleApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchInsightRuleApi.cs` |
| `DeleteInsightRulesError` | `src/AmazonCloudwatch/Errors/DeleteInsightRulesError.cs` |

### DescribeInsightRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeInsightRules(DescribeInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeInsightRulesError>> DescribeInsightRulesAsResult(DescribeInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeInsightRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeInsightRulesRequest` | `src/AmazonCloudwatch/Requests/InsightRuleApi/DescribeInsightRulesRequest.cs` |
| `XAmzTargetDescribeInsightRules` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeInsightRules.cs` |
| `DescribeInsightRulesError` | `src/AmazonCloudwatch/Errors/DescribeInsightRulesError.cs` |

### DisableInsightRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisableInsightRules(DisableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableInsightRulesError>> DisableInsightRulesAsResult(DisableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableInsightRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableInsightRulesRequest` | `src/AmazonCloudwatch/Requests/InsightRuleApi/DisableInsightRulesRequest.cs` |
| `XAmzTargetDisableInsightRules` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDisableInsightRules.cs` |
| `DisableInsightRulesError` | `src/AmazonCloudwatch/Errors/DisableInsightRulesError.cs` |

### EnableInsightRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `EnableInsightRules(EnableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableInsightRulesError>> EnableInsightRulesAsResult(EnableInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableInsightRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableInsightRulesRequest` | `src/AmazonCloudwatch/Requests/InsightRuleApi/EnableInsightRulesRequest.cs` |
| `XAmzTargetEnableInsightRules` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetEnableInsightRules.cs` |
| `EnableInsightRulesError` | `src/AmazonCloudwatch/Errors/EnableInsightRulesError.cs` |

### PutInsightRule

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutInsightRule(PutInsightRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutInsightRuleError>> PutInsightRuleAsResult(PutInsightRuleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutInsightRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutInsightRuleRequest` | `src/AmazonCloudwatch/Requests/InsightRuleApi/PutInsightRuleRequest.cs` |
| `XAmzTargetPutInsightRule` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutInsightRule.cs` |
| `PutInsightRuleError` | `src/AmazonCloudwatch/Errors/PutInsightRuleError.cs` |

