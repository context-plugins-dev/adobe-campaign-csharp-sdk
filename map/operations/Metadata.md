<!-- Generated file — do not edit; regenerated with the SDK. -->

# Metadata — operations

Accessor: `client.Metadata` · Source: `src/AdobeCampaign/Api/Metadata.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetResourceMetadata

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `GetResourceMetadata(GetResourceMetadataRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ResourceName`, `XApiKey`
- **Returns**: `ResourceMetadata`
- **Error**: `ApiException<GetResourceMetadataError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetResourceMetadataRequest` | `src/AdobeCampaign/Requests/Metadata/GetResourceMetadataRequest.cs` |
| `ResourceMetadata` | `src/AdobeCampaign/Models/ResourceMetadata.cs` |
| `GetResourceMetadataError` | `src/AdobeCampaign/Errors/GetResourceMetadataError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

