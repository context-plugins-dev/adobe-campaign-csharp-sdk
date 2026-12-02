<!-- Generated file — do not edit; regenerated with the SDK. -->

# Subscription — operations

Accessor: `client.Subscription` · Source: `src/AdobeCampaign/Api/Subscription.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### Subscribe

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `Subscribe(SubscribeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SubscribeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubscribeRequest` | `src/AdobeCampaign/Requests/Subscription/SubscribeRequest.cs` |
| `SoapActionAdobeCampaignClassicSubscriptionApi` | `src/AdobeCampaign/Models/Enums/SoapActionAdobeCampaignClassicSubscriptionApi.cs` |
| `SubscribeError` | `src/AdobeCampaign/Errors/SubscribeError.cs` |

### Unsubscribe

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `Unsubscribe(UnsubscribeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UnsubscribeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnsubscribeRequest` | `src/AdobeCampaign/Requests/Subscription/UnsubscribeRequest.cs` |
| `SoapAction1AdobeCampaignClassicSubscriptionApi` | `src/AdobeCampaign/Models/Enums/SoapAction1AdobeCampaignClassicSubscriptionApi.cs` |
| `UnsubscribeError` | `src/AdobeCampaign/Errors/UnsubscribeError.cs` |

