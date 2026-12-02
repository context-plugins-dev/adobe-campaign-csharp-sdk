<!-- Generated file — do not edit; regenerated with the SDK. -->

# RealTimeEvents — operations

Accessor: `client.RealTimeEvents` · Source: `src/AdobeCampaign/Api/RealTimeEvents.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PushEvent

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `PushEvent(PushEventOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PushEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PushEventOperationRequest` | `src/AdobeCampaign/Requests/RealTimeEvents/PushEventOperationRequest.cs` |
| `SoapActionAdobeCampaignClassicRealTimeEventsApi` | `src/AdobeCampaign/Models/Enums/SoapActionAdobeCampaignClassicRealTimeEventsApi.cs` |
| `PushEventError` | `src/AdobeCampaign/Errors/PushEventError.cs` |

### PushEvents

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `PushEvents(PushEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PushEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PushEventsOperationRequest` | `src/AdobeCampaign/Requests/RealTimeEvents/PushEventsOperationRequest.cs` |
| `SoapAction1AdobeCampaignClassicRealTimeEventsApi` | `src/AdobeCampaign/Models/Enums/SoapAction1AdobeCampaignClassicRealTimeEventsApi.cs` |
| `PushEventsError` | `src/AdobeCampaign/Errors/PushEventsError.cs` |

