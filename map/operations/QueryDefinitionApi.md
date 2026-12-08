<!-- Generated file — do not edit; regenerated with the SDK. -->

# QueryDefinitionApi — operations

Accessor: `client.QueryDefinitionApi` · Source: `src/AmazonCloudwatch/Api/QueryDefinitionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteQueryDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteQueryDefinition(DeleteQueryDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteQueryDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteQueryDefinitionOperationRequest` | `src/AmazonCloudwatch/Requests/QueryDefinitionApi/DeleteQueryDefinitionOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchQueryDefinitionApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchQueryDefinitionApi.cs` |
| `DeleteQueryDefinitionError` | `src/AmazonCloudwatch/Errors/DeleteQueryDefinitionError.cs` |

### DescribeQueryDefinitions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeQueryDefinitions(DescribeQueryDefinitionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeQueryDefinitionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeQueryDefinitionsOperationRequest` | `src/AmazonCloudwatch/Requests/QueryDefinitionApi/DescribeQueryDefinitionsOperationRequest.cs` |
| `XAmzTargetDescribeQueryDefinitions` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetDescribeQueryDefinitions.cs` |
| `DescribeQueryDefinitionsError` | `src/AmazonCloudwatch/Errors/DescribeQueryDefinitionsError.cs` |

### PutQueryDefinition

- **Auth**: `options.Sigv4`
- **Signature**: `PutQueryDefinition(PutQueryDefinitionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutQueryDefinitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutQueryDefinitionOperationRequest` | `src/AmazonCloudwatch/Requests/QueryDefinitionApi/PutQueryDefinitionOperationRequest.cs` |
| `XAmzTargetPutQueryDefinition` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutQueryDefinition.cs` |
| `PutQueryDefinitionError` | `src/AmazonCloudwatch/Errors/PutQueryDefinitionError.cs` |

