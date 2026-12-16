<!-- Generated file — do not edit; regenerated with the SDK. -->

# LookupTableApi — operations

Accessor: `client.LookupTableApi` · Source: `src/AmazonCloudwatch/Api/LookupTableApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateLookupTable

- **Auth**: `options.Sigv4`
- **Signature**: `CreateLookupTable(CreateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateLookupTableError>> CreateLookupTableAsResult(CreateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateLookupTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateLookupTableOperationRequest` | `src/AmazonCloudwatch/Requests/LookupTableApi/CreateLookupTableOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchLookupTableApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchLookupTableApi.cs` |
| `CreateLookupTableError` | `src/AmazonCloudwatch/Errors/CreateLookupTableError.cs` |

### DeleteLookupTable

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteLookupTable(DeleteLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteLookupTableError>> DeleteLookupTableAsResult(DeleteLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteLookupTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLookupTableOperationRequest` | `src/AmazonCloudwatch/Requests/LookupTableApi/DeleteLookupTableOperationRequest.cs` |
| `XAmzTargetDeleteLookupTable` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDeleteLookupTable.cs` |
| `DeleteLookupTableError` | `src/AmazonCloudwatch/Errors/DeleteLookupTableError.cs` |

### DescribeLookupTables

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeLookupTables(DescribeLookupTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeLookupTablesError>> DescribeLookupTablesAsResult(DescribeLookupTablesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeLookupTablesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeLookupTablesOperationRequest` | `src/AmazonCloudwatch/Requests/LookupTableApi/DescribeLookupTablesOperationRequest.cs` |
| `XAmzTargetDescribeLookupTables` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeLookupTables.cs` |
| `DescribeLookupTablesError` | `src/AmazonCloudwatch/Errors/DescribeLookupTablesError.cs` |

### GetLookupTable

- **Auth**: `options.Sigv4`
- **Signature**: `GetLookupTable(GetLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetLookupTableError>> GetLookupTableAsResult(GetLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetLookupTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLookupTableOperationRequest` | `src/AmazonCloudwatch/Requests/LookupTableApi/GetLookupTableOperationRequest.cs` |
| `XAmzTargetGetLookupTable` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetLookupTable.cs` |
| `GetLookupTableError` | `src/AmazonCloudwatch/Errors/GetLookupTableError.cs` |

### UpdateLookupTable

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateLookupTable(UpdateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateLookupTableError>> UpdateLookupTableAsResult(UpdateLookupTableOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateLookupTableError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateLookupTableOperationRequest` | `src/AmazonCloudwatch/Requests/LookupTableApi/UpdateLookupTableOperationRequest.cs` |
| `XAmzTargetUpdateLookupTable` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetUpdateLookupTable.cs` |
| `UpdateLookupTableError` | `src/AmazonCloudwatch/Errors/UpdateLookupTableError.cs` |

