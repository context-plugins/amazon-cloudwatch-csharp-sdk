<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudwatch/Api/Operations.cs` · 94 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AssociateKmsKey

- **Auth**: `options.Sigv4`
- **Signature**: `AssociateKmsKey(AssociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AssociateKmsKeyError>> AssociateKmsKeyAsResult(AssociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateKmsKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateKmsKeyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/AssociateKmsKeyOperationRequest.cs` |
| `XAmzTargetAssociateKmsKey` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAssociateKmsKey.cs` |
| `AssociateKmsKeyError` | `src/AmazonCloudwatch/Errors/AssociateKmsKeyError.cs` |

### AssociateResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `AssociateResource(AssociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, AssociateResourceError>> AssociateResourceAsResult(AssociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AssociateResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsServiceQuotaExceededException([NotNullWhen(true)] out SyntheticsServiceQuotaExceededException? value)` [402] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AssociateResourceRequest` | `src/AmazonCloudwatch/Requests/Operations/AssociateResourceRequest.cs` |
| `GroupAssociateRequest` | `src/AmazonCloudwatch/Models/GroupAssociateRequest.cs` |
| `AssociateResourceError` | `src/AmazonCloudwatch/Errors/AssociateResourceError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/SyntheticsServiceQuotaExceededException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### BatchDeleteInstrumentationConfigurations

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchDeleteInstrumentationConfigurations(BatchDeleteInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchDeleteInstrumentationConfigurationsResponse`
- **Result**: `Task<ApiResult<BatchDeleteInstrumentationConfigurationsResponse, BatchDeleteInstrumentationConfigurationsError>> BatchDeleteInstrumentationConfigurationsAsResult(BatchDeleteInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchDeleteInstrumentationConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchDeleteInstrumentationConfigurationsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/BatchDeleteInstrumentationConfigurationsOperationRequest.cs` |
| `BatchDeleteInstrumentationConfigurationsRequest` | `src/AmazonCloudwatch/Models/BatchDeleteInstrumentationConfigurationsRequest.cs` |
| `BatchDeleteInstrumentationConfigurationsResponse` | `src/AmazonCloudwatch/Models/BatchDeleteInstrumentationConfigurationsResponse.cs` |
| `BatchDeleteInstrumentationConfigurationsError` | `src/AmazonCloudwatch/Errors/BatchDeleteInstrumentationConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### BatchGetServiceLevelObjectiveBudgetReport

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchGetServiceLevelObjectiveBudgetReport(BatchGetServiceLevelObjectiveBudgetReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchGetServiceLevelObjectiveBudgetReportOutput`
- **Result**: `Task<ApiResult<BatchGetServiceLevelObjectiveBudgetReportOutput, BatchGetServiceLevelObjectiveBudgetReportError>> BatchGetServiceLevelObjectiveBudgetReportAsResult(BatchGetServiceLevelObjectiveBudgetReportRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchGetServiceLevelObjectiveBudgetReportError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchGetServiceLevelObjectiveBudgetReportRequest` | `src/AmazonCloudwatch/Requests/Operations/BatchGetServiceLevelObjectiveBudgetReportRequest.cs` |
| `BudgetReportRequest` | `src/AmazonCloudwatch/Models/BudgetReportRequest.cs` |
| `BatchGetServiceLevelObjectiveBudgetReportOutput` | `src/AmazonCloudwatch/Models/BatchGetServiceLevelObjectiveBudgetReportOutput.cs` |
| `BatchGetServiceLevelObjectiveBudgetReportError` | `src/AmazonCloudwatch/Errors/BatchGetServiceLevelObjectiveBudgetReportError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### BatchUpdateExclusionWindows

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `BatchUpdateExclusionWindows(BatchUpdateExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `BatchUpdateExclusionWindowsOutput`
- **Result**: `Task<ApiResult<BatchUpdateExclusionWindowsOutput, BatchUpdateExclusionWindowsApiError>> BatchUpdateExclusionWindowsAsResult(BatchUpdateExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchUpdateExclusionWindowsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchUpdateExclusionWindowsRequest` | `src/AmazonCloudwatch/Requests/Operations/BatchUpdateExclusionWindowsRequest.cs` |
| `ExclusionWindowsRequest` | `src/AmazonCloudwatch/Models/ExclusionWindowsRequest.cs` |
| `BatchUpdateExclusionWindowsOutput` | `src/AmazonCloudwatch/Models/BatchUpdateExclusionWindowsOutput.cs` |
| `BatchUpdateExclusionWindowsApiError` | `src/AmazonCloudwatch/Errors/BatchUpdateExclusionWindowsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### CreateInstrumentationConfiguration

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateInstrumentationConfiguration(CreateInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateInstrumentationConfigurationResponse`
- **Result**: `Task<ApiResult<CreateInstrumentationConfigurationResponse, CreateInstrumentationConfigurationError>> CreateInstrumentationConfigurationAsResult(CreateInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateInstrumentationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsServiceQuotaExceededException([NotNullWhen(true)] out ApplicationSignalsServiceQuotaExceededException? value)` [402] · `TryGetApplicationSignalsConflictException([NotNullWhen(true)] out ApplicationSignalsConflictException? value)` [409] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateInstrumentationConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/CreateInstrumentationConfigurationOperationRequest.cs` |
| `CreateInstrumentationConfigurationRequest` | `src/AmazonCloudwatch/Models/CreateInstrumentationConfigurationRequest.cs` |
| `CreateInstrumentationConfigurationResponse` | `src/AmazonCloudwatch/Models/CreateInstrumentationConfigurationResponse.cs` |
| `CreateInstrumentationConfigurationError` | `src/AmazonCloudwatch/Errors/CreateInstrumentationConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/ApplicationSignalsServiceQuotaExceededException.cs` |
| `ApplicationSignalsConflictException` | `src/AmazonCloudwatch/Models/ApplicationSignalsConflictException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### CreateLink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateLink(CreateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateLinkOutput`
- **Result**: `Task<ApiResult<CreateLinkOutput, CreateLinkError>> CreateLinkAsResult(CreateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamConflictException([NotNullWhen(true)] out OamConflictException? value)` [409] · `TryGetOamServiceQuotaExceededException([NotNullWhen(true)] out OamServiceQuotaExceededException? value)` [429] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/CreateLinkOperationRequest.cs` |
| `CreateLinkRequest` | `src/AmazonCloudwatch/Models/CreateLinkRequest.cs` |
| `CreateLinkOutput` | `src/AmazonCloudwatch/Models/CreateLinkOutput.cs` |
| `CreateLinkError` | `src/AmazonCloudwatch/Errors/CreateLinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamConflictException` | `src/AmazonCloudwatch/Models/OamConflictException.cs` |
| `OamServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/OamServiceQuotaExceededException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### CreateSink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateSink(CreateSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateSinkOutput`
- **Result**: `Task<ApiResult<CreateSinkOutput, CreateSinkError>> CreateSinkAsResult(CreateSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamConflictException([NotNullWhen(true)] out OamConflictException? value)` [409] · `TryGetOamServiceQuotaExceededException([NotNullWhen(true)] out OamServiceQuotaExceededException? value)` [429] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/CreateSinkOperationRequest.cs` |
| `CreateSinkRequest` | `src/AmazonCloudwatch/Models/CreateSinkRequest.cs` |
| `CreateSinkOutput` | `src/AmazonCloudwatch/Models/CreateSinkOutput.cs` |
| `CreateSinkError` | `src/AmazonCloudwatch/Errors/CreateSinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamConflictException` | `src/AmazonCloudwatch/Models/OamConflictException.cs` |
| `OamServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/OamServiceQuotaExceededException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### DeleteGroupingConfiguration

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGroupingConfiguration(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteGroupingConfigurationError>> DeleteGroupingConfigurationAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGroupingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsAccessDeniedException([NotNullWhen(true)] out ApplicationSignalsAccessDeniedException? value)` [403] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGroupingConfigurationError` | `src/AmazonCloudwatch/Errors/DeleteGroupingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsAccessDeniedException` | `src/AmazonCloudwatch/Models/ApplicationSignalsAccessDeniedException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### DeleteInstrumentationConfiguration

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteInstrumentationConfiguration(DeleteInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DeleteInstrumentationConfigurationResponse`
- **Result**: `Task<ApiResult<DeleteInstrumentationConfigurationResponse, DeleteInstrumentationConfigurationError>> DeleteInstrumentationConfigurationAsResult(DeleteInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteInstrumentationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteInstrumentationConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DeleteInstrumentationConfigurationOperationRequest.cs` |
| `DeleteInstrumentationConfigurationRequest` | `src/AmazonCloudwatch/Models/DeleteInstrumentationConfigurationRequest.cs` |
| `DeleteInstrumentationConfigurationResponse` | `src/AmazonCloudwatch/Models/DeleteInstrumentationConfigurationResponse.cs` |
| `DeleteInstrumentationConfigurationError` | `src/AmazonCloudwatch/Errors/DeleteInstrumentationConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### DeleteLink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLink(DeleteLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteLinkError>> DeleteLinkAsResult(DeleteLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DeleteLinkOperationRequest.cs` |
| `DeleteLinkRequest` | `src/AmazonCloudwatch/Models/DeleteLinkRequest.cs` |
| `DeleteLinkError` | `src/AmazonCloudwatch/Errors/DeleteLinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### DeleteRetentionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRetentionPolicy(DeleteRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteRetentionPolicyError>> DeleteRetentionPolicyAsResult(DeleteRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteRetentionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRetentionPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DeleteRetentionPolicyOperationRequest.cs` |
| `XAmzTargetDeleteRetentionPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteRetentionPolicy.cs` |
| `DeleteRetentionPolicyError` | `src/AmazonCloudwatch/Errors/DeleteRetentionPolicyError.cs` |

### DeleteSink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSink(DeleteSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteSinkError>> DeleteSinkAsResult(DeleteSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamConflictException([NotNullWhen(true)] out OamConflictException? value)` [409] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DeleteSinkOperationRequest.cs` |
| `DeleteSinkRequest` | `src/AmazonCloudwatch/Models/DeleteSinkRequest.cs` |
| `DeleteSinkError` | `src/AmazonCloudwatch/Errors/DeleteSinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamConflictException` | `src/AmazonCloudwatch/Models/OamConflictException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### DescribeCanaries2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCanaries2(DescribeCanaries2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeCanariesResponse`
- **Result**: `Task<ApiResult<DescribeCanariesResponse, DescribeCanaries2Error>> DescribeCanaries2AsResult(DescribeCanaries2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCanaries2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCanaries2Request` | `src/AmazonCloudwatch/Requests/Operations/DescribeCanaries2Request.cs` |
| `CanariesRequest` | `src/AmazonCloudwatch/Models/CanariesRequest.cs` |
| `DescribeCanariesResponse` | `src/AmazonCloudwatch/Models/DescribeCanariesResponse.cs` |
| `DescribeCanaries2Error` | `src/AmazonCloudwatch/Errors/DescribeCanaries2Error.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DescribeCanariesLastRun2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCanariesLastRun2(DescribeCanariesLastRun2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeCanariesLastRunResponse`
- **Result**: `Task<ApiResult<DescribeCanariesLastRunResponse, DescribeCanariesLastRun2Error>> DescribeCanariesLastRun2AsResult(DescribeCanariesLastRun2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCanariesLastRun2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCanariesLastRun2Request` | `src/AmazonCloudwatch/Requests/Operations/DescribeCanariesLastRun2Request.cs` |
| `CanariesLastRunRequest` | `src/AmazonCloudwatch/Models/CanariesLastRunRequest.cs` |
| `DescribeCanariesLastRunResponse` | `src/AmazonCloudwatch/Models/DescribeCanariesLastRunResponse.cs` |
| `DescribeCanariesLastRun2Error` | `src/AmazonCloudwatch/Errors/DescribeCanariesLastRun2Error.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DescribeComponentConfiguration

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeComponentConfiguration(DescribeComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeComponentConfigurationError>> DescribeComponentConfigurationAsResult(DescribeComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeComponentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComponentConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeComponentConfigurationOperationRequest.cs` |
| `XAmzTargetDescribeComponentConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeComponentConfiguration.cs` |
| `DescribeComponentConfigurationError` | `src/AmazonCloudwatch/Errors/DescribeComponentConfigurationError.cs` |

### DescribeComponentConfigurationRecommendation

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeComponentConfigurationRecommendation(DescribeComponentConfigurationRecommendationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeComponentConfigurationRecommendationError>> DescribeComponentConfigurationRecommendationAsResult(DescribeComponentConfigurationRecommendationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeComponentConfigurationRecommendationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeComponentConfigurationRecommendationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeComponentConfigurationRecommendationOperationRequest.cs` |
| `XAmzTargetDescribeComponentConfigurationRecommendation` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeComponentConfigurationRecommendation.cs` |
| `DescribeComponentConfigurationRecommendationError` | `src/AmazonCloudwatch/Errors/DescribeComponentConfigurationRecommendationError.cs` |

### DescribeConfigurationTemplates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConfigurationTemplates(DescribeConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeConfigurationTemplatesError>> DescribeConfigurationTemplatesAsResult(DescribeConfigurationTemplatesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConfigurationTemplatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConfigurationTemplatesOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeConfigurationTemplatesOperationRequest.cs` |
| `XAmzTargetDescribeConfigurationTemplates` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeConfigurationTemplates.cs` |
| `DescribeConfigurationTemplatesError` | `src/AmazonCloudwatch/Errors/DescribeConfigurationTemplatesError.cs` |

### DescribeFieldIndexes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFieldIndexes(DescribeFieldIndexesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeFieldIndexesError>> DescribeFieldIndexesAsResult(DescribeFieldIndexesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFieldIndexesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFieldIndexesOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeFieldIndexesOperationRequest.cs` |
| `XAmzTargetDescribeFieldIndexes` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeFieldIndexes.cs` |
| `DescribeFieldIndexesError` | `src/AmazonCloudwatch/Errors/DescribeFieldIndexesError.cs` |

### DescribeImportTaskBatches

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeImportTaskBatches(DescribeImportTaskBatchesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeImportTaskBatchesError>> DescribeImportTaskBatchesAsResult(DescribeImportTaskBatchesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeImportTaskBatchesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeImportTaskBatchesOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeImportTaskBatchesOperationRequest.cs` |
| `XAmzTargetDescribeImportTaskBatches` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeImportTaskBatches.cs` |
| `DescribeImportTaskBatchesError` | `src/AmazonCloudwatch/Errors/DescribeImportTaskBatchesError.cs` |

### DescribeObservation

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeObservation(DescribeObservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeObservationError>> DescribeObservationAsResult(DescribeObservationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeObservationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeObservationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeObservationOperationRequest.cs` |
| `XAmzTargetDescribeObservation` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeObservation.cs` |
| `DescribeObservationError` | `src/AmazonCloudwatch/Errors/DescribeObservationError.cs` |

### DescribeProblemObservations

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeProblemObservations(DescribeProblemObservationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeProblemObservationsError>> DescribeProblemObservationsAsResult(DescribeProblemObservationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeProblemObservationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeProblemObservationsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeProblemObservationsOperationRequest.cs` |
| `XAmzTargetDescribeProblemObservations` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeProblemObservations.cs` |
| `DescribeProblemObservationsError` | `src/AmazonCloudwatch/Errors/DescribeProblemObservationsError.cs` |

### DescribeRuntimeVersions

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRuntimeVersions(DescribeRuntimeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeRuntimeVersionsResponse`
- **Result**: `Task<ApiResult<DescribeRuntimeVersionsResponse, DescribeRuntimeVersionsError>> DescribeRuntimeVersionsAsResult(DescribeRuntimeVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeRuntimeVersionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRuntimeVersionsRequest` | `src/AmazonCloudwatch/Requests/Operations/DescribeRuntimeVersionsRequest.cs` |
| `RuntimeVersionsRequest` | `src/AmazonCloudwatch/Models/RuntimeVersionsRequest.cs` |
| `DescribeRuntimeVersionsResponse` | `src/AmazonCloudwatch/Models/DescribeRuntimeVersionsResponse.cs` |
| `DescribeRuntimeVersionsError` | `src/AmazonCloudwatch/Errors/DescribeRuntimeVersionsError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### DisassociateKmsKey

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateKmsKey(DisassociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateKmsKeyError>> DisassociateKmsKeyAsResult(DisassociateKmsKeyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateKmsKeyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateKmsKeyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/DisassociateKmsKeyOperationRequest.cs` |
| `XAmzTargetDisassociateKmsKey` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDisassociateKmsKey.cs` |
| `DisassociateKmsKeyError` | `src/AmazonCloudwatch/Errors/DisassociateKmsKeyError.cs` |

### DisassociateResource

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateResource(DisassociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupIdentifier`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DisassociateResourceError>> DisassociateResourceAsResult(DisassociateResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateResourceRequest` | `src/AmazonCloudwatch/Requests/Operations/DisassociateResourceRequest.cs` |
| `GroupDisassociateRequest` | `src/AmazonCloudwatch/Models/GroupDisassociateRequest.cs` |
| `DisassociateResourceError` | `src/AmazonCloudwatch/Errors/DisassociateResourceError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### FilterLogEvents

- **Auth**: `options.Sigv4`
- **Signature**: `FilterLogEvents(FilterLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, FilterLogEventsError>> FilterLogEventsAsResult(FilterLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FilterLogEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FilterLogEventsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/FilterLogEventsOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchOperationsApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchOperationsApi.cs` |
| `FilterLogEventsError` | `src/AmazonCloudwatch/Errors/FilterLogEventsError.cs` |

### GetAppMonitorData

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetAppMonitorData(GetAppMonitorDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetAppMonitorDataResponse`
- **Result**: `Task<ApiResult<GetAppMonitorDataResponse, GetAppMonitorDataError>> GetAppMonitorDataAsResult(GetAppMonitorDataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetAppMonitorDataError>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAppMonitorDataRequest` | `src/AmazonCloudwatch/Requests/Operations/GetAppMonitorDataRequest.cs` |
| `AppmonitorDataRequest` | `src/AmazonCloudwatch/Models/AppmonitorDataRequest.cs` |
| `GetAppMonitorDataResponse` | `src/AmazonCloudwatch/Models/GetAppMonitorDataResponse.cs` |
| `GetAppMonitorDataError` | `src/AmazonCloudwatch/Errors/GetAppMonitorDataError.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### GetCanaryRuns

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetCanaryRuns(GetCanaryRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `GetCanaryRunsResponse`
- **Result**: `Task<ApiResult<GetCanaryRunsResponse, GetCanaryRunsError>> GetCanaryRunsAsResult(GetCanaryRunsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetCanaryRunsError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCanaryRunsRequest` | `src/AmazonCloudwatch/Requests/Operations/GetCanaryRunsRequest.cs` |
| `CanaryRunsRequest` | `src/AmazonCloudwatch/Models/CanaryRunsRequest.cs` |
| `GetCanaryRunsResponse` | `src/AmazonCloudwatch/Models/GetCanaryRunsResponse.cs` |
| `GetCanaryRunsError` | `src/AmazonCloudwatch/Errors/GetCanaryRunsError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### GetHealthEvent

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetHealthEvent(GetHealthEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`, `EventId`
- **Query params (wire ← C#)**: `LinkedAccountId` ← `LinkedAccountId`
- **Returns**: `GetHealthEventOutput`
- **Result**: `Task<ApiResult<GetHealthEventOutput, GetHealthEventError>> GetHealthEventAsResult(GetHealthEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetHealthEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetHealthEventRequest` | `src/AmazonCloudwatch/Requests/Operations/GetHealthEventRequest.cs` |
| `GetHealthEventOutput` | `src/AmazonCloudwatch/Models/GetHealthEventOutput.cs` |
| `GetHealthEventError` | `src/AmazonCloudwatch/Errors/GetHealthEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### GetInstrumentationConfiguration

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInstrumentationConfiguration(GetInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetInstrumentationConfigurationResponse`
- **Result**: `Task<ApiResult<GetInstrumentationConfigurationResponse, GetInstrumentationConfigurationError>> GetInstrumentationConfigurationAsResult(GetInstrumentationConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInstrumentationConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstrumentationConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetInstrumentationConfigurationOperationRequest.cs` |
| `GetInstrumentationConfigurationRequest` | `src/AmazonCloudwatch/Models/GetInstrumentationConfigurationRequest.cs` |
| `GetInstrumentationConfigurationResponse` | `src/AmazonCloudwatch/Models/GetInstrumentationConfigurationResponse.cs` |
| `GetInstrumentationConfigurationError` | `src/AmazonCloudwatch/Errors/GetInstrumentationConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### GetInstrumentationConfigurationStatus

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInstrumentationConfigurationStatus(GetInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetInstrumentationConfigurationStatusResponse`
- **Result**: `Task<ApiResult<GetInstrumentationConfigurationStatusResponse, GetInstrumentationConfigurationStatusError>> GetInstrumentationConfigurationStatusAsResult(GetInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInstrumentationConfigurationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInstrumentationConfigurationStatusOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetInstrumentationConfigurationStatusOperationRequest.cs` |
| `GetInstrumentationConfigurationStatusRequest` | `src/AmazonCloudwatch/Models/GetInstrumentationConfigurationStatusRequest.cs` |
| `GetInstrumentationConfigurationStatusResponse` | `src/AmazonCloudwatch/Models/GetInstrumentationConfigurationStatusResponse.cs` |
| `GetInstrumentationConfigurationStatusError` | `src/AmazonCloudwatch/Errors/GetInstrumentationConfigurationStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### GetInternetEvent

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetInternetEvent(GetInternetEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EventId`
- **Returns**: `GetInternetEventOutput`
- **Result**: `Task<ApiResult<GetInternetEventOutput, GetInternetEventError>> GetInternetEventAsResult(GetInternetEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetInternetEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetInternetEventRequest` | `src/AmazonCloudwatch/Requests/Operations/GetInternetEventRequest.cs` |
| `GetInternetEventOutput` | `src/AmazonCloudwatch/Models/GetInternetEventOutput.cs` |
| `GetInternetEventError` | `src/AmazonCloudwatch/Errors/GetInternetEventError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### GetLink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetLink(GetLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetLinkOutput`
- **Result**: `Task<ApiResult<GetLinkOutput, GetLinkError>> GetLinkAsResult(GetLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetLinkOperationRequest.cs` |
| `GetLinkRequest` | `src/AmazonCloudwatch/Models/GetLinkRequest.cs` |
| `GetLinkOutput` | `src/AmazonCloudwatch/Models/GetLinkOutput.cs` |
| `GetLinkError` | `src/AmazonCloudwatch/Errors/GetLinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### GetLogEvents

- **Auth**: `options.Sigv4`
- **Signature**: `GetLogEvents(GetLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLogEventsError>> GetLogEventsAsResult(GetLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogEventsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetLogEventsOperationRequest.cs` |
| `XAmzTargetGetLogEvents` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLogEvents.cs` |
| `GetLogEventsError` | `src/AmazonCloudwatch/Errors/GetLogEventsError.cs` |

### GetLogFields

- **Auth**: `options.Sigv4`
- **Signature**: `GetLogFields(GetLogFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLogFieldsError>> GetLogFieldsAsResult(GetLogFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogFieldsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetLogFieldsOperationRequest.cs` |
| `XAmzTargetGetLogFields` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLogFields.cs` |
| `GetLogFieldsError` | `src/AmazonCloudwatch/Errors/GetLogFieldsError.cs` |

### GetLogGroupFields

- **Auth**: `options.Sigv4`
- **Signature**: `GetLogGroupFields(GetLogGroupFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLogGroupFieldsError>> GetLogGroupFieldsAsResult(GetLogGroupFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogGroupFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogGroupFieldsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetLogGroupFieldsOperationRequest.cs` |
| `XAmzTargetGetLogGroupFields` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLogGroupFields.cs` |
| `GetLogGroupFieldsError` | `src/AmazonCloudwatch/Errors/GetLogGroupFieldsError.cs` |

### GetLogObject

- **Auth**: `options.Sigv4`
- **Signature**: `GetLogObject(GetLogObjectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLogObjectError>> GetLogObjectAsResult(GetLogObjectOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogObjectError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogObjectOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetLogObjectOperationRequest.cs` |
| `XAmzTargetGetLogObject` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLogObject.cs` |
| `GetLogObjectError` | `src/AmazonCloudwatch/Errors/GetLogObjectError.cs` |

### GetLogRecord

- **Auth**: `options.Sigv4`
- **Signature**: `GetLogRecord(GetLogRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLogRecordError>> GetLogRecordAsResult(GetLogRecordOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLogRecordError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogRecordOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetLogRecordOperationRequest.cs` |
| `XAmzTargetGetLogRecord` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLogRecord.cs` |
| `GetLogRecordError` | `src/AmazonCloudwatch/Errors/GetLogRecordError.cs` |

### GetQueryResults

- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryResults(GetQueryResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetQueryResultsError>> GetQueryResultsAsResult(GetQueryResultsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryResultsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryResultsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetQueryResultsOperationRequest.cs` |
| `XAmzTargetGetQueryResults` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetQueryResults.cs` |
| `GetQueryResultsError` | `src/AmazonCloudwatch/Errors/GetQueryResultsError.cs` |

### GetQueryResultsAmazonCloudWatchOperationsApi

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryResultsAmazonCloudWatchOperationsApi(GetQueryResultsAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`, `QueryId`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`
- **Returns**: `GetQueryResultsOutput`
- **Result**: `Task<ApiResult<GetQueryResultsOutput, GetQueryResultsAmazonCloudWatchOperationsApiError>> GetQueryResultsAmazonCloudWatchOperationsApiAsResult(GetQueryResultsAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryResultsAmazonCloudWatchOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryResultsAmazonCloudWatchOperationsApiRequest` | `src/AmazonCloudwatch/Requests/Operations/GetQueryResultsAmazonCloudWatchOperationsApiRequest.cs` |
| `GetQueryResultsOutput` | `src/AmazonCloudwatch/Models/GetQueryResultsOutput.cs` |
| `GetQueryResultsAmazonCloudWatchOperationsApiError` | `src/AmazonCloudwatch/Errors/GetQueryResultsAmazonCloudWatchOperationsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### GetQueryStatus

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `GetQueryStatus(GetQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`, `QueryId`
- **Returns**: `GetQueryStatusOutput`
- **Result**: `Task<ApiResult<GetQueryStatusOutput, GetQueryStatusError>> GetQueryStatusAsResult(GetQueryStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetQueryStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetQueryStatusRequest` | `src/AmazonCloudwatch/Requests/Operations/GetQueryStatusRequest.cs` |
| `GetQueryStatusOutput` | `src/AmazonCloudwatch/Models/GetQueryStatusOutput.cs` |
| `GetQueryStatusError` | `src/AmazonCloudwatch/Errors/GetQueryStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### GetScheduledQueryHistory

- **Auth**: `options.Sigv4`
- **Signature**: `GetScheduledQueryHistory(GetScheduledQueryHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetScheduledQueryHistoryError>> GetScheduledQueryHistoryAsResult(GetScheduledQueryHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetScheduledQueryHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetScheduledQueryHistoryOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetScheduledQueryHistoryOperationRequest.cs` |
| `XAmzTargetGetScheduledQueryHistory` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetScheduledQueryHistory.cs` |
| `GetScheduledQueryHistoryError` | `src/AmazonCloudwatch/Errors/GetScheduledQueryHistoryError.cs` |

### GetService

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetService(GetServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`
- **Returns**: `GetServiceOutput`
- **Result**: `Task<ApiResult<GetServiceOutput, GetServiceError>> GetServiceAsResult(GetServiceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceRequest` | `src/AmazonCloudwatch/Requests/Operations/GetServiceRequest.cs` |
| `ServiceRequest` | `src/AmazonCloudwatch/Models/ServiceRequest.cs` |
| `GetServiceOutput` | `src/AmazonCloudwatch/Models/GetServiceOutput.cs` |
| `GetServiceError` | `src/AmazonCloudwatch/Errors/GetServiceError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### GetSink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSink(GetSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetSinkOutput`
- **Result**: `Task<ApiResult<GetSinkOutput, GetSinkError>> GetSinkAsResult(GetSinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetSinkOperationRequest.cs` |
| `GetSinkRequest` | `src/AmazonCloudwatch/Models/GetSinkRequest.cs` |
| `GetSinkOutput` | `src/AmazonCloudwatch/Models/GetSinkOutput.cs` |
| `GetSinkError` | `src/AmazonCloudwatch/Errors/GetSinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### GetSinkPolicy

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetSinkPolicy(GetSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetSinkPolicyOutput`
- **Result**: `Task<ApiResult<GetSinkPolicyOutput, GetSinkPolicyError>> GetSinkPolicyAsResult(GetSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetSinkPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSinkPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/GetSinkPolicyOperationRequest.cs` |
| `GetSinkPolicyRequest` | `src/AmazonCloudwatch/Models/GetSinkPolicyRequest.cs` |
| `GetSinkPolicyOutput` | `src/AmazonCloudwatch/Models/GetSinkPolicyOutput.cs` |
| `GetSinkPolicyError` | `src/AmazonCloudwatch/Errors/GetSinkPolicyError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### GetStorageTierPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `GetStorageTierPolicy(GetStorageTierPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetStorageTierPolicyError>> GetStorageTierPolicyAsResult(GetStorageTierPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetStorageTierPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStorageTierPolicyRequest` | `src/AmazonCloudwatch/Requests/Operations/GetStorageTierPolicyRequest.cs` |
| `XAmzTargetGetStorageTierPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetStorageTierPolicy.cs` |
| `GetStorageTierPolicyError` | `src/AmazonCloudwatch/Errors/GetStorageTierPolicyError.cs` |

### ListAggregateLogGroupSummaries

- **Auth**: `options.Sigv4`
- **Signature**: `ListAggregateLogGroupSummaries(ListAggregateLogGroupSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAggregateLogGroupSummariesError>> ListAggregateLogGroupSummariesAsResult(ListAggregateLogGroupSummariesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAggregateLogGroupSummariesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAggregateLogGroupSummariesOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListAggregateLogGroupSummariesOperationRequest.cs` |
| `XAmzTargetListAggregateLogGroupSummaries` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListAggregateLogGroupSummaries.cs` |
| `ListAggregateLogGroupSummariesError` | `src/AmazonCloudwatch/Errors/ListAggregateLogGroupSummariesError.cs` |

### ListAnomalies

- **Auth**: `options.Sigv4`
- **Signature**: `ListAnomalies(ListAnomaliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAnomaliesError>> ListAnomaliesAsResult(ListAnomaliesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAnomaliesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAnomaliesOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListAnomaliesOperationRequest.cs` |
| `XAmzTargetListAnomalies` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListAnomalies.cs` |
| `ListAnomaliesError` | `src/AmazonCloudwatch/Errors/ListAnomaliesError.cs` |

### ListAppMonitors2

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAppMonitors2(ListAppMonitors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `maxResults` ← `MaxResults`, `nextToken` ← `NextToken`
- **Returns**: `ListAppMonitorsResponse`
- **Result**: `Task<ApiResult<ListAppMonitorsResponse, ListAppMonitors2Error>> ListAppMonitors2AsResult(ListAppMonitors2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAppMonitors2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAppMonitors2Request` | `src/AmazonCloudwatch/Requests/Operations/ListAppMonitors2Request.cs` |
| `ListAppMonitorsResponse` | `src/AmazonCloudwatch/Models/ListAppMonitorsResponse.cs` |
| `ListAppMonitors2Error` | `src/AmazonCloudwatch/Errors/ListAppMonitors2Error.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### ListAssociatedGroups2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAssociatedGroups2(ListAssociatedGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceArn`
- **Returns**: `ListAssociatedGroupsResponse`
- **Result**: `Task<ApiResult<ListAssociatedGroupsResponse, ListAssociatedGroups2Error>> ListAssociatedGroups2AsResult(ListAssociatedGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAssociatedGroups2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAssociatedGroups2Request` | `src/AmazonCloudwatch/Requests/Operations/ListAssociatedGroups2Request.cs` |
| `ResourceGroupsRequest` | `src/AmazonCloudwatch/Models/ResourceGroupsRequest.cs` |
| `ListAssociatedGroupsResponse` | `src/AmazonCloudwatch/Models/ListAssociatedGroupsResponse.cs` |
| `ListAssociatedGroups2Error` | `src/AmazonCloudwatch/Errors/ListAssociatedGroups2Error.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### ListAttachedLinks

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAttachedLinks(ListAttachedLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListAttachedLinksOutput`
- **Result**: `Task<ApiResult<ListAttachedLinksOutput, ListAttachedLinksError>> ListAttachedLinksAsResult(ListAttachedLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAttachedLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAttachedLinksOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListAttachedLinksOperationRequest.cs` |
| `ListAttachedLinksRequest` | `src/AmazonCloudwatch/Models/ListAttachedLinksRequest.cs` |
| `ListAttachedLinksOutput` | `src/AmazonCloudwatch/Models/ListAttachedLinksOutput.cs` |
| `ListAttachedLinksError` | `src/AmazonCloudwatch/Errors/ListAttachedLinksError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### ListAuditFindings

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListAuditFindings(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`
- **Returns**: `ListAuditFindingsOutput`
- **Result**: `Task<ApiResult<ListAuditFindingsOutput, ListAuditFindingsError>> ListAuditFindingsAsResult(ListAuditFindingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAuditFindingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAuditFindingsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListAuditFindingsRequest.cs` |
| `AuditFindingsRequest` | `src/AmazonCloudwatch/Models/AuditFindingsRequest.cs` |
| `ListAuditFindingsOutput` | `src/AmazonCloudwatch/Models/ListAuditFindingsOutput.cs` |
| `ListAuditFindingsError` | `src/AmazonCloudwatch/Errors/ListAuditFindingsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListConfigurationHistory

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListConfigurationHistory(ListConfigurationHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListConfigurationHistoryError>> ListConfigurationHistoryAsResult(ListConfigurationHistoryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConfigurationHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConfigurationHistoryOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListConfigurationHistoryOperationRequest.cs` |
| `XAmzTargetListConfigurationHistory` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListConfigurationHistory.cs` |
| `ListConfigurationHistoryError` | `src/AmazonCloudwatch/Errors/ListConfigurationHistoryError.cs` |

### ListEntityEvents

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListEntityEvents(ListEntityEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListEntityEventsOutput`
- **Result**: `Task<ApiResult<ListEntityEventsOutput, ListEntityEventsError>> ListEntityEventsAsResult(ListEntityEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListEntityEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEntityEventsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListEntityEventsRequest.cs` |
| `EventsRequest` | `src/AmazonCloudwatch/Models/EventsRequest.cs` |
| `ListEntityEventsOutput` | `src/AmazonCloudwatch/Models/ListEntityEventsOutput.cs` |
| `ListEntityEventsError` | `src/AmazonCloudwatch/Errors/ListEntityEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListGroupResources

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupResources(ListGroupResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupIdentifier`
- **Returns**: `ListGroupResourcesResponse`
- **Result**: `Task<ApiResult<ListGroupResourcesResponse, ListGroupResourcesError>> ListGroupResourcesAsResult(ListGroupResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupResourcesRequest` | `src/AmazonCloudwatch/Requests/Operations/ListGroupResourcesRequest.cs` |
| `GroupResourcesRequest` | `src/AmazonCloudwatch/Models/GroupResourcesRequest.cs` |
| `ListGroupResourcesResponse` | `src/AmazonCloudwatch/Models/ListGroupResourcesResponse.cs` |
| `ListGroupResourcesError` | `src/AmazonCloudwatch/Errors/ListGroupResourcesError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### ListGroupingAttributeDefinitions

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroupingAttributeDefinitions(ListGroupingAttributeDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `AwsAccountId` ← `AwsAccountId`, `IncludeLinkedAccounts` ← `IncludeLinkedAccounts`
- **Returns**: `ListGroupingAttributeDefinitionsOutput`
- **Result**: `Task<ApiResult<ListGroupingAttributeDefinitionsOutput, ListGroupingAttributeDefinitionsError>> ListGroupingAttributeDefinitionsAsResult(ListGroupingAttributeDefinitionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroupingAttributeDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsAccessDeniedException([NotNullWhen(true)] out ApplicationSignalsAccessDeniedException? value)` [403] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroupingAttributeDefinitionsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListGroupingAttributeDefinitionsRequest.cs` |
| `ListGroupingAttributeDefinitionsOutput` | `src/AmazonCloudwatch/Models/ListGroupingAttributeDefinitionsOutput.cs` |
| `ListGroupingAttributeDefinitionsError` | `src/AmazonCloudwatch/Errors/ListGroupingAttributeDefinitionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsAccessDeniedException` | `src/AmazonCloudwatch/Models/ApplicationSignalsAccessDeniedException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListGroups2

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListGroups2(ListGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListGroupsResponse`
- **Result**: `Task<ApiResult<ListGroupsResponse, ListGroups2Error>> ListGroups2AsResult(ListGroups2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListGroups2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListGroups2Request` | `src/AmazonCloudwatch/Requests/Operations/ListGroups2Request.cs` |
| `GroupsRequest` | `src/AmazonCloudwatch/Models/GroupsRequest.cs` |
| `ListGroupsResponse` | `src/AmazonCloudwatch/Models/ListGroupsResponse.cs` |
| `ListGroups2Error` | `src/AmazonCloudwatch/Errors/ListGroups2Error.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### ListHealthEvents

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListHealthEvents(ListHealthEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `NextToken` ← `NextToken`, `MaxResults` ← `MaxResults`, `EventStatus` ← `EventStatus`, `LinkedAccountId` ← `LinkedAccountId`
- **Returns**: `ListHealthEventsOutput`
- **Result**: `Task<ApiResult<ListHealthEventsOutput, ListHealthEventsError>> ListHealthEventsAsResult(ListHealthEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListHealthEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListHealthEventsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListHealthEventsRequest.cs` |
| `ListHealthEventsOutput` | `src/AmazonCloudwatch/Models/ListHealthEventsOutput.cs` |
| `ListHealthEventsError` | `src/AmazonCloudwatch/Errors/ListHealthEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### ListInstrumentationConfigurations

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInstrumentationConfigurations(ListInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `InstrumentationConfigurationsPage`
- **Result**: `Task<ApiResult<InstrumentationConfigurationsPage, ListInstrumentationConfigurationsError>> ListInstrumentationConfigurationsAsResult(ListInstrumentationConfigurationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInstrumentationConfigurationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInstrumentationConfigurationsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListInstrumentationConfigurationsOperationRequest.cs` |
| `ListInstrumentationConfigurationsRequest` | `src/AmazonCloudwatch/Models/ListInstrumentationConfigurationsRequest.cs` |
| `InstrumentationConfigurationsPage` | `src/AmazonCloudwatch/Models/InstrumentationConfigurationsPage.cs` |
| `ListInstrumentationConfigurationsError` | `src/AmazonCloudwatch/Errors/ListInstrumentationConfigurationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListInternetEvents

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListInternetEvents(ListInternetEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `NextToken` ← `NextToken`, `InternetEventMaxResults` ← `InternetEventMaxResults`, `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `EventStatus` ← `EventStatus`, `EventType` ← `EventType`
- **Returns**: `ListInternetEventsOutput`
- **Result**: `Task<ApiResult<ListInternetEventsOutput, ListInternetEventsError>> ListInternetEventsAsResult(ListInternetEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListInternetEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListInternetEventsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListInternetEventsRequest.cs` |
| `ListInternetEventsOutput` | `src/AmazonCloudwatch/Models/ListInternetEventsOutput.cs` |
| `ListInternetEventsError` | `src/AmazonCloudwatch/Errors/ListInternetEventsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### ListLinks

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListLinks(ListLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListLinksOutput`
- **Result**: `Task<ApiResult<ListLinksOutput, ListLinksError>> ListLinksAsResult(ListLinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLinksOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListLinksOperationRequest.cs` |
| `ListLinksRequest` | `src/AmazonCloudwatch/Models/ListLinksRequest.cs` |
| `ListLinksOutput` | `src/AmazonCloudwatch/Models/ListLinksOutput.cs` |
| `ListLinksError` | `src/AmazonCloudwatch/Errors/ListLinksError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### ListLogPatternSets

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `ListLogPatternSets(ListLogPatternSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListLogPatternSetsError>> ListLogPatternSetsAsResult(ListLogPatternSetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListLogPatternSetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListLogPatternSetsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListLogPatternSetsOperationRequest.cs` |
| `XAmzTargetListLogPatternSets` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListLogPatternSets.cs` |
| `ListLogPatternSetsError` | `src/AmazonCloudwatch/Errors/ListLogPatternSetsError.cs` |

### ListServiceDependencies

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceDependencies(ListServiceDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListServiceDependenciesOutput`
- **Result**: `Task<ApiResult<ListServiceDependenciesOutput, ListServiceDependenciesError>> ListServiceDependenciesAsResult(ListServiceDependenciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceDependenciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceDependenciesRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServiceDependenciesRequest.cs` |
| `ServiceDependenciesRequest` | `src/AmazonCloudwatch/Models/ServiceDependenciesRequest.cs` |
| `ListServiceDependenciesOutput` | `src/AmazonCloudwatch/Models/ListServiceDependenciesOutput.cs` |
| `ListServiceDependenciesError` | `src/AmazonCloudwatch/Errors/ListServiceDependenciesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServiceDependents

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceDependents(ListServiceDependentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListServiceDependentsOutput`
- **Result**: `Task<ApiResult<ListServiceDependentsOutput, ListServiceDependentsError>> ListServiceDependentsAsResult(ListServiceDependentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceDependentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceDependentsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServiceDependentsRequest.cs` |
| `ServiceDependentsRequest` | `src/AmazonCloudwatch/Models/ServiceDependentsRequest.cs` |
| `ListServiceDependentsOutput` | `src/AmazonCloudwatch/Models/ListServiceDependentsOutput.cs` |
| `ListServiceDependentsError` | `src/AmazonCloudwatch/Errors/ListServiceDependentsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServiceLevelObjectiveExclusionWindows

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceLevelObjectiveExclusionWindows(ListServiceLevelObjectiveExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListServiceLevelObjectiveExclusionWindowsOutput`
- **Result**: `Task<ApiResult<ListServiceLevelObjectiveExclusionWindowsOutput, ListServiceLevelObjectiveExclusionWindowsError>> ListServiceLevelObjectiveExclusionWindowsAsResult(ListServiceLevelObjectiveExclusionWindowsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceLevelObjectiveExclusionWindowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceLevelObjectiveExclusionWindowsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServiceLevelObjectiveExclusionWindowsRequest.cs` |
| `ListServiceLevelObjectiveExclusionWindowsOutput` | `src/AmazonCloudwatch/Models/ListServiceLevelObjectiveExclusionWindowsOutput.cs` |
| `ListServiceLevelObjectiveExclusionWindowsError` | `src/AmazonCloudwatch/Errors/ListServiceLevelObjectiveExclusionWindowsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServiceLevelObjectives

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceLevelObjectives(ListServiceLevelObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `OperationName` ← `OperationName`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `IncludeLinkedAccounts` ← `IncludeLinkedAccounts`, `SloOwnerAwsAccountId` ← `SloOwnerAwsAccountId`
- **Returns**: `ListServiceLevelObjectivesOutput`
- **Result**: `Task<ApiResult<ListServiceLevelObjectivesOutput, ListServiceLevelObjectivesError>> ListServiceLevelObjectivesAsResult(ListServiceLevelObjectivesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceLevelObjectivesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceLevelObjectivesRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServiceLevelObjectivesRequest.cs` |
| `SlosRequest` | `src/AmazonCloudwatch/Models/SlosRequest.cs` |
| `ListServiceLevelObjectivesOutput` | `src/AmazonCloudwatch/Models/ListServiceLevelObjectivesOutput.cs` |
| `ListServiceLevelObjectivesError` | `src/AmazonCloudwatch/Errors/ListServiceLevelObjectivesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServiceOperations

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceOperations(ListServiceOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`
- **Returns**: `ListServiceOperationsOutput`
- **Result**: `Task<ApiResult<ListServiceOperationsOutput, ListServiceOperationsError>> ListServiceOperationsAsResult(ListServiceOperationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceOperationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceOperationsRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServiceOperationsRequest.cs` |
| `ServiceOperationsRequest` | `src/AmazonCloudwatch/Models/ServiceOperationsRequest.cs` |
| `ListServiceOperationsOutput` | `src/AmazonCloudwatch/Models/ListServiceOperationsOutput.cs` |
| `ListServiceOperationsError` | `src/AmazonCloudwatch/Errors/ListServiceOperationsError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServiceStates

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceStates(ListServiceStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListServiceStatesOutput`
- **Result**: `Task<ApiResult<ListServiceStatesOutput, ListServiceStatesError>> ListServiceStatesAsResult(ListServiceStatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceStatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceStatesRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServiceStatesRequest.cs` |
| `ServiceStatesRequest` | `src/AmazonCloudwatch/Models/ServiceStatesRequest.cs` |
| `ListServiceStatesOutput` | `src/AmazonCloudwatch/Models/ListServiceStatesOutput.cs` |
| `ListServiceStatesError` | `src/AmazonCloudwatch/Errors/ListServiceStatesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServices

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServices(ListServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StartTime`, `EndTime`
- **Query params (wire ← C#)**: `StartTime` ← `StartTime`, `EndTime` ← `EndTime`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `IncludeLinkedAccounts` ← `IncludeLinkedAccounts`, `AwsAccountId` ← `AwsAccountId`
- **Returns**: `ListServicesOutput`
- **Result**: `Task<ApiResult<ListServicesOutput, ListServicesError>> ListServicesAsResult(ListServicesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServicesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServicesRequest` | `src/AmazonCloudwatch/Requests/Operations/ListServicesRequest.cs` |
| `ListServicesOutput` | `src/AmazonCloudwatch/Models/ListServicesOutput.cs` |
| `ListServicesError` | `src/AmazonCloudwatch/Errors/ListServicesError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListSinks

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListSinks(ListSinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListSinksOutput`
- **Result**: `Task<ApiResult<ListSinksOutput, ListSinksError>> ListSinksAsResult(ListSinksOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListSinksError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListSinksOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListSinksOperationRequest.cs` |
| `ListSinksRequest` | `src/AmazonCloudwatch/Models/ListSinksRequest.cs` |
| `ListSinksOutput` | `src/AmazonCloudwatch/Models/ListSinksOutput.cs` |
| `ListSinksError` | `src/AmazonCloudwatch/Errors/ListSinksError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### ListTagsLogGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsLogGroup(ListTagsLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsLogGroupError>> ListTagsLogGroupAsResult(ListTagsLogGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsLogGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsLogGroupOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ListTagsLogGroupOperationRequest.cs` |
| `XAmzTargetListTagsLogGroup` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetListTagsLogGroup.cs` |
| `ListTagsLogGroupError` | `src/AmazonCloudwatch/Errors/ListTagsLogGroupError.cs` |

### PutBearerTokenAuthentication

- **Auth**: `options.Sigv4`
- **Signature**: `PutBearerTokenAuthentication(PutBearerTokenAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutBearerTokenAuthenticationError>> PutBearerTokenAuthenticationAsResult(PutBearerTokenAuthenticationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutBearerTokenAuthenticationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutBearerTokenAuthenticationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutBearerTokenAuthenticationOperationRequest.cs` |
| `XAmzTargetPutBearerTokenAuthentication` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutBearerTokenAuthentication.cs` |
| `PutBearerTokenAuthenticationError` | `src/AmazonCloudwatch/Errors/PutBearerTokenAuthenticationError.cs` |

### PutDestinationPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutDestinationPolicy(PutDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutDestinationPolicyError>> PutDestinationPolicyAsResult(PutDestinationPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutDestinationPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDestinationPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutDestinationPolicyOperationRequest.cs` |
| `XAmzTargetPutDestinationPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutDestinationPolicy.cs` |
| `PutDestinationPolicyError` | `src/AmazonCloudwatch/Errors/PutDestinationPolicyError.cs` |

### PutGroupingConfiguration

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutGroupingConfiguration(PutGroupingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutGroupingConfigurationOutput`
- **Result**: `Task<ApiResult<PutGroupingConfigurationOutput, PutGroupingConfigurationError>> PutGroupingConfigurationAsResult(PutGroupingConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutGroupingConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsAccessDeniedException([NotNullWhen(true)] out ApplicationSignalsAccessDeniedException? value)` [403] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutGroupingConfigurationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutGroupingConfigurationRequest.cs` |
| `GroupingConfigurationRequest` | `src/AmazonCloudwatch/Models/GroupingConfigurationRequest.cs` |
| `PutGroupingConfigurationOutput` | `src/AmazonCloudwatch/Models/PutGroupingConfigurationOutput.cs` |
| `PutGroupingConfigurationError` | `src/AmazonCloudwatch/Errors/PutGroupingConfigurationError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsAccessDeniedException` | `src/AmazonCloudwatch/Models/ApplicationSignalsAccessDeniedException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### PutLogEvents

- **Auth**: `options.Sigv4`
- **Signature**: `PutLogEvents(PutLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutLogEventsError>> PutLogEventsAsResult(PutLogEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLogEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLogEventsOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutLogEventsOperationRequest.cs` |
| `XAmzTargetPutLogEvents` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutLogEvents.cs` |
| `PutLogEventsError` | `src/AmazonCloudwatch/Errors/PutLogEventsError.cs` |

### PutLogGroupDeletionProtection

- **Auth**: `options.Sigv4`
- **Signature**: `PutLogGroupDeletionProtection(PutLogGroupDeletionProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutLogGroupDeletionProtectionError>> PutLogGroupDeletionProtectionAsResult(PutLogGroupDeletionProtectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutLogGroupDeletionProtectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLogGroupDeletionProtectionOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutLogGroupDeletionProtectionOperationRequest.cs` |
| `XAmzTargetPutLogGroupDeletionProtection` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutLogGroupDeletionProtection.cs` |
| `PutLogGroupDeletionProtectionError` | `src/AmazonCloudwatch/Errors/PutLogGroupDeletionProtectionError.cs` |

### PutRetentionPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutRetentionPolicy(PutRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutRetentionPolicyError>> PutRetentionPolicyAsResult(PutRetentionPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRetentionPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRetentionPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutRetentionPolicyOperationRequest.cs` |
| `XAmzTargetPutRetentionPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutRetentionPolicy.cs` |
| `PutRetentionPolicyError` | `src/AmazonCloudwatch/Errors/PutRetentionPolicyError.cs` |

### PutRumEvents2

- **Server group**: `DefaultAmazonCloudWatchAppmonitorApi`
- **Auth**: `options.Sigv4`
- **Signature**: `PutRumEvents2(PutRumEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, PutRumEvents2Error>> PutRumEvents2AsResult(PutRumEvents2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutRumEvents2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value)` [400] · `TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value)` [403] · `TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRumEvents2Request` | `src/AmazonCloudwatch/Requests/Operations/PutRumEvents2Request.cs` |
| `AppmonitorsRequest` | `src/AmazonCloudwatch/Models/AppmonitorsRequest.cs` |
| `PutRumEvents2Error` | `src/AmazonCloudwatch/Errors/PutRumEvents2Error.cs` |
| `RumValidationException` | `src/AmazonCloudwatch/Models/RumValidationException.cs` |
| `RumAccessDeniedException` | `src/AmazonCloudwatch/Models/RumAccessDeniedException.cs` |
| `RumResourceNotFoundException` | `src/AmazonCloudwatch/Models/RumResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonCloudwatch/Models/ThrottlingException.cs` |
| `RumInternalServerException` | `src/AmazonCloudwatch/Models/RumInternalServerException.cs` |

### PutSinkPolicy

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `PutSinkPolicy(PutSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PutSinkPolicyOutput`
- **Result**: `Task<ApiResult<PutSinkPolicyOutput, PutSinkPolicyError>> PutSinkPolicyAsResult(PutSinkPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutSinkPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutSinkPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutSinkPolicyOperationRequest.cs` |
| `PutSinkPolicyRequest` | `src/AmazonCloudwatch/Models/PutSinkPolicyRequest.cs` |
| `PutSinkPolicyOutput` | `src/AmazonCloudwatch/Models/PutSinkPolicyOutput.cs` |
| `PutSinkPolicyError` | `src/AmazonCloudwatch/Errors/PutSinkPolicyError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

### PutStorageTierPolicy

- **Auth**: `options.Sigv4`
- **Signature**: `PutStorageTierPolicy(PutStorageTierPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutStorageTierPolicyError>> PutStorageTierPolicyAsResult(PutStorageTierPolicyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutStorageTierPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutStorageTierPolicyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/PutStorageTierPolicyOperationRequest.cs` |
| `XAmzTargetPutStorageTierPolicy` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutStorageTierPolicy.cs` |
| `PutStorageTierPolicyError` | `src/AmazonCloudwatch/Errors/PutStorageTierPolicyError.cs` |

### ReportInstrumentationConfigurationStatus

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ReportInstrumentationConfigurationStatus(ReportInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ReportInstrumentationConfigurationStatusResponse`
- **Result**: `Task<ApiResult<ReportInstrumentationConfigurationStatusResponse, ReportInstrumentationConfigurationStatusError>> ReportInstrumentationConfigurationStatusAsResult(ReportInstrumentationConfigurationStatusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ReportInstrumentationConfigurationStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ReportInstrumentationConfigurationStatusOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/ReportInstrumentationConfigurationStatusOperationRequest.cs` |
| `ReportInstrumentationConfigurationStatusRequest` | `src/AmazonCloudwatch/Models/ReportInstrumentationConfigurationStatusRequest.cs` |
| `ReportInstrumentationConfigurationStatusResponse` | `src/AmazonCloudwatch/Models/ReportInstrumentationConfigurationStatusResponse.cs` |
| `ReportInstrumentationConfigurationStatusError` | `src/AmazonCloudwatch/Errors/ReportInstrumentationConfigurationStatusError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### StartCanary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartCanary(StartCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartCanaryError>> StartCanaryAsResult(StartCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCanaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCanaryRequest` | `src/AmazonCloudwatch/Requests/Operations/StartCanaryRequest.cs` |
| `StartCanaryError` | `src/AmazonCloudwatch/Errors/StartCanaryError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### StartCanaryDryRun

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartCanaryDryRun(StartCanaryDryRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `StartCanaryDryRunResponse`
- **Result**: `Task<ApiResult<StartCanaryDryRunResponse, StartCanaryDryRunError>> StartCanaryDryRunAsResult(StartCanaryDryRunRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartCanaryDryRunError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsAccessDeniedException([NotNullWhen(true)] out SyntheticsAccessDeniedException? value)` [403] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartCanaryDryRunRequest` | `src/AmazonCloudwatch/Requests/Operations/StartCanaryDryRunRequest.cs` |
| `CanaryDryRunStartRequest` | `src/AmazonCloudwatch/Models/CanaryDryRunStartRequest.cs` |
| `StartCanaryDryRunResponse` | `src/AmazonCloudwatch/Models/StartCanaryDryRunResponse.cs` |
| `StartCanaryDryRunError` | `src/AmazonCloudwatch/Errors/StartCanaryDryRunError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsAccessDeniedException` | `src/AmazonCloudwatch/Models/SyntheticsAccessDeniedException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### StartDiscovery

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `StartDiscovery(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StartDiscoveryError>> StartDiscoveryAsResult(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartDiscoveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsAccessDeniedException([NotNullWhen(true)] out ApplicationSignalsAccessDeniedException? value)` [403] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartDiscoveryError` | `src/AmazonCloudwatch/Errors/StartDiscoveryError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsAccessDeniedException` | `src/AmazonCloudwatch/Models/ApplicationSignalsAccessDeniedException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### StartLiveTail

- **Auth**: `options.Sigv4`
- **Signature**: `StartLiveTail(StartLiveTailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartLiveTailError>> StartLiveTailAsResult(StartLiveTailOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartLiveTailError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartLiveTailOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/StartLiveTailOperationRequest.cs` |
| `XAmzTargetStartLiveTail` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStartLiveTail.cs` |
| `StartLiveTailError` | `src/AmazonCloudwatch/Errors/StartLiveTailError.cs` |

### StartQuery

- **Auth**: `options.Sigv4`
- **Signature**: `StartQuery(StartQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartQueryError>> StartQueryAsResult(StartQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/StartQueryOperationRequest.cs` |
| `XAmzTargetStartQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStartQuery.cs` |
| `StartQueryError` | `src/AmazonCloudwatch/Errors/StartQueryError.cs` |

### StartQueryAmazonCloudWatchOperationsApi

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StartQueryAmazonCloudWatchOperationsApi(StartQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`
- **Returns**: `StartQueryOutput`
- **Result**: `Task<ApiResult<StartQueryOutput, StartQueryAmazonCloudWatchOperationsApiError>> StartQueryAmazonCloudWatchOperationsApiAsResult(StartQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartQueryAmazonCloudWatchOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartQueryAmazonCloudWatchOperationsApiRequest` | `src/AmazonCloudwatch/Requests/Operations/StartQueryAmazonCloudWatchOperationsApiRequest.cs` |
| `V20210603MonitorsQueriesRequest` | `src/AmazonCloudwatch/Models/V20210603MonitorsQueriesRequest.cs` |
| `StartQueryOutput` | `src/AmazonCloudwatch/Models/StartQueryOutput.cs` |
| `StartQueryAmazonCloudWatchOperationsApiError` | `src/AmazonCloudwatch/Errors/StartQueryAmazonCloudWatchOperationsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### StopCanary

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `StopCanary(StopCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopCanaryError>> StopCanaryAsResult(StopCanaryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopCanaryError>` — **Case A (typed)**
- **Error accessors**: `TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value)` [400] · `TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopCanaryRequest` | `src/AmazonCloudwatch/Requests/Operations/StopCanaryRequest.cs` |
| `StopCanaryError` | `src/AmazonCloudwatch/Errors/StopCanaryError.cs` |
| `SyntheticsValidationException` | `src/AmazonCloudwatch/Models/SyntheticsValidationException.cs` |
| `SyntheticsResourceNotFoundException` | `src/AmazonCloudwatch/Models/SyntheticsResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonCloudwatch/Models/ConflictException.cs` |
| `SyntheticsInternalServerException` | `src/AmazonCloudwatch/Models/SyntheticsInternalServerException.cs` |

### StopQuery

- **Auth**: `options.Sigv4`
- **Signature**: `StopQuery(StopQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopQueryError>> StopQueryAsResult(StopQueryOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopQueryOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/StopQueryOperationRequest.cs` |
| `XAmzTargetStopQuery` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetStopQuery.cs` |
| `StopQueryError` | `src/AmazonCloudwatch/Errors/StopQueryError.cs` |

### StopQueryAmazonCloudWatchOperationsApi

- **Server group**: `DefaultAmazonCloudWatchMonitorsApi`
- **Auth**: `options.Sigv4`
- **Signature**: `StopQueryAmazonCloudWatchOperationsApi(StopQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `MonitorName`, `QueryId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, StopQueryAmazonCloudWatchOperationsApiError>> StopQueryAmazonCloudWatchOperationsApiAsResult(StopQueryAmazonCloudWatchOperationsApiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopQueryAmazonCloudWatchOperationsApiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopQueryAmazonCloudWatchOperationsApiRequest` | `src/AmazonCloudwatch/Requests/Operations/StopQueryAmazonCloudWatchOperationsApiRequest.cs` |
| `StopQueryAmazonCloudWatchOperationsApiError` | `src/AmazonCloudwatch/Errors/StopQueryAmazonCloudWatchOperationsApiError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonCloudwatch/Models/AccessDeniedException.cs` |
| `InternetmonitorThrottlingException` | `src/AmazonCloudwatch/Models/InternetmonitorThrottlingException.cs` |
| `InternalServerException` | `src/AmazonCloudwatch/Models/InternalServerException.cs` |

### UpdateAnomaly

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAnomaly(UpdateAnomalyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateAnomalyError>> UpdateAnomalyAsResult(UpdateAnomalyOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateAnomalyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAnomalyOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/UpdateAnomalyOperationRequest.cs` |
| `XAmzTargetUpdateAnomaly` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateAnomaly.cs` |
| `UpdateAnomalyError` | `src/AmazonCloudwatch/Errors/UpdateAnomalyError.cs` |

### UpdateComponentConfiguration

- **Server group**: `DefaultAmazonCloudWatchApplicationApi`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateComponentConfiguration(UpdateComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateComponentConfigurationError>> UpdateComponentConfigurationAsResult(UpdateComponentConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateComponentConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateComponentConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/UpdateComponentConfigurationOperationRequest.cs` |
| `XAmzTargetUpdateComponentConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateComponentConfiguration.cs` |
| `UpdateComponentConfigurationError` | `src/AmazonCloudwatch/Errors/UpdateComponentConfigurationError.cs` |

### UpdateDeliveryConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDeliveryConfiguration(UpdateDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateDeliveryConfigurationError>> UpdateDeliveryConfigurationAsResult(UpdateDeliveryConfigurationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateDeliveryConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDeliveryConfigurationOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/UpdateDeliveryConfigurationOperationRequest.cs` |
| `XAmzTargetUpdateDeliveryConfiguration` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateDeliveryConfiguration.cs` |
| `UpdateDeliveryConfigurationError` | `src/AmazonCloudwatch/Errors/UpdateDeliveryConfigurationError.cs` |

### UpdateLink

- **Server group**: `Tertiary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLink(UpdateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateLinkOutput`
- **Result**: `Task<ApiResult<UpdateLinkOutput, UpdateLinkError>> UpdateLinkAsResult(UpdateLinkOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLinkError>` — **Case A (typed)**
- **Error accessors**: `TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value)` [400] · `TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value)` [404] · `TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLinkOperationRequest` | `src/AmazonCloudwatch/Requests/Operations/UpdateLinkOperationRequest.cs` |
| `UpdateLinkRequest` | `src/AmazonCloudwatch/Models/UpdateLinkRequest.cs` |
| `UpdateLinkOutput` | `src/AmazonCloudwatch/Models/UpdateLinkOutput.cs` |
| `UpdateLinkError` | `src/AmazonCloudwatch/Errors/UpdateLinkError.cs` |
| `OamInvalidParameterException` | `src/AmazonCloudwatch/Models/OamInvalidParameterException.cs` |
| `OamResourceNotFoundException` | `src/AmazonCloudwatch/Models/OamResourceNotFoundException.cs` |
| `OamInternalServiceFault` | `src/AmazonCloudwatch/Models/OamInternalServiceFault.cs` |

