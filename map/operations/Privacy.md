<!-- Generated file — do not edit; regenerated with the SDK. -->

# Privacy — operations

Accessor: `client.Privacy` · Source: `src/AdobeCampaign/Api/Privacy.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePrivacyRequest

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `CreatePrivacyRequest(CreatePrivacyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XApiKey`, `Body`
- **Returns**: `PrivacyRequestResponse`
- **Error**: `ApiException<CreatePrivacyRequestError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePrivacyRequest` | `src/AdobeCampaign/Requests/Privacy/CreatePrivacyRequest.cs` |
| `PrivacyRequest` | `src/AdobeCampaign/Models/PrivacyRequest.cs` |
| `PrivacyRequestResponse` | `src/AdobeCampaign/Models/PrivacyRequestResponse.cs` |
| `CreatePrivacyRequestError` | `src/AdobeCampaign/Errors/CreatePrivacyRequestError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

