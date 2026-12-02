<!-- Generated file — do not edit; regenerated with the SDK. -->

# OrganizationalUnits — operations

Accessor: `client.OrganizationalUnits` · Source: `src/AdobeCampaign/Api/OrganizationalUnits.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListOrgUnits

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `ListOrgUnits(ListOrgUnitsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XApiKey`
- **Query params (wire ← C#)**: `_lineCount` ← `LineCount`, `_lineStart` ← `LineStart`
- **Returns**: `PaginatedOrgUnitResponse`
- **Error**: `ApiException<ListOrgUnitsError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListOrgUnitsRequest` | `src/AdobeCampaign/Requests/OrganizationalUnits/ListOrgUnitsRequest.cs` |
| `PaginatedOrgUnitResponse` | `src/AdobeCampaign/Models/PaginatedOrgUnitResponse.cs` |
| `ListOrgUnitsError` | `src/AdobeCampaign/Errors/ListOrgUnitsError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

