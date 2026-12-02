<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomResources — operations

Accessor: `client.CustomResources` · Source: `src/AdobeCampaign/Api/CustomResources.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListCustomResources

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `ListCustomResources(ListCustomResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CusResourceName`, `XApiKey`
- **Query params (wire ← C#)**: `_lineCount` ← `LineCount`, `_lineStart` ← `LineStart`, `_order` ← `Order`
- **Returns**: `PaginatedResponse`
- **Error**: `ApiException<ListCustomResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomResourcesRequest` | `src/AdobeCampaign/Requests/CustomResources/ListCustomResourcesRequest.cs` |
| `PaginatedResponse` | `src/AdobeCampaign/Models/PaginatedResponse.cs` |
| `ListCustomResourcesError` | `src/AdobeCampaign/Errors/ListCustomResourcesError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### ListProfileLinkedCustomResources

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `ListProfileLinkedCustomResources(ListProfileLinkedCustomResourcesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CusResourceName`, `XApiKey`
- **Query params (wire ← C#)**: `_lineCount` ← `LineCount`, `_lineStart` ← `LineStart`, `_order` ← `Order`
- **Returns**: `PaginatedResponse`
- **Error**: `ApiException<ListProfileLinkedCustomResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListProfileLinkedCustomResourcesRequest` | `src/AdobeCampaign/Requests/CustomResources/ListProfileLinkedCustomResourcesRequest.cs` |
| `PaginatedResponse` | `src/AdobeCampaign/Models/PaginatedResponse.cs` |
| `ListProfileLinkedCustomResourcesError` | `src/AdobeCampaign/Errors/ListProfileLinkedCustomResourcesError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

