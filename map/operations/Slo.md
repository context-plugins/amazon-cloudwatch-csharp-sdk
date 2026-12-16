<!-- Generated file — do not edit; regenerated with the SDK. -->

# Slo — operations

Accessor: `client.Slo` · Source: `src/AmazonCloudwatch/Api/Slo.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateServiceLevelObjective

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `CreateServiceLevelObjective(CreateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateServiceLevelObjectiveOutput`
- **Result**: `Task<ApiResult<CreateServiceLevelObjectiveOutput, CreateServiceLevelObjectiveError>> CreateServiceLevelObjectiveAsResult(CreateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServiceLevelObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsServiceQuotaExceededException([NotNullWhen(true)] out ApplicationSignalsServiceQuotaExceededException? value)` [402] · `TryGetApplicationSignalsAccessDeniedException([NotNullWhen(true)] out ApplicationSignalsAccessDeniedException? value)` [403] · `TryGetApplicationSignalsConflictException([NotNullWhen(true)] out ApplicationSignalsConflictException? value)` [409] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServiceLevelObjectiveRequest` | `src/AmazonCloudwatch/Requests/Slo/CreateServiceLevelObjectiveRequest.cs` |
| `SloRequest` | `src/AmazonCloudwatch/Models/SloRequest.cs` |
| `CreateServiceLevelObjectiveOutput` | `src/AmazonCloudwatch/Models/CreateServiceLevelObjectiveOutput.cs` |
| `CreateServiceLevelObjectiveError` | `src/AmazonCloudwatch/Errors/CreateServiceLevelObjectiveError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsServiceQuotaExceededException` | `src/AmazonCloudwatch/Models/ApplicationSignalsServiceQuotaExceededException.cs` |
| `ApplicationSignalsAccessDeniedException` | `src/AmazonCloudwatch/Models/ApplicationSignalsAccessDeniedException.cs` |
| `ApplicationSignalsConflictException` | `src/AmazonCloudwatch/Models/ApplicationSignalsConflictException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### DeleteServiceLevelObjective

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServiceLevelObjective(DeleteServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteServiceLevelObjectiveError>> DeleteServiceLevelObjectiveAsResult(DeleteServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServiceLevelObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServiceLevelObjectiveRequest` | `src/AmazonCloudwatch/Requests/Slo/DeleteServiceLevelObjectiveRequest.cs` |
| `DeleteServiceLevelObjectiveError` | `src/AmazonCloudwatch/Errors/DeleteServiceLevelObjectiveError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### GetServiceLevelObjective

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `GetServiceLevelObjective(GetServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GetServiceLevelObjectiveOutput`
- **Result**: `Task<ApiResult<GetServiceLevelObjectiveOutput, GetServiceLevelObjectiveError>> GetServiceLevelObjectiveAsResult(GetServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetServiceLevelObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServiceLevelObjectiveRequest` | `src/AmazonCloudwatch/Requests/Slo/GetServiceLevelObjectiveRequest.cs` |
| `GetServiceLevelObjectiveOutput` | `src/AmazonCloudwatch/Models/GetServiceLevelObjectiveOutput.cs` |
| `GetServiceLevelObjectiveError` | `src/AmazonCloudwatch/Errors/GetServiceLevelObjectiveError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### ListServiceLevelObjectives2

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `ListServiceLevelObjectives2(ListServiceLevelObjectives2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `OperationName` ← `OperationName`, `MaxResults` ← `MaxResults`, `NextToken` ← `NextToken`, `IncludeLinkedAccounts` ← `IncludeLinkedAccounts`, `SloOwnerAwsAccountId` ← `SloOwnerAwsAccountId`
- **Returns**: `ListServiceLevelObjectivesOutput`
- **Result**: `Task<ApiResult<ListServiceLevelObjectivesOutput, ListServiceLevelObjectives2Error>> ListServiceLevelObjectives2AsResult(ListServiceLevelObjectives2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListServiceLevelObjectives2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListServiceLevelObjectives2Request` | `src/AmazonCloudwatch/Requests/Slo/ListServiceLevelObjectives2Request.cs` |
| `SlosRequest` | `src/AmazonCloudwatch/Models/SlosRequest.cs` |
| `ListServiceLevelObjectivesOutput` | `src/AmazonCloudwatch/Models/ListServiceLevelObjectivesOutput.cs` |
| `ListServiceLevelObjectives2Error` | `src/AmazonCloudwatch/Errors/ListServiceLevelObjectives2Error.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

### UpdateServiceLevelObjective

- **Server group**: `Quaternary`
- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServiceLevelObjective(UpdateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UpdateServiceLevelObjectiveOutput`
- **Result**: `Task<ApiResult<UpdateServiceLevelObjectiveOutput, UpdateServiceLevelObjectiveError>> UpdateServiceLevelObjectiveAsResult(UpdateServiceLevelObjectiveRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateServiceLevelObjectiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value)` [404] · `TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value)` [429] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceLevelObjectiveRequest` | `src/AmazonCloudwatch/Requests/Slo/UpdateServiceLevelObjectiveRequest.cs` |
| `SloRequestUpdateServiceLevelObjective` | `src/AmazonCloudwatch/Models/SloRequestUpdateServiceLevelObjective.cs` |
| `UpdateServiceLevelObjectiveOutput` | `src/AmazonCloudwatch/Models/UpdateServiceLevelObjectiveOutput.cs` |
| `UpdateServiceLevelObjectiveError` | `src/AmazonCloudwatch/Errors/UpdateServiceLevelObjectiveError.cs` |
| `ValidationExceptionModel` | `src/AmazonCloudwatch/Models/ValidationExceptionModel.cs` |
| `ApplicationSignalsResourceNotFoundException` | `src/AmazonCloudwatch/Models/ApplicationSignalsResourceNotFoundException.cs` |
| `ApplicationSignalsThrottlingException` | `src/AmazonCloudwatch/Models/ApplicationSignalsThrottlingException.cs` |

