<!-- Generated file — do not edit; regenerated with the SDK. -->

# TransactionalMessages — operations

Accessor: `client.TransactionalMessages` · Source: `src/AdobeCampaign/Api/TransactionalMessages.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetTransactionalEventStatus

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `GetTransactionalEventStatus(GetTransactionalEventStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TransactionalApi`, `EventId`, `XApiKey`
- **Returns**: `TransactionalEventStatus`
- **Error**: `ApiException<GetTransactionalEventStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTransactionalEventStatusRequest` | `src/AdobeCampaign/Requests/TransactionalMessages/GetTransactionalEventStatusRequest.cs` |
| `TransactionalEventStatus` | `src/AdobeCampaign/Models/TransactionalEventStatus.cs` |
| `GetTransactionalEventStatusError` | `src/AdobeCampaign/Errors/GetTransactionalEventStatusError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

### TriggerTransactionalEvent

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `TriggerTransactionalEvent(TriggerTransactionalEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TransactionalApi`, `EventId`, `XApiKey`, `Body`
- **Returns**: `TransactionalEventResponse`
- **Error**: `ApiException<TriggerTransactionalEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TriggerTransactionalEventRequest` | `src/AdobeCampaign/Requests/TransactionalMessages/TriggerTransactionalEventRequest.cs` |
| `TransactionalEvent` | `src/AdobeCampaign/Models/TransactionalEvent.cs` |
| `TransactionalEventResponse` | `src/AdobeCampaign/Models/TransactionalEventResponse.cs` |
| `TriggerTransactionalEventError` | `src/AdobeCampaign/Errors/TriggerTransactionalEventError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

