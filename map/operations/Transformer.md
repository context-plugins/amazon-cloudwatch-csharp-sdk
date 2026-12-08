<!-- Generated file — do not edit; regenerated with the SDK. -->

# Transformer — operations

Accessor: `client.Transformer` · Source: `src/AmazonCloudwatch/Api/Transformer.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTransformer

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteTransformer(DeleteTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTransformerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTransformerOperationRequest` | `src/AmazonCloudwatch/Requests/Transformer/DeleteTransformerOperationRequest.cs` |
| `XAmzTargetAmazonCloudWatchTransformerApi` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetAmazonCloudWatchTransformerApi.cs` |
| `DeleteTransformerError` | `src/AmazonCloudwatch/Errors/DeleteTransformerError.cs` |

### GetTransformer

- **Auth**: `options.Sigv4`
- **Signature**: `GetTransformer(GetTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetTransformerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransformerOperationRequest` | `src/AmazonCloudwatch/Requests/Transformer/GetTransformerOperationRequest.cs` |
| `XAmzTargetGetTransformer` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetGetTransformer.cs` |
| `GetTransformerError` | `src/AmazonCloudwatch/Errors/GetTransformerError.cs` |

### PutTransformer

- **Auth**: `options.Sigv4`
- **Signature**: `PutTransformer(PutTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutTransformerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutTransformerOperationRequest` | `src/AmazonCloudwatch/Requests/Transformer/PutTransformerOperationRequest.cs` |
| `XAmzTargetPutTransformer` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetPutTransformer.cs` |
| `PutTransformerError` | `src/AmazonCloudwatch/Errors/PutTransformerError.cs` |

### TestTransformer

- **Auth**: `options.Sigv4`
- **Signature**: `TestTransformer(TestTransformerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TestTransformerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestTransformerOperationRequest` | `src/AmazonCloudwatch/Requests/Transformer/TestTransformerOperationRequest.cs` |
| `XAmzTargetTestTransformer` | `src/AmazonCloudwatch/Models/Enums/XAmzTargetTestTransformer.cs` |
| `TestTransformerError` | `src/AmazonCloudwatch/Errors/TestTransformerError.cs` |

