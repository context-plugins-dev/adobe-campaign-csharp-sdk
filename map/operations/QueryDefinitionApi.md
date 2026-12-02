<!-- Generated file — do not edit; regenerated with the SDK. -->

# QueryDefinitionApi — operations

Accessor: `client.QueryDefinitionApi` · Source: `src/AdobeCampaign/Api/QueryDefinitionApi.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ExecuteQuery

- **Server group**: `DefaultAdobeCampaignClassicDataManagementApi`
- **Auth**: `options.SessionToken`
- **Signature**: `ExecuteQuery(ExecuteQueryRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `SoapAction`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ExecuteQueryError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExecuteQueryRequest` | `src/AdobeCampaign/Requests/QueryDefinitionApi/ExecuteQueryRequest.cs` |
| `SoapActionAdobeCampaignClassicQueryDefinitionApi` | `src/AdobeCampaign/Models/Enums/SoapActionAdobeCampaignClassicQueryDefinitionApi.cs` |
| `ExecuteQueryError` | `src/AdobeCampaign/Errors/ExecuteQueryError.cs` |

