<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonCloudwatchApi — operations

Accessor: `client.AmazonCloudwatchApi` · Source: `src/AmazonCloudwatch/Api/AmazonCloudwatchApi.cs` · 28 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateDatasetKmsKey

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateDatasetKmsKey(AssociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateDatasetKmsKeyError>> AssociateDatasetKmsKeyAsResult(AssociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateDatasetKmsKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateDatasetKmsKeyRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/AssociateDatasetKmsKeyRequest.cs` |
| `XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchAmazonCloudwatchApiApi.cs` |
| `AssociateDatasetKmsKeyError` | `src/AmazonCloudwatch/Errors/AssociateDatasetKmsKeyError.cs` |

### DescribeAlarmContributors

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAlarmContributors(DescribeAlarmContributorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAlarmContributorsError>> DescribeAlarmContributorsAsResult(DescribeAlarmContributorsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAlarmContributorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAlarmContributorsRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DescribeAlarmContributorsRequest.cs` |
| `XAmzTargetDescribeAlarmContributors` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeAlarmContributors.cs` |
| `DescribeAlarmContributorsError` | `src/AmazonCloudwatch/Errors/DescribeAlarmContributorsError.cs` |

### DescribeAlarmHistory

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAlarmHistory(DescribeAlarmHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeAlarmHistoryError>> DescribeAlarmHistoryAsResult(DescribeAlarmHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeAlarmHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAlarmHistoryRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DescribeAlarmHistoryRequest.cs` |
| `XAmzTargetDescribeAlarmHistory` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeAlarmHistory.cs` |
| `DescribeAlarmHistoryError` | `src/AmazonCloudwatch/Errors/DescribeAlarmHistoryError.cs` |

### DisableAlarmActions

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisableAlarmActions(DisableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DisableAlarmActionsAsResult(DisableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DisableAlarmActionsRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DisableAlarmActionsRequest.cs` |
| `XAmzTargetDisableAlarmActions` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDisableAlarmActions.cs` |

### DisassociateDatasetKmsKey

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateDatasetKmsKey(DisassociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateDatasetKmsKeyError>> DisassociateDatasetKmsKeyAsResult(DisassociateDatasetKmsKeyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateDatasetKmsKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateDatasetKmsKeyRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/DisassociateDatasetKmsKeyRequest.cs` |
| `XAmzTargetDisassociateDatasetKmsKey` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDisassociateDatasetKmsKey.cs` |
| `DisassociateDatasetKmsKeyError` | `src/AmazonCloudwatch/Errors/DisassociateDatasetKmsKeyError.cs` |

### EnableAlarmActions

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `EnableAlarmActions(EnableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> EnableAlarmActionsAsResult(EnableAlarmActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `EnableAlarmActionsRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/EnableAlarmActionsRequest.cs` |
| `XAmzTargetEnableAlarmActions` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetEnableAlarmActions.cs` |

### GetDataset

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetDataset(GetDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetDatasetError>> GetDatasetAsResult(GetDatasetRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetDatasetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDatasetRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetDatasetRequest.cs` |
| `XAmzTargetGetDataset` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetDataset.cs` |
| `GetDatasetError` | `src/AmazonCloudwatch/Errors/GetDatasetError.cs` |

### GetInsightRuleReport

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInsightRuleReport(GetInsightRuleReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetInsightRuleReportError>> GetInsightRuleReportAsResult(GetInsightRuleReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInsightRuleReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInsightRuleReportRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetInsightRuleReportRequest.cs` |
| `XAmzTargetGetInsightRuleReport` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetInsightRuleReport.cs` |
| `GetInsightRuleReportError` | `src/AmazonCloudwatch/Errors/GetInsightRuleReportError.cs` |

### GetMetricData

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricData(GetMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMetricDataError>> GetMetricDataAsResult(GetMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricDataRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetMetricDataRequest.cs` |
| `XAmzTargetGetMetricData` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetMetricData.cs` |
| `GetMetricDataError` | `src/AmazonCloudwatch/Errors/GetMetricDataError.cs` |

### GetMetricStatistics

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricStatistics(GetMetricStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetMetricStatisticsError>> GetMetricStatisticsAsResult(GetMetricStatisticsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetMetricStatisticsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMetricStatisticsRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetMetricStatisticsRequest.cs` |
| `XAmzTargetGetMetricStatistics` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetMetricStatistics.cs` |
| `GetMetricStatisticsError` | `src/AmazonCloudwatch/Errors/GetMetricStatisticsError.cs` |

### GetMetricWidgetImage

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetMetricWidgetImage(GetMetricWidgetImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> GetMetricWidgetImageAsResult(GetMetricWidgetImageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `GetMetricWidgetImageRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/GetMetricWidgetImageRequest.cs` |
| `XAmzTargetGetMetricWidgetImage` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetMetricWidgetImage.cs` |

### ListManagedInsightRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListManagedInsightRules(ListManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListManagedInsightRulesError>> ListManagedInsightRulesAsResult(ListManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListManagedInsightRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListManagedInsightRulesRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListManagedInsightRulesRequest.cs` |
| `XAmzTargetListManagedInsightRules` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListManagedInsightRules.cs` |
| `ListManagedInsightRulesError` | `src/AmazonCloudwatch/Errors/ListManagedInsightRulesError.cs` |

### ListTagsForResource

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListTagsForResourceRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCloudwatch/Errors/ListTagsForResourceError.cs` |

### ListTagsForResource1

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource1(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Query params (wire ← C#)**: `ResourceArn` ← `ResourceArn`
- **Returns**: `ApplicationSignalsListTagsForResourceResponse`
- **Result**: `Task<ApiResult<ApplicationSignalsListTagsForResourceResponse, ListTagsForResource1Error>> ListTagsForResource1AsResult(ListTagsForResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResource1Request` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListTagsForResource1Request.cs` |
| `ApplicationSignalsListTagsForResourceResponse` | `src/AmazonCloudwatch/Models/ApplicationSignalsListTagsForResourceResponse.cs` |
| `ListTagsForResource1Error` | `src/AmazonCloudwatch/Errors/ListTagsForResource1Error.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApi

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApi(ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `SyntheticsListTagsForResourceResponse`
- **Result**: `Task<ApiResult<SyntheticsListTagsForResourceResponse, ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError>> ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest.cs` |
| `SyntheticsListTagsForResourceResponse` | `src/AmazonCloudwatch/Models/SyntheticsListTagsForResourceResponse.cs` |
| `ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError` | `src/AmazonCloudwatch/Errors/ListTagsForResourceAmazonCloudWatchAmazonCloudwatchApiApiError.cs` |
| `BadRequestException` | `src/AmazonCloudwatch/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonCloudwatch/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonCloudwatch/Models/TooManyRequestsException.cs` |
| `InternalFailureException` | `src/AmazonCloudwatch/Models/InternalFailureException.cs` |

### PutCompositeAlarm

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutCompositeAlarm(PutCompositeAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutCompositeAlarmError>> PutCompositeAlarmAsResult(PutCompositeAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutCompositeAlarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCompositeAlarmRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutCompositeAlarmRequest.cs` |
| `XAmzTargetPutCompositeAlarm` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutCompositeAlarm.cs` |
| `PutCompositeAlarmError` | `src/AmazonCloudwatch/Errors/PutCompositeAlarmError.cs` |

### PutLogAlarm

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutLogAlarm(PutLogAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutLogAlarmError>> PutLogAlarmAsResult(PutLogAlarmRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLogAlarmError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLogAlarmRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutLogAlarmRequest.cs` |
| `XAmzTargetPutLogAlarm` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutLogAlarm.cs` |
| `PutLogAlarmError` | `src/AmazonCloudwatch/Errors/PutLogAlarmError.cs` |

### PutManagedInsightRules

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutManagedInsightRules(PutManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutManagedInsightRulesError>> PutManagedInsightRulesAsResult(PutManagedInsightRulesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutManagedInsightRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutManagedInsightRulesRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutManagedInsightRulesRequest.cs` |
| `XAmzTargetPutManagedInsightRules` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutManagedInsightRules.cs` |
| `PutManagedInsightRulesError` | `src/AmazonCloudwatch/Errors/PutManagedInsightRulesError.cs` |

### PutMetricAlarm2

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutMetricAlarm2(PutMetricAlarm2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutMetricAlarm2Error>> PutMetricAlarm2AsResult(PutMetricAlarm2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetricAlarm2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetricAlarm2Request` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutMetricAlarm2Request.cs` |
| `XAmzTargetPutMetricAlarm` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutMetricAlarm.cs` |
| `PutMetricAlarm2Error` | `src/AmazonCloudwatch/Errors/PutMetricAlarm2Error.cs` |

### PutMetricData

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutMetricData(PutMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutMetricDataError>> PutMetricDataAsResult(PutMetricDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutMetricDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMetricDataRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/PutMetricDataRequest.cs` |
| `XAmzTargetPutMetricData` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutMetricData.cs` |
| `PutMetricDataError` | `src/AmazonCloudwatch/Errors/PutMetricDataError.cs` |

### SetAlarmState

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `SetAlarmState(SetAlarmStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, SetAlarmStateError>> SetAlarmStateAsResult(SetAlarmStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<SetAlarmStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SetAlarmStateRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/SetAlarmStateRequest.cs` |
| `XAmzTargetSetAlarmState` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetSetAlarmState.cs` |
| `SetAlarmStateError` | `src/AmazonCloudwatch/Errors/SetAlarmStateError.cs` |

### TagResource

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCloudwatch/Errors/TagResourceError.cs` |

### TagResource1

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResource1(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResource1Error>> TagResource1AsResult(TagResource1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResource1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetTooManyTagsException([NotNullWhen(true)] out TooManyTagsException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResource1Request` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResource1Request.cs` |
| `TagsRequest` | `src/AmazonCloudwatch/Models/TagsRequest.cs` |
| `TagResource1Error` | `src/AmazonCloudwatch/Errors/TagResource1Error.cs` |
| `TooManyTagsException` | `src/AmazonCloudwatch/Models/TooManyTagsException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |

### TagResourceAmazonCloudWatchAmazonCloudwatchApiApi

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAmazonCloudWatchAmazonCloudwatchApiApi(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError>> TagResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest.cs` |
| `TagsRequest` | `src/AmazonCloudwatch/Models/TagsRequest.cs` |
| `TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError` | `src/AmazonCloudwatch/Errors/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiError.cs` |
| `BadRequestException` | `src/AmazonCloudwatch/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonCloudwatch/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonCloudwatch/Models/TooManyRequestsException.cs` |
| `InternalFailureException` | `src/AmazonCloudwatch/Models/InternalFailureException.cs` |

### TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzs

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzs(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError>> TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsAsResult(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError>` — **Case A (typed)**
- **Error accessors**: `TryGetApplicationSignalsServiceQuotaExceededException([NotNullWhen(true)] out ApplicationSignalsServiceQuotaExceededException? value)` [402] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsRequest.cs` |
| `TagResourceRequest` | `src/AmazonCloudwatch/Models/TagResourceRequest.cs` |
| `TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError` | `src/AmazonCloudwatch/Errors/TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError.cs` |
| `ApplicationSignalsServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/ApplicationSignalsServiceQuotaExceededException.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### UntagResource

- **Server group**: `DefaultAmazonCloudWatchAlarmMuteRuleApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCloudwatch/Errors/UntagResourceError.cs` |

### UntagResourceAmazonCloudWatchAmazonCloudwatchApiApi

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResourceAmazonCloudWatchAmazonCloudwatchApiApi(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`, `TagKeys`
- **Query params (wire ← C#)**: `tagKeys` ← `TagKeys`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError>> UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiAsResult(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetBadRequestException([NotNullWhen(true)] out BadRequestException? value)` [400] · `TryGetNotFoundException([NotNullWhen(true)] out NotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetTooManyRequestsException([NotNullWhen(true)] out TooManyRequestsException? value)` [429] · `TryGetInternalFailureException([NotNullWhen(true)] out InternalFailureException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiRequest.cs` |
| `UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError` | `src/AmazonCloudwatch/Errors/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiError.cs` |
| `BadRequestException` | `src/AmazonCloudwatch/Models/BadRequestException.cs` |
| `NotFoundException` | `src/AmazonCloudwatch/Models/NotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `TooManyRequestsException` | `src/AmazonCloudwatch/Models/TooManyRequestsException.cs` |
| `InternalFailureException` | `src/AmazonCloudwatch/Models/InternalFailureException.cs` |

### UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPost

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPost(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError>> UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostAsResult(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError>` — **Case A (typed)**
- **Error accessors**: `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest` | `src/AmazonCloudwatch/Requests/AmazonCloudwatchApi/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostRequest.cs` |
| `UntagResourceRequest` | `src/AmazonCloudwatch/Models/UntagResourceRequest.cs` |
| `UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError` | `src/AmazonCloudwatch/Errors/UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

