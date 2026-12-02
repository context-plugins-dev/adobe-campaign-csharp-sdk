<!-- Generated file — do not edit; regenerated with the SDK. -->

# MarketingHistoryApi — operations

Accessor: `client.MarketingHistoryApi` · Source: `src/AdobeCampaign/Api/MarketingHistoryApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetMarketingHistory

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `GetMarketingHistory(GetMarketingHistoryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Pkey`, `XApiKey`
- **Returns**: `MarketingHistory`
- **Error**: `ApiException<GetMarketingHistoryError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetMarketingHistoryRequest` | `src/AdobeCampaign/Requests/MarketingHistoryApi/GetMarketingHistoryRequest.cs` |
| `MarketingHistory` | `src/AdobeCampaign/Models/MarketingHistory.cs` |
| `GetMarketingHistoryError` | `src/AdobeCampaign/Errors/GetMarketingHistoryError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

