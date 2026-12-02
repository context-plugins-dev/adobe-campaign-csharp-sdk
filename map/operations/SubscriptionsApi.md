<!-- Generated file — do not edit; regenerated with the SDK. -->

# SubscriptionsApi — operations

Accessor: `client.SubscriptionsApi` · Source: `src/AdobeCampaign/Api/SubscriptionsApi.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SubscribeProfile

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `SubscribeProfile(SubscribeProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SubscribeProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubscribeProfileRequest` | `src/AdobeCampaign/Requests/SubscriptionsApi/SubscribeProfileRequest.cs` |
| `SubscriptionRequestAdobeCampaignStandardSubscriptionsApi` | `src/AdobeCampaign/Models/SubscriptionRequestAdobeCampaignStandardSubscriptionsApi.cs` |
| `SubscribeProfileError` | `src/AdobeCampaign/Errors/SubscribeProfileError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### UnsubscribeProfile

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `UnsubscribeProfile(UnsubscribeProfileRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ServicePkey`, `ProfilePkey`, `XApiKey`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnsubscribeProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnsubscribeProfileRequest` | `src/AdobeCampaign/Requests/SubscriptionsApi/UnsubscribeProfileRequest.cs` |
| `UnsubscribeProfileError` | `src/AdobeCampaign/Errors/UnsubscribeProfileError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

