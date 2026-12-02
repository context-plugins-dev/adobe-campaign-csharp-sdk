<!-- Generated file — do not edit; regenerated with the SDK. -->

# Workflows — operations

Accessor: `client.Workflows` · Source: `src/AdobeCampaign/Api/Workflows.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ControlWorkflow

- **Auth**: `options.BearerAuth` AND `options.ApiKeyAuth`
- **Signature**: `ControlWorkflow(ControlWorkflowRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `WorkflowId`, `XApiKey`, `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ControlWorkflowError>` — **Case A (typed)**
- **Error accessors**: `TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ControlWorkflowRequest` | `src/AdobeCampaign/Requests/Workflows/ControlWorkflowRequest.cs` |
| `WorkflowCommand` | `src/AdobeCampaign/Models/WorkflowCommand.cs` |
| `ControlWorkflowError` | `src/AdobeCampaign/Errors/ControlWorkflowError.cs` |
| `ErrorResponseModel` | `src/AdobeCampaign/Models/ErrorResponseModel.cs` |

