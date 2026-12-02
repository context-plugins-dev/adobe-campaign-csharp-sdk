<!-- Generated file — do not edit; regenerated with the SDK. -->

# Delivery — operations

Accessor: `client.Delivery` · Source: `src/AdobeCampaign/Api/Delivery.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeliveryPrepareAndStart

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `DeliveryPrepareAndStart(DeliveryPrepareAndStartRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeliveryPrepareAndStartError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeliveryPrepareAndStartRequest` | `src/AdobeCampaign/Requests/Delivery/DeliveryPrepareAndStartRequest.cs` |
| `SoapActionAdobeCampaignClassicDeliveryApi` | `src/AdobeCampaign/Models/Enums/SoapActionAdobeCampaignClassicDeliveryApi.cs` |
| `DeliveryPrepareAndStartError` | `src/AdobeCampaign/Errors/DeliveryPrepareAndStartError.cs` |

### SubmitDelivery

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `SubmitDelivery(SubmitDeliveryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<SubmitDeliveryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SubmitDeliveryRequest` | `src/AdobeCampaign/Requests/Delivery/SubmitDeliveryRequest.cs` |
| `SoapAction1AdobeCampaignClassicDeliveryApi` | `src/AdobeCampaign/Models/Enums/SoapAction1AdobeCampaignClassicDeliveryApi.cs` |
| `SubmitDeliveryError` | `src/AdobeCampaign/Errors/SubmitDeliveryError.cs` |

